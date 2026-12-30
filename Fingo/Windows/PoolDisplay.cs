using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Windowing;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Fingo.Windows;

public class PoolDisplay : Window
{
    private Plugin plugin;

    public PoolDisplay(Plugin _plugin) :
        base("Pool Display##FingoPoolDisplay")
    {
        plugin = _plugin;
    }

    public override void Draw()
    {
        ImGui.Text("Possible Fish:");

        foreach (var item in plugin.FishDataMgr.CachedFishData)
        {
            var iconLookup = new GameIconLookup
            {
                IconId = item.TextureHandle,
                ItemHq = false,
                HiRes = false
            };

            var sharedTexture = Plugin.TextureProvider.GetFromGameIcon(iconLookup);
            if (sharedTexture.TryGetWrap(out var textureWrap, out _))
            {
                ImGui.Image(textureWrap.Handle, new Vector2(32, 32));
            }
            ImGui.SameLine();
            ImGui.Text(item.DisplayName);
        }
    }
}
