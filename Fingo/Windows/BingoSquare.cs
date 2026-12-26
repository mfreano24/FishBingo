
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game.Fate;
using Fingo;
using Lumina.Excel.Sheets;
using System.Numerics;

public class BingoSquare
{
    public BingoSquare(uint _id)
    {
        this.FishItemID = _id;
    }

    public uint FishItemID { get; set; } = 0;
    public bool Complete { get; set; } = false;

    public void DrawContents()
    {
        ushort itemIconHandle;
        string? ItemName = GetItemName(FishItemID, out itemIconHandle);
        if (ItemName == null || itemIconHandle == 0)
        {
            ImGui.TextColored(new Vector4(1.0f, 0.0f, 0.0f, 1.0f), $"Bad Item ID {FishItemID}!");
            return;
        }

        ImGui.Text(ItemName);

        var iconLookup = new GameIconLookup
        {
            IconId = itemIconHandle,
            ItemHq = false,
            HiRes = false
        };

        var sharedTexture = Plugin.TextureProvider.GetFromGameIcon(iconLookup);
        if (sharedTexture.TryGetWrap(out var textureWrap, out _))
        {
            ImGui.Image(textureWrap.Handle, new Vector2(32, 32));
        }
    }

    public string? GetItemName(uint itemId, out ushort IconHandle)
    {
        var itemSheet = Plugin.DataManager.GetExcelSheet<Item>();
        if (itemSheet.TryGetRow(itemId, out var item))
        {
            IconHandle = item.Icon;
            return item.Name.ExtractText();
        }

        IconHandle = 0;
        return null;
    }
}
