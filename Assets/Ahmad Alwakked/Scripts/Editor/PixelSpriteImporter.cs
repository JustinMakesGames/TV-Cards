// Zet alle plaatjes en het lettertype van Card Memory automatisch goed zodra ze geïmporteerd worden:
// Sprite, scherpe pixels (Point), geen compressie en bij de kaders de juiste 9-slice randen.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PixelSpriteImporter : AssetPostprocessor
{
    // 9-slice randen (links, onder, rechts, boven) van de kader-plaatjes in Art/UI/Frames
    static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
    {
        { "frame_box", new Vector4(6, 6, 6, 6) },
        { "frame_panel", new Vector4(12, 12, 12, 12) },
        { "frame_slot", new Vector4(5, 5, 5, 5) },
        { "frame_slot_gold", new Vector4(5, 5, 5, 5) },
        { "frame_tray", new Vector4(4, 4, 4, 4) },
        { "frame_button_purple", new Vector4(18, 18, 18, 18) },
        { "frame_button_gold", new Vector4(18, 18, 18, 18) },
        { "frame_button_white", new Vector4(18, 18, 18, 18) },
        { "frame_ribbon", new Vector4(10, 10, 10, 10) },
    };

    static string Normalize(string assetPath) { return assetPath.Replace('\\', '/'); }

    void OnPreprocessTexture()
    {
        string p = Normalize(assetPath);
        if (!p.StartsWith(CardMemoryPaths.Art + "/")) return;
        string name = System.IO.Path.GetFileNameWithoutExtension(p);

        var ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 100;
        ti.filterMode = name == "frame_rays" ? FilterMode.Bilinear : FilterMode.Point;
        ti.wrapMode = name == "frame_scanlines" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.npotScale = TextureImporterNPOTScale.None;
        ti.isReadable = p.StartsWith(CardMemoryPaths.World + "/");   // de grond wordt elke frame opnieuw getekend

        if (Borders.TryGetValue(name, out Vector4 border)) ti.spriteBorder = border;

        // volledig rechthoekig (nodig voor gesneden en getegelde plaatjes)
        var settings = new TextureImporterSettings();
        ti.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        ti.SetTextureSettings(settings);
    }

    void OnPreprocessAsset()
    {
        string p = Normalize(assetPath);
        if (!p.StartsWith(CardMemoryPaths.Fonts + "/") || !p.EndsWith(".ttf")) return;
        var fi = assetImporter as TrueTypeFontImporter;
        if (fi != null) fi.fontRenderingMode = FontRenderingMode.HintedRaster;   // scherpe pixels
    }
}
