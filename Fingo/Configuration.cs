using Dalamud.Configuration;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Fingo;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public event Action? OnSaved;

    public int Version { get; set; } = 0;
    public bool UseUnloggedFish { get; set; } = false;
    public int SquareSize { get; set; } = 5;

    // Expansions
    public bool RealmReborn { get; set; } = true;
    public bool Heavensward { get; set; } = true;
    public bool Stormblood { get; set; } = true;
    public bool Shadowbringers { get; set; } = true;
    public bool Endwalker { get; set; } = true;
    public bool Dawntrail { get; set; } = true;

    // config things that don't have options
    public bool HasCardData { get { return StoredActiveFish.Count > 0; } }
    
    public List<uint> StoredActiveFish { get; set; } = new List<uint>();
    public ulong CompleteBits { get; set; } = 0;

    public void Save(bool callOnSaved = true)
    {
        Plugin.PluginInterface.SavePluginConfig(this);

        if (callOnSaved)
        {
            OnSaved?.Invoke();
        }
    }

    public void ClearSavedCardData()
    {
        StoredActiveFish.Clear();
        CompleteBits = 0;

        Save();
    }

    void CopyFrom(Configuration otherConfig)
    {
        this.UseUnloggedFish = otherConfig.UseUnloggedFish;
        this.SquareSize = otherConfig.SquareSize;
        this.RealmReborn = otherConfig.RealmReborn;
        this.Heavensward = otherConfig.Heavensward;
        this.Stormblood = otherConfig.Stormblood;
        this.Shadowbringers = otherConfig.Shadowbringers;
        this.Endwalker = otherConfig.Endwalker;
        this.Dawntrail = otherConfig.Dawntrail;

        
        this.StoredActiveFish = otherConfig.StoredActiveFish;
        this.CompleteBits = otherConfig.CompleteBits;
    }

    public string GetExportString()
    {
        string settingsExport = "";

        settingsExport = JsonSerializer.Serialize(this);

        return settingsExport;
    }

    public bool ApplyImportString(string Import)
    {
        try
        {
            Configuration? newConfig = JsonSerializer.Deserialize<Configuration>(Import);
            if (newConfig == null)
            {
                return false;
            }

            CopyFrom(newConfig);
            Save(false);
            return true;
        }
        catch (Exception E)
        {
            Plugin.Log.Warning($"Failed to deserialize config: \"{Import}.\" Exception = {E.ToString()}.");
            return false;
        }
    }
}
