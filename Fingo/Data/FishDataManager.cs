using Dalamud.Plugin.Services;
using Fingo;
using Lumina.Excel.Sheets;
using System;
using System.Collections.Generic;
using System.Linq;

public struct FishData
{
    public FishData() { }
    public FishData(string _name, int _upt, ushort _tex)
    {
        DisplayName = _name;
        UptimePct = _upt;
        TextureHandle = _tex;
    }

    public string DisplayName { get; set; } = "Sildihn's Remorse";
    public int UptimePct { get; set; } = 100;
    public ushort TextureHandle { get; set; } = 0;
}

public class FishDataManager : IDisposable
{
    public List<uint> EligibleFish = new List<uint>();
    public List<FishData> CachedFishData = new List<FishData>();
    public event System.Action? OnFishPoolUpdated;
    private int numUnloggedFish = 0;

    private Configuration config { get; init; }

    public FishDataManager(Plugin plugin)
    {
        config = plugin.Configuration;
    }

    public void Dispose()
    {
        EligibleFish.Clear();
        CachedFishData.Clear();
    }

    public bool GetRandomEligibleFish(int numFish, ref List<uint> foundFish)
    {
        if (EligibleFish.Count < numFish)
        {
            return false;
        }

        int[] randomIndices = Enumerable.Range(0, EligibleFish.Count).ToArray();
        for (int i = 0; i < numFish; i++)
        {
            int nextIndex = Random.Shared.Next(i, randomIndices.Length);
            (randomIndices[i], randomIndices[nextIndex]) = (randomIndices[nextIndex], randomIndices[i]);

            foundFish.Add(EligibleFish[randomIndices[i]]);
        }

        return true;
    }

    public bool HasFewerFishAvailableThanSpaces(int numSpaces, Configuration config)
    {
        if (EligibleFish.Count == 0)
        {
            CacheFishList(config);
        }

        return EligibleFish.Count < numSpaces;
    }

    private bool IsConfigCompatibleWithFish(Configuration config, FishParameter fishEntry)
    {
        if (fishEntry.IsInLog && config.UseUnloggedFish)
        {
            return false;
        }

        if (fishEntry.FishingSpot.TryGetValue(out var fishingSpot))
        {
            if (fishingSpot.TerritoryType.TryGetValue(out var territoryType))
            {
                if (territoryType.ExVersion.TryGetValue(out var expansion))
                {
                    switch (expansion.RowId)
                    {
                        case 0: return config.RealmReborn;
                        case 1: return config.Heavensward;
                        case 2: return config.Stormblood;
                        case 3: return config.Shadowbringers;
                        case 4: return config.Endwalker;
                        case 5: return config.Dawntrail;
                    }
                }
            }
        }

        if (fishEntry.Item.TryGetValue<Item>(out var fishItem))
        {
            Plugin.Log.Warning($"Unable to retrieve expansion for fish {fishItem.Name.ToString()}");
        }

        return false;
    }

    private void CacheFishList(Configuration config)
    {
        var fishSheet = Plugin.DataManager.GetExcelSheet<FishParameter>();
        if (fishSheet == null)
        {
            return;
        }

        foreach (var fish in fishSheet)
        {
            if (fish.RowId == 0)
            {
                continue;
            }

            if (!fish.IsHidden || fish.OceanStars > 0) // "is big fish" appears to be "is hidden and isn't an ocean fish."
            {
                continue;
            }

            if (!IsConfigCompatibleWithFish(config, fish))
            {
                continue;
            }

            if (fish.Item.TryGetValue<Item>(out Item item))
            {
                EligibleFish.Add(item.RowId);
                CachedFishData.Add(new FishData(item.Name.ToString(), 100, item.Icon));
            }

            if (!fish.IsInLog)
            {
                numUnloggedFish++;
            }
        }

        OnFishPoolUpdated?.Invoke();
    }

    public void InvalidateCache(Configuration config)
    {
        EligibleFish.Clear();
        CachedFishData.Clear();
        CacheFishList(config);
    }
}
