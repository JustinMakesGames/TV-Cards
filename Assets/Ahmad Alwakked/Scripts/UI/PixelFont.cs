// Het lettertype CardMemoryPixel is gemaakt van blokjes van 5x7 pixels; één "em" is 9 blokjes hoog.
// Gebruik daarom lettergroottes die een veelvoud van 9 zijn (18, 27, 36, 45...), dan blijven alle pixels even groot.
using UnityEngine;

public static class PixelFont
{
    public const int Grid = 9;

    public static int Size(int cells) { return cells * Grid; }

    // Zet het lettertype-plaatje op scherpe pixels (geen vervaging). Moet elke keer als Unity het plaatje opnieuw maakt.
    public static void KeepCrisp(Font font)
    {
        if (font == null) return;
        Font.textureRebuilt -= OnRebuilt;
        Font.textureRebuilt += OnRebuilt;
        Apply(font);
    }

    static void OnRebuilt(Font font) { Apply(font); }

    static void Apply(Font font)
    {
        if (font.name != "CardMemoryPixel") return;
        if (font.material != null && font.material.mainTexture != null) font.material.mainTexture.filterMode = FilterMode.Point;
    }
}
