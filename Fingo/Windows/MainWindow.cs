using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.Intrinsics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using Dalamud.Utility;
using Lumina.Excel.Sheets;
using Lumina.Excel.Sheets.Experimental;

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

        Configuration config = plugin.Configuration;
        config.OnSaved += OnConfigSaved;
    }

    public void Dispose()
    {
        Configuration config = plugin.Configuration;
        config.OnSaved -= OnConfigSaved;
    }

    private string settingsImportText = string.Empty;
    public override void Draw()
    {
        if (ImGui.Button("Show Settings"))
        {
            plugin.ToggleConfigUi();
        }

        ImGui.Spacing();

        if (MessageEnabled)
        {
            ImGui.TextColored(MessageColor, Message);
        }

        Configuration config = plugin.Configuration;
        if (config.HasCardData)
        {
            DrawCardData(config);
        }

        if (ImGui.Button("Generate New Card"))
        {
            activeSquares.Clear();
            plugin.GenerateCardData();
            Plugin.Log.Information($"Generating a new card.");
        }
        
        if (settingsImportText == string.Empty)
        {
            settingsImportText = config.GetExportString();
        }

        ImGui.InputText("##SettingsDisplayString", ref settingsImportText, maxLength:5096);
        ImGui.SameLine();
        if (ImGui.Button("Export Settings##ExportButton"))
        {
            ImGui.SetClipboardText(settingsImportText);
            SetTopMessage("Settings Copied!", new Vector4(0.0f, 0.95f, 0.15f, 1.0f));
        }
        
        ImGui.SameLine();
        if (ImGui.Button("Import Settings##ImportButton"))
        {
            if (config.ApplyImportString(settingsImportText))
            {
                SetTopMessage("Settings Applied!", new Vector4(0.0f, 0.95f, 0.15f, 1.0f));

                // set up from here
                activeSquares.Clear();
                FillSquares(config);
            }
            else
            {
                SetTopMessage("Couldn't import settings.", new Vector4(0.85f, 0.05f, 0.15f, 1.0f));
            }            
        }
    }

    private List<BingoSquare> activeSquares = new List<BingoSquare>();

    private bool FillSquares(Configuration config)
    {
        for (int i = 0; i < config.StoredActiveFish.Count; i++)
        {
            uint itemId = config.StoredActiveFish[i];

            BingoSquare next = new BingoSquare(itemId);
            next.Complete = ((ulong)(1 << i) & config.CompleteBits) != 0;
            activeSquares.Add(next);
        }

        return activeSquares.Count > 0;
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

    public void FindFishToMark(uint ItemId)
    {
        bool changed = false;
        for (int i = 0; i < activeSquares.Count; i++)
        {
            if (activeSquares[i].FishItemID == ItemId && !activeSquares[i].Complete)
            {
                changed = true;
                activeSquares[i].Complete = true;
                plugin.Configuration.CompleteBits = plugin.Configuration.CompleteBits | ((ulong)1 << i);
            }
        }

        if (changed)
        {
            plugin.Configuration.Save();
        }
    }
    
    private bool MessageEnabled { get; set; } = false;
    private string Message { get; set; } = "";
    private Vector4 MessageColor { get; set; } = new Vector4(0.0f, 0.95f, 0.15f, 1.0f);

    public void SetTopMessage(string inMessage)
    {
        Message = inMessage;
        MessageEnabled = inMessage.Length > 0;
    }

    public void SetTopMessage(string inMessage, Vector4 inMessageColor)
    { 
        MessageColor = inMessageColor;
        SetTopMessage(inMessage);
    }

    private void OnConfigSaved()
    {
        // dirty settings text whenever a setting changes so the export is always accurate
        settingsImportText = string.Empty;
    }
}
