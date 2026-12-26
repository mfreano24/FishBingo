using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Game.Command;
using Dalamud.Game.Inventory;
using Dalamud.Game.Inventory.InventoryEventArgTypes;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.UI.Arrays;
using FFXIVClientStructs.FFXIV.Client.UI.Info;
using Fingo.Windows;
using Lumina.Excel.Sheets;
using System;
using System.Collections.Generic;
using System.IO;

namespace Fingo;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static IGameInventory InventoryInterface { get; private set;  } = null!;
    [PluginService] internal static ICondition ConditionInterface { get; private set;  } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;
    [PluginService] internal static IDataManager DataManager { get; private set; } = null!;
    [PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;

    private const string CommandName = "/fingo";

    public Configuration Configuration { get; init; }

    public readonly WindowSystem WindowSystem = new("Fingo");
    private ConfigWindow ConfigWindow { get; init; }
    private MainWindow MainWindow { get; init; }

    public Plugin()
    {
        Configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        ConfigWindow = new ConfigWindow(this);
        MainWindow = new MainWindow(this);

        MainWindow.LoadCardFromConfig(Configuration); // load saved data

        WindowSystem.AddWindow(ConfigWindow);
        WindowSystem.AddWindow(MainWindow);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Opens fingo, alongside any current bingo card."
        });

        PluginInterface.UiBuilder.Draw += WindowSystem.Draw;
        PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi += ToggleMainUi;
        InventoryInterface.InventoryChangedRaw += OnInventoryChanged;

        Log.Information($"=== Plugin() called from {PluginInterface.Manifest.Name}. ===");
    }

    public void Dispose()
    {
        PluginInterface.UiBuilder.Draw -= WindowSystem.Draw;
        PluginInterface.UiBuilder.OpenConfigUi -= ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleMainUi;
        InventoryInterface.InventoryChangedRaw -= OnInventoryChanged;

        WindowSystem.RemoveAllWindows();

        ConfigWindow.Dispose();
        MainWindow.Dispose();

        CommandManager.RemoveHandler(CommandName);
    }

    private void OnCommand(string command, string args)
    {
        MainWindow.Toggle();
    }
    
    public void ToggleConfigUi() => ConfigWindow.Toggle();
    public void ToggleMainUi() => MainWindow.Toggle();

    private void OnInventoryChanged(IReadOnlyCollection<InventoryEventArgs> events)
    {
        if (!ConditionInterface[ConditionFlag.Fishing])
        {
            return;
        }

        foreach (InventoryEventArgs invEvent in events)
        {
            uint itemId = invEvent.Item.BaseItemId;
        }
    }

    private readonly List<uint> debugFishList = [4925, 4932]; // pipira and crayfish (or vice versa idr)
    public void GenerateCardData()
    {
        Configuration.ClearSavedCardData();

        // temporarily populate the list with test data
        for (int i = 0; i < Configuration.SquareSize * Configuration.SquareSize; i++)
        {
            int Idx = Random.Shared.Next(0, debugFishList.Count);
            Configuration.StoredActiveFish.Add(debugFishList[Idx]);
        }
    }
}
