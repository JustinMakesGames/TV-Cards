// Tekent de vampier-crypte onderin: glinsterende kristallen, kaarsjes, vleermuizen en de muis.
using System.Collections.Generic;
using UnityEngine;

// Waar de muis is en wat hij doet (de WorldController beweegt hem, de CryptAnimator tekent hem).
public class MouseState
{
    public float X = 10f;       // plek in grond-pixels
    public int Dir = 1;         // 1 = naar rechts, -1 = naar links
    public float EatTime;       // > 0 terwijl hij een hartje opeet
    public bool Chasing;        // rent achter een hartje aan
}

public class CryptAnimator
{
    class Bat { public float homeX, homeY, x, y, t; public bool flying; public int dir; }

    static readonly Color32 Black = new Color32(0, 0, 0, 255);

    readonly WorldData data;
    readonly PixelLayer layer;
    readonly Color32[] floorBase;
    readonly List<Bat> bats = new List<Bat>();

    public CryptAnimator(WorldData worldData, PixelLayer floorLayer, Color32[] floorPixels)
    {
        data = worldData;
        layer = floorLayer;
        floorBase = floorPixels;
        foreach (var b in data.BatHomes) bats.Add(new Bat { homeX = b[0], homeY = b[1], x = b[0], y = b[1] });
    }

    public void Draw(float nowMs, float dt, MouseState mouse)
    {
        layer.CopyFrom(floorBase);
        DrawSparkles(nowMs);
        DrawCandles(nowMs);
        DrawBats(nowMs, dt, mouse);
        int frame = mouse.EatTime > 0 ? (int)(nowMs / 80f) % 2 : (int)(nowMs / (mouse.Chasing ? 70f : 110f)) % 2;
        DrawMouse(mouse, data.TunnelAt(Mathf.RoundToInt(mouse.X + 8)) + 5, frame);
        layer.Apply();
    }

    // glinsterende bloed-kristallen
    void DrawSparkles(float nowMs)
    {
        var color = PixelLayer.Hex("#ffd0d6");
        foreach (var s in data.Sparkles)
        {
            if (Mathf.Sin(nowMs / 300f + s[2]) <= .85f) continue;
            int x = (int)s[0], y = (int)s[1];
            layer.Fill(color, x, y - 1, 1, 3);
            layer.Fill(color, x - 1, y, 3, 1);
        }
    }

    // kaarsjes met een flakkerend vlammetje
    void DrawCandles(float nowMs)
    {
        for (int i = 0; i < data.Candles.Count; i++)
        {
            int x = data.Candles[i][0], y = data.Candles[i][1], flicker = (int)(nowMs / 120f + i) % 3;
            layer.BlendFill(PixelLayer.Hex("#ffcf4a"), x - 2, y - 2, 5, 5, .18f);
            layer.Fill(PixelLayer.Hex("#ff8a2a"), x, y + (flicker == 1 ? 0 : 1), 1, flicker == 1 ? 2 : 1);
            layer.Set(x, y + 1, PixelLayer.Hex("#fff2a8"));
        }
    }

    // vleermuizen: vliegen weg als de muis eraan komt
    void DrawBats(float nowMs, float dt, MouseState mouse)
    {
        float mouseCenter = mouse.X + 8;
        var red = PixelLayer.Hex("#ff3a50");
        foreach (var b in bats)
        {
            if (!b.flying && Mathf.Abs(mouseCenter - b.homeX) < 18) { b.flying = true; b.t = 0; b.dir = Random.value < .5f ? -1 : 1; }
            if (b.flying)
            {
                b.t += dt;
                b.x = b.homeX + b.dir * b.t * 40;
                b.y = b.homeY - Mathf.Sin(b.t * 3) * 3 - b.t * 2;
                if (b.t > 2.4f) { b.flying = false; b.x = b.homeX; b.y = b.homeY; }
            }
            int x = Mathf.RoundToInt(b.x), y = Mathf.RoundToInt(b.y);
            if (!b.flying)
            {
                layer.Fill(Black, x - 1, y, 3, 4);
                layer.Fill(PixelLayer.Hex("#3a2a4a"), x, y, 1, 3);
                layer.Set(x, y + 2, red);
                layer.Set(x, y - 1, Black);
            }
            else
            {
                bool wingsUp = (int)(nowMs / 90f) % 2 == 1;
                layer.Fill(Black, x - 1, y, 3, 2);
                layer.Set(x, y, red);
                if (wingsUp)
                {
                    layer.Fill(Black, x - 4, y - 2, 3, 1); layer.Fill(Black, x + 2, y - 2, 3, 1);
                    layer.Set(x - 2, y - 1, Black); layer.Set(x + 2, y - 1, Black);
                }
                else { layer.Fill(Black, x - 4, y + 1, 3, 1); layer.Fill(Black, x + 2, y + 1, 3, 1); }
            }
        }
    }

    // Een blokje van de muis; lx/ly zijn de plek binnen de muis. Kijkt de muis naar links, dan wordt het gespiegeld.
    void MouseBlock(MouseState mouse, Color32 c, float ox, float oy, int lx, int ly, int w, int h)
    {
        int x = Mathf.RoundToInt(ox), y = Mathf.RoundToInt(oy);
        int left = mouse.Dir < 0 ? x + 16 - lx - w : x + lx;
        layer.Fill(c, left, y + ly, w, h);
    }

    void DrawMouse(MouseState m, float y, int frame)
    {
        float x = m.X;
        int by = frame == 1 ? -1 : 0;
        Color32 pink = PixelLayer.Hex("#d77a9a"), dark = PixelLayer.Hex("#2a2a33"), fur = PixelLayer.Hex("#9a9aa8"),
            light = PixelLayer.Hex("#b9b9c6"), belly = PixelLayer.Hex("#e2e2ea"), nose = PixelLayer.Hex("#f19ab5"), leg = PixelLayer.Hex("#6f6f7c");
        MouseBlock(m, pink, x, y, 0, by - 5, 2, 1); MouseBlock(m, pink, x, y, -1, by - 4, 1, 1); MouseBlock(m, pink, x, y, -2, by - 3, 1, 1);
        MouseBlock(m, dark, x, y, 2, by - 8, 10, 6); MouseBlock(m, fur, x, y, 2, by - 7, 9, 5);
        MouseBlock(m, light, x, y, 3, by - 7, 6, 1); MouseBlock(m, belly, x, y, 4, by - 3, 6, 1);
        MouseBlock(m, dark, x, y, 10, by - 9, 5, 5); MouseBlock(m, fur, x, y, 10, by - 8, 4, 4);
        MouseBlock(m, fur, x, y, 14, by - 7, 1, 2); MouseBlock(m, nose, x, y, 15, by - 6, 1, 1);
        MouseBlock(m, dark, x, y, 10, by - 11, 3, 3); MouseBlock(m, fur, x, y, 10, by - 10, 2, 2); MouseBlock(m, nose, x, y, 11, by - 10, 1, 1);
        MouseBlock(m, Black, x, y, 12, by - 7, 1, 1);
        int l = frame;
        MouseBlock(m, leg, x, y, 3 + l, by - 2, 1, 2); MouseBlock(m, leg, x, y, 8 + l, by - 2, 1, 2);
        MouseBlock(m, leg, x, y, 5 - l, by - 2, 1, 2); MouseBlock(m, leg, x, y, 10 - l, by - 2, 1, 2);
    }
}
