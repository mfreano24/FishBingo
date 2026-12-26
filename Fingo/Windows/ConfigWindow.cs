using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace Fingo.Windows;

public class ConfigWindow : Window, IDisposable
{
    private readonly Configuration configuration;

    // We give this window a constant ID using ###.
    // This allows for labels to be dynamic, like "{FPS Counter}fps###XYZ counter window",
    // and the window ID will always be "###XYZ counter window" for ImGui
    public ConfigWindow(Plugin plugin) : base("Fingo Config##FingoConfig")
    {
        Flags = ImGuiWindowFlags.NoCollapse;
        configuration = plugin.Configuration;
    }

    public void Dispose() { }

    public override void PreDraw()
    {
    }

    public override void Draw()
    {
        ImGui.Separator();
        ImGui.Text("Bingo Card Options");

        ImGui.Separator();
        var shouldbelimitedtime = configuration.UseEndTime;
        if(ImGui.Checkbox("Use End Time?", ref shouldbelimitedtime))
        {
            configuration.UseEndTime = shouldbelimitedtime;
            configuration.Save();
        }

        if (!shouldbelimitedtime)
        {
            ImGui.BeginDisabled();
        }

        var endtime = configuration.EndTimeframe;
        int outmonth = endtime.Month;
        ImGui.SetNextItemWidth(50.0f);
        if (ImGui.InputInt("##Month", ref outmonth))
        {
            outmonth = Math.Clamp(outmonth, 1, 12);
            endtime = new DateTime(endtime.Year, outmonth, endtime.Day, endtime.Hour, endtime.Minute, 0);
            configuration.EndTimeframe = endtime;
            configuration.Save();
        }

        ImGui.SameLine();
        ImGui.Text("/");
        ImGui.SameLine();

        int outdate = endtime.Day;
        int max_days = DateTime.DaysInMonth(endtime.Year, endtime.Month);
        ImGui.SetNextItemWidth(50.0f);
        if (ImGui.InputInt("Date##Date", ref outdate))
        {
            outdate = Math.Clamp(outdate, 1, max_days);
            endtime = new DateTime(endtime.Year, endtime.Month, outdate, endtime.Hour, endtime.Minute, 0);
            configuration.EndTimeframe = endtime;
            configuration.Save();
        }

        int outhour = endtime.Hour;
        ImGui.SetNextItemWidth(50.0f);
        if (ImGui.InputInt("##Hour", ref outhour))
        {
            outhour = Math.Clamp(outhour, 0, 23);
            endtime = new DateTime(endtime.Year, endtime.Month, endtime.Day, outhour, endtime.Minute, 0);
            configuration.EndTimeframe = endtime;
            configuration.Save();
        }

        ImGui.SameLine();
        ImGui.Text(":");
        ImGui.SameLine();

        int outminute = endtime.Minute;
        ImGui.SetNextItemWidth(50.0f);
        if (ImGui.InputInt("Time##Minute", ref outminute))
        {
            outminute = Math.Clamp(outminute, 0, 59);
            endtime = new DateTime(endtime.Year, endtime.Month, endtime.Day, endtime.Hour, outminute, 0);
            configuration.EndTimeframe = endtime;
            configuration.Save();
        }

        if (!shouldbelimitedtime)
        {
            ImGui.EndDisabled();
        }

        ImGui.Separator();

        var legendary = configuration.EnableLegendaryFish;
        if (ImGui.Checkbox("Legendary Fish?", ref legendary))
        {
            configuration.EnableLegendaryFish = legendary;
            configuration.Save();
        }

        ImGui.Separator();
        ImGui.TextColored(new Vector4(1.0f, 1.0f, 0.0f, 1.0f), "Allowed Expansions");
        var useARR = configuration.RealmReborn;
        if(ImGui.Checkbox("A Realm Reborn", ref useARR))
        {
            configuration.RealmReborn = useARR;
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        var useHW = configuration.Heavensward;
        if (ImGui.Checkbox("Heavensward", ref useHW))
        {
            configuration.Heavensward = useHW;
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        var useSTB = configuration.Stormblood;
        if (ImGui.Checkbox("Stormblood", ref useSTB))
        {
            configuration.Stormblood = useSTB;
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        var useSHB = configuration.Shadowbringers;
        if (ImGui.Checkbox("Shadowbringers", ref useSHB))
        {
            configuration.Shadowbringers = useSHB;
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        var useEND = configuration.Endwalker;
        if (ImGui.Checkbox("Endwalker", ref useEND))
        {
            configuration.Endwalker = useEND;
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        var useDNT = configuration.Dawntrail;
        if (ImGui.Checkbox("Dawntrail", ref useDNT))
        {
            configuration.Dawntrail = useDNT;
            configuration.Save();
            FishDataManager.InvalidateCache(configuration);
        }

        ImGui.Separator();
    }
}
