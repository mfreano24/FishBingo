using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace Fingo.Windows;

public class ConfigWindow : Window, IDisposable
{
    private readonly Configuration configuration;
    
    public ConfigWindow(Plugin plugin) : base("Fingo Config##FingoConfig")
    {
        Flags = ImGuiWindowFlags.NoCollapse;
        configuration = plugin.Configuration;
    }

    public void Dispose()
    {

    }

    public override void PreDraw()
    {

    }

    public override void Draw()
    {

        ImGui.Separator();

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
            configuration.ClearSavedCardData();
            configuration.SquareSize = squareWidth;
            configuration.Save();
        }

        int numSquares = configuration.SquareSize * configuration.SquareSize;
        bool notEnoughSpaces = FishDataManager.HasFewerFishAvailableThanSpaces(numSquares - 1, configuration);
        if (notEnoughSpaces)
        {
            ImGui.BeginDisabled();
        }

        var unloggedFish = configuration.UseUnloggedFish;
        if (ImGui.Checkbox("Only Unlogged Fish", ref unloggedFish))
        {
            configuration.UseUnloggedFish = unloggedFish;
            configuration.ClearSavedCardData();
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        if (notEnoughSpaces)
        {
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            {
                ImGui.SetTooltip($"Can't use unlogged fish only, as you have fewer than {numSquares - 1} fish left in your log.");
            }

            if (configuration.UseUnloggedFish)
            {
                configuration.UseUnloggedFish = false;
                configuration.ClearSavedCardData();
                configuration.Save();
            }

            ImGui.EndDisabled();
        }

        ImGui.Separator();
        ImGui.TextColored(new Vector4(1.0f, 1.0f, 0.0f, 1.0f), "Allowed Expansions");
        var useARR = configuration.RealmReborn;
        if(ImGui.Checkbox("A Realm Reborn", ref useARR))
        {
            configuration.RealmReborn = useARR;
            configuration.ClearSavedCardData();
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        var useHW = configuration.Heavensward;
        if (ImGui.Checkbox("Heavensward", ref useHW))
        {
            configuration.Heavensward = useHW;
            configuration.ClearSavedCardData();
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        var useSTB = configuration.Stormblood;
        if (ImGui.Checkbox("Stormblood", ref useSTB))
        {
            configuration.Stormblood = useSTB;
            configuration.ClearSavedCardData();
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        var useSHB = configuration.Shadowbringers;
        if (ImGui.Checkbox("Shadowbringers", ref useSHB))
        {
            configuration.Shadowbringers = useSHB;
            configuration.ClearSavedCardData();
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        var useEND = configuration.Endwalker;
        if (ImGui.Checkbox("Endwalker", ref useEND))
        {
            configuration.Endwalker = useEND;
            configuration.ClearSavedCardData();
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        var useDNT = configuration.Dawntrail;
        if (ImGui.Checkbox("Dawntrail", ref useDNT))
        {
            configuration.Dawntrail = useDNT;
            configuration.ClearSavedCardData();
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        ImGui.Separator();
    }
}
