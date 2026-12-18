// De kader- en knop-plaatjes uit Art/UI/Frames (worden alleen gebruikt bij het opbouwen van de scene).
using UnityEditor;
using UnityEngine;

public class UiSprites
{
    public Sprite Box, Panel, Slot, SlotGold, Tray;
    public Sprite ButtonPurple, ButtonGold, ButtonWhite, Ribbon;
    public Sprite Sparkle, Rays;
    public Texture2D Scanlines;     // 1x4 pixels, wordt herhaald over het scherm

    public static UiSprites Load()
    {
        return new UiSprites
        {
            Box = Get("frame_box"), Panel = Get("frame_panel"), Slot = Get("frame_slot"), SlotGold = Get("frame_slot_gold"),
            Tray = Get("frame_tray"), ButtonPurple = Get("frame_button_purple"), ButtonGold = Get("frame_button_gold"),
            ButtonWhite = Get("frame_button_white"), Ribbon = Get("frame_ribbon"), Scanlines = AssetDatabase.LoadAssetAtPath<Texture2D>(CardMemoryPaths.Frames + "/frame_scanlines.png"),
            Sparkle = Get("frame_sparkle"), Rays = Get("frame_rays"),
        };
    }

    static Sprite Get(string name)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(CardMemoryPaths.Frames + "/" + name + ".png");
        if (s == null) Debug.LogWarning("Card Memory: plaatje ontbreekt: " + CardMemoryPaths.Frames + "/" + name + ".png");
        return s;
    }
}
