using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace Fingo.Windows;

public class ConfigWindow : Window
{
    private readonly Configuration configuration;
    private readonly Plugin plugin;

    public ConfigWindow(Plugin _plugin) :
        base("Fingo Config##FingoConfig")
    {
        Flags = ImGuiWindowFlags.NoCollapse;
        plugin = _plugin;
        configuration = plugin.Configuration;
    }

    public override void Draw()
    {
        if (ImGui.Button("Possible Fish?"))
        {
            Plugin.Log.Information("Pool Display Button.");
            plugin.TogglePoolDisplayUi();
        }
        ImGui.Spacing();

        Action<Configuration, FishDataManager> RecacheEligibleFish = (config, dataMgr) =>
        {
            configuration.ClearSavedCardData();
            configuration.Save();
            plugin.FishDataMgr.InvalidateCache(configuration);
        };

        int squareWidth = configuration.SquareSize;
        int oldWidth = squareWidth;

        ImGui.Text("Card Size");
        ImGui.RadioButton("3x3", ref squareWidth, 3);
        ImGui.SameLine();
        ImGui.RadioButton("5x5", ref squareWidth, 5);
        ImGui.SameLine();
        ImGui.RadioButton("7x7", ref squareWidth, 7);

        if (squareWidth != oldWidth)
        {
            configuration.SquareSize = squareWidth;
            RecacheEligibleFish(configuration, plugin.FishDataMgr);
        }

        int numSquares = configuration.SquareSize * configuration.SquareSize;
        
        var unloggedFish = configuration.UseUnloggedFish;
        if (ImGui.Checkbox("Only Unlogged Fish", ref unloggedFish))
        {
            configuration.UseUnloggedFish = unloggedFish;
            RecacheEligibleFish(configuration, plugin.FishDataMgr);
        }

        ImGui.Separator();
        ImGui.TextColored(new Vector4(1.0f, 1.0f, 0.0f, 1.0f), "Allowed Expansions");
        var useARR = configuration.RealmReborn;
        if(ImGui.Checkbox("A Realm Reborn", ref useARR))
        {
            configuration.RealmReborn = useARR;
            RecacheEligibleFish(configuration, plugin.FishDataMgr);
        }

        var useHW = configuration.Heavensward;
        if (ImGui.Checkbox("Heavensward", ref useHW))
        {
            configuration.Heavensward = useHW;
            RecacheEligibleFish(configuration, plugin.FishDataMgr);
        }

        var useSTB = configuration.Stormblood;
        if (ImGui.Checkbox("Stormblood", ref useSTB))
        {
            configuration.Stormblood = useSTB;
            RecacheEligibleFish(configuration, plugin.FishDataMgr);
        }

        var useSHB = configuration.Shadowbringers;
        if (ImGui.Checkbox("Shadowbringers", ref useSHB))
        {
            configuration.Shadowbringers = useSHB;
            RecacheEligibleFish(configuration, plugin.FishDataMgr);
        }

        var useEND = configuration.Endwalker;
        if (ImGui.Checkbox("Endwalker", ref useEND))
        {
            configuration.Endwalker = useEND;
            RecacheEligibleFish(configuration, plugin.FishDataMgr);
        }

        var useDNT = configuration.Dawntrail;
        if (ImGui.Checkbox("Dawntrail", ref useDNT))
        {
            configuration.Dawntrail = useDNT;
            RecacheEligibleFish(configuration, plugin.FishDataMgr);
        }

        ImGui.Separator();
    }
}
