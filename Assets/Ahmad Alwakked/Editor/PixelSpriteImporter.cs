// Zet alle plaatjes van Card Memory automatisch goed: Sprite, scherpe pixels, geen compressie.
using UnityEditor;
using UnityEngine;

public class PixelSpriteImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        string p = assetPath.Replace('\\', '/');
        if (!p.Contains("Resources/CardMemory")) return;
        var ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.spritePixelsPerUnit = 100;
        ti.npotScale = TextureImporterNPOTScale.None;
        // de grond wordt elke frame opnieuw getekend, dus die moet leesbaar zijn
        ti.isReadable = p.Contains("/world/");
    }

    void OnPreprocessAsset()
    {
        string p = assetPath.Replace('\\', '/');
        if (!p.Contains("Resources/CardMemory") || !p.EndsWith(".ttf")) return;
        var fi = assetImporter as TrueTypeFontImporter;
        if (fi != null) fi.fontRenderingMode = FontRenderingMode.HintedRaster;   // scherpe pixels
    }
}
