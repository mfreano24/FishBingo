using Dalamud.Configuration;
using System;
using System.Collections.Generic;

namespace Fingo;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 0;

    public bool DebugEnabled { get; set; } = false;

    public bool UseUnloggedFish { get; set; } = false;

    // Expansions
    public bool RealmReborn { get; set; } = true;
    public bool Heavensward { get; set; } = true;
    public bool Stormblood { get; set; } = true;
    public bool Shadowbringers { get; set; } = true;
    public bool Endwalker { get; set; } = true;
    public bool Dawntrail { get; set; } = true;

    // config things that don't have options
    public bool HasCardData { get { return StoredActiveFish.Count > 0; } }
    public int SquareSize { get; set; } = 5;
    public List<uint> StoredActiveFish = new List<uint>();
    public ulong CompleteBits { get; set; } = 0;
    public DateTime SavedEndTime;

    public void Save()
    {
        Plugin.PluginInterface.SavePluginConfig(this);
    }

    public void ClearSavedCardData()
    {
        StoredActiveFish.Clear();
        CompleteBits = 0;
        SavedEndTime = new DateTime();

        Save();
    }
}
