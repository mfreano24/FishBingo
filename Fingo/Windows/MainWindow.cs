using System;
using System.Collections.Generic;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using Lumina.Excel.Sheets;

namespace Fingo.Windows;

public class MainWindow : Window, IDisposable
{
    private readonly Plugin plugin;

    // We give this window a hidden ID using ##.
    // The user will see "My Amazing Window" as window title,
    // but for ImGui the ID is "My Amazing Window##With a hidden ID"
    public MainWindow(Plugin plugin)
        : base("Fingo##MainFingoWindow", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse)
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(375, 330),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };

        this.plugin = plugin;
    }

    public void Dispose() { }

    public override void Draw()
    {
        if (ImGui.Button("Show Settings"))
        {
            plugin.ToggleConfigUi();
        }

        ImGui.Spacing();

        Configuration config = plugin.Configuration;
        if (config.HasCardData())
        {
            DrawCardData(config);
        }
        
        if (ImGui.Button("Generate New Card"))
        {
            activeSquares.Clear();
            plugin.GenerateCardData();
            Plugin.Log.Information($"Generating a new card.");
        }
    }

    private List<BingoSquare> activeSquares = new List<BingoSquare>();

    private void FillSquares(Configuration config)
    {
        foreach(uint ItemIdx in config.StoredActiveFish)
        {
            BingoSquare next = new BingoSquare(ItemIdx);
            activeSquares.Add(next);
        }
    }

    private void DrawCardData(Configuration config)
    {
        if (activeSquares.Count == 0)
        {
            FillSquares(config);
        }

        if (ImGui.BeginTable("##BingoSquareGrid", config.SquareSize, ImGuiTableFlags.Borders))
        {
            ImGui.TableNextColumn();
            int N = config.SquareSize * config.SquareSize;
            for (int Idx = 0; Idx < N; Idx++)
            {
                if (activeSquares[Idx].Complete)
                {
                    uint greenColor = ImGui.GetColorU32(new Vector4(0.15f, 0.65f, 0.25f, 0.75f));
                    ImGui.TableSetBgColor(ImGuiTableBgTarget.CellBg, greenColor);
                }
                
                activeSquares[Idx].DrawContents();

                ImGui.TableNextColumn();
            }

            ImGui.EndTable();
        }
    }

    public void LoadCardFromConfig(Configuration config)
    {

    }
}
