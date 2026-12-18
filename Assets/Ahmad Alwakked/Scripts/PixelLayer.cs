// Een klein pixel-doek: we tekenen er elke frame op, net als een <canvas> in de web-versie.
using UnityEngine;

public class PixelLayer
{
    public readonly int W, H;
    public readonly Color32[] px;
    public readonly Texture2D tex;

    public PixelLayer(int w, int h)
    {
        W = w; H = h;
        px = new Color32[w * h];
        tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
    }

    public void Clear() { System.Array.Clear(px, 0, px.Length); }

    public void CopyFrom(Color32[] src)
    {
        System.Array.Copy(src, px, Mathf.Min(src.Length, px.Length));
    }

    // (0,0) is linksboven, zoals in de web-versie
    public void Set(int x, int y, Color32 c)
    {
        if (x < 0 || y < 0 || x >= W || y >= H) return;
        px[(H - 1 - y) * W + x] = c;
    }

    public void Fill(Color32 c, int x, int y, int w, int h)
    {
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) Set(x + i, y + j, c);
    }

    // half doorzichtig over wat er al staat
    public void Blend(int x, int y, Color32 c, float a)
    {
        if (x < 0 || y < 0 || x >= W || y >= H || a <= 0f) return;
        int k = (H - 1 - y) * W + x;
        Color32 d = px[k];
        float da = d.a / 255f;
        float oa = a + da * (1f - a);
        if (oa <= 0f) return;
        byte r = (byte)((c.r * a + d.r * da * (1f - a)) / oa);
        byte g = (byte)((c.g * a + d.g * da * (1f - a)) / oa);
        byte b = (byte)((c.b * a + d.b * da * (1f - a)) / oa);
        px[k] = new Color32(r, g, b, (byte)(oa * 255f));
    }

    public void BlendFill(Color32 c, int x, int y, int w, int h, float a)
    {
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) Blend(x + i, y + j, c, a);
    }

    public void Apply()
    {
        tex.SetPixels32(px);
        tex.Apply(false);
    }

    public static Color32 Hex(string h)
    {
        Color c;
        ColorUtility.TryParseHtmlString(h, out c);
        return c;
    }
}
