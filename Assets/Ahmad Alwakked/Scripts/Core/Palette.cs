// Alle kleuren van het spel op één plek (zelfde kleuren als de web-versie).
using UnityEngine;

public static class Palette
{
    public static readonly Color Background = Hex("#140a2a");
    public static readonly Color Panel = Hex("#24124c");
    public static readonly Color PanelDark = Hex("#0f0822");
    public static readonly Color PlayfieldSky = Hex("#1a0d38");
    public static readonly Color PlayfieldFloor = Hex("#1a0c14");
    public static readonly Color Tray = new Color(0.07f, 0.23f, 0.35f, 0.5f);
    public static readonly Color Gold = Hex("#ffcf4a");
    public static readonly Color GoldDeep = Hex("#d98a10");
    public static readonly Color GoldLight = Hex("#fff6c0");
    public static readonly Color Lilac = Hex("#c8b8ee");
    public static readonly Color Ink = Hex("#f3e9d2");
    public static readonly Color Red = Hex("#ff5a6a");
    public static readonly Color RedBright = Hex("#ff4d6a");
    public static readonly Color RedDark = Hex("#c2122e");
    public static readonly Color RedLight = Hex("#ffb3c2");
    public static readonly Color Green = Hex("#7fe07a");
    public static readonly Color Cyan = Hex("#3fd6f0");
    public static readonly Color Violet = Hex("#c99aff");
    public static readonly Color IconButton = Hex("#3a2070");
    public static readonly Color Locked = new Color(0.22f, 0.2f, 0.3f, 1f);
    public static readonly Color Unfound = new Color(0.15f, 0.15f, 0.2f, 1f);

    public static Color Hex(string html)
    {
        ColorUtility.TryParseHtmlString(html, out Color c);
        return c;
    }
}
