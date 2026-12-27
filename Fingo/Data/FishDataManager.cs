using Dalamud.Plugin.Services;
using Fingo;
using Lumina.Excel.Sheets;
using System;
using System.Collections.Generic;
using System.Linq;

public static class FishDataManager
{
    public static List<uint> EligibleFish = new List<uint>();

    private static int NumUnloggedFish = 0;

    public static bool GetRandomEligibleFish(int numFish, ref List<uint> foundFish)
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

    public static bool HasFewerFishAvailableThanSpaces(int numSpaces, Configuration config)
    {
        if (EligibleFish.Count == 0)
        {
            CacheFishList(config);
        }

        return EligibleFish.Count < numSpaces;
    }

    private static bool IsConfigCompatibleWithFish(Configuration config, FishParameter fishEntry)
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

    private static void CacheFishList(Configuration config)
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

            EligibleFish.Add(fish.Item.RowId);

            if (!fish.IsInLog)
            {
                NumUnloggedFish++;
            }
        }
    }

    public static void InvalidateCache(Configuration config)
    {
        EligibleFish.Clear();
        CacheFishList(config);
    }
}
