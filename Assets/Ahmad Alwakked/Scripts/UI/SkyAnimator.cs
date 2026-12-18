// Tekent de bewegende lucht: twinkelende sterren, windstrepen, sneeuw en zwevende lichtjes.
// Zelfde code als in de web-versie, maar dan in C#.
using System.Collections.Generic;
using UnityEngine;

public class SkyAnimator
{
    class Gust { public float x, y, len, speed, phase, alpha; }
    class Flake { public float x, y, speed, phase; public bool big; }
    class Mote { public float x, y, speed, phase; }

    readonly WorldData data;
    readonly PixelLayer layer;
    readonly List<Gust> gusts = new List<Gust>();
    readonly List<Flake> snow = new List<Flake>();
    readonly List<Mote> motes = new List<Mote>();

    public SkyAnimator(WorldData worldData, PixelLayer skyLayer)
    {
        data = worldData;
        layer = skyLayer;
    }

    Gust NewGust(float? x = null)
    {
        int h = data.SkyHeight;
        return new Gust { x = x ?? (-80 - Random.value * 80), y = 2 + Random.value * (h - 4), len = 30 + Random.value * 50, speed = 40 + Random.value * 50, phase = Random.value * 6, alpha = .2f + Random.value * .2f };
    }

    public void Draw(float dt, float nowMs)
    {
        int w = data.SkyWidth, h = data.SkyHeight;
        while (motes.Count < w * h / 1400) motes.Add(new Mote { x = Random.value * w, y = Random.value * h, speed = 6 + Random.value * 10, phase = Random.value * 6 });
        layer.Clear();
        DrawStars(nowMs);
        DrawGusts(dt, nowMs);
        DrawSnow(dt, nowMs);
        DrawMotes(dt, nowMs);
        layer.Apply();
    }

    // twinkelende sterren
    void DrawStars(float nowMs)
    {
        var white = new Color32(255, 255, 255, 255);
        var warm = PixelLayer.Hex("#fff6c0");
        foreach (var s in data.Stars)
        {
            float t = Mathf.Sin(nowMs / 400f + s[2] * 3f);
            if (t <= .55f) continue;
            bool big = s.Length > 3 && s[3] > 0;
            var c = big ? warm : white;
            int x = (int)s[0], y = (int)s[1];
            layer.Set(x, y, c);
            if (big && t > .85f) { layer.Fill(c, x - 1, y, 3, 1); layer.Fill(c, x, y - 1, 1, 3); }
        }
    }

    // lange windstrepen
    void DrawGusts(float dt, float nowMs)
    {
        int w = data.SkyWidth, h = data.SkyHeight;
        while (gusts.Count < Mathf.Max(2, w * h / 2400)) gusts.Add(NewGust(Random.value * w));
        var color = PixelLayer.Hex("#e6d7ff");
        for (int i = 0; i < gusts.Count; i++)
        {
            var g = gusts[i];
            g.x += g.speed * dt;
            if (g.x - g.len > w) { gusts[i] = NewGust(); continue; }
            for (int k = 0; k < g.len; k++)
            {
                int xx = Mathf.RoundToInt(g.x - k);
                int yy = Mathf.RoundToInt(g.y + 2.5f * Mathf.Sin((g.x - k) * .07f + g.phase + nowMs / 900f));
                float tt = Mathf.Sin(Mathf.PI * k / g.len);
                layer.Blend(xx, yy, color, g.alpha * tt);
                layer.Blend(xx, yy + 1, color, g.alpha * tt);
            }
        }
    }

    // sneeuw
    void DrawSnow(float dt, float nowMs)
    {
        int w = data.SkyWidth, h = data.SkyHeight;
        while (snow.Count < w * h / 800) snow.Add(new Flake { x = Random.value * w, y = Random.value * h, speed = 16 + Random.value * 16, phase = Random.value * 6, big = Random.value < .25f });
        var c = new Color32(255, 255, 255, 230);
        foreach (var f in snow)
        {
            f.y += f.speed * dt;
            if (f.y > h + 2) { f.y = -2; f.x = Random.value * w; }
            int xx = Mathf.RoundToInt(f.x + 2 * Mathf.Sin(f.y * .08f + f.phase + nowMs / 1500f)), yy = Mathf.RoundToInt(f.y);
            if (f.big) { layer.Fill(c, xx, yy - 1, 1, 3); layer.Fill(c, xx - 1, yy, 3, 1); }
            else layer.Set(xx, yy, c);
        }
    }

    // zwevende lichtjes
    void DrawMotes(float dt, float nowMs)
    {
        int w = data.SkyWidth;
        foreach (var m in motes)
        {
            m.x += m.speed * dt;
            if (m.x > w) m.x = -2;
            int yy = Mathf.RoundToInt(m.y + 3 * Mathf.Sin(m.x * .05f + m.phase));
            float twinkle = Mathf.Sin(nowMs / 250f + m.phase);
            layer.Set(Mathf.RoundToInt(m.x), yy, twinkle > .6f ? new Color32(255, 230, 140, 230) : new Color32(190, 220, 255, 102));
        }
    }
}
