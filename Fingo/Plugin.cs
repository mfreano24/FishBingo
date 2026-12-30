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
using System.Numerics;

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
    private PoolDisplay PoolDisplay { get; init; }
    
    public FishDataManager FishDataMgr { get; init; }

    public Plugin()
    {
        Configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        ConfigWindow = new ConfigWindow(this);
        MainWindow = new MainWindow(this);
        PoolDisplay = new PoolDisplay(this);

        WindowSystem.AddWindow(ConfigWindow);
        WindowSystem.AddWindow(MainWindow);
        WindowSystem.AddWindow(PoolDisplay);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Opens fingo, alongside any current bingo card."
        });

        PluginInterface.UiBuilder.Draw += WindowSystem.Draw;
        PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi += ToggleMainUi;
        InventoryInterface.InventoryChangedRaw += OnInventoryChanged;

        FishDataMgr = new FishDataManager(this);
        FishDataMgr.InvalidateCache(Configuration);

        Log.Information($"=== Plugin() called from {PluginInterface.Manifest.Name}. ===");
    }

    public void Dispose()
    {
        PluginInterface.UiBuilder.Draw -= WindowSystem.Draw;
        PluginInterface.UiBuilder.OpenConfigUi -= ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleMainUi;
        InventoryInterface.InventoryChangedRaw -= OnInventoryChanged;

        WindowSystem.RemoveAllWindows();

        MainWindow.Dispose();

        CommandManager.RemoveHandler(CommandName);
    }

    private void OnCommand(string command, string args)
    {
        MainWindow.Toggle();
    }

    public void TogglePoolDisplayUi() => PoolDisplay.Toggle();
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
            MainWindow.FindFishToMark(itemId);
        }
    }
    
    public void GenerateCardData()
    {
        Configuration.ClearSavedCardData();

        int N = Configuration.SquareSize * Configuration.SquareSize;

        List<uint> ActiveFish = new List<uint>();
        if (FishDataMgr.GetRandomEligibleFish(N, ref ActiveFish))
        {
            Configuration.StoredActiveFish = ActiveFish;
            MainWindow.SetTopMessage(""); // blank error message = no error
            Configuration.StoredActiveFish[N / 2] = 0; // Free space in the middle

            Configuration.Save();
        }
        else
        {
            MainWindow.SetTopMessage("Could not fill board with eligible fish list. Check config settings!",
                new Vector4(1.0f, 0.0f, 0.15f, 1.0f));
        }
    }
}
