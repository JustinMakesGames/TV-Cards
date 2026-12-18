// De wereld rond de kaarten: nachtlucht met kasteel, wind en sneeuw,
// en onderin de vampier-crypte met de muis, vleermuizen en het hartje dat wegrent.
// Dit is dezelfde code als in de web-versie, maar dan in C#.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class MemoryGame
{
    // ---------- maten (zoals de web-versie) ----------
    const int P = 5;          // 1 pixel van de grond = 5 schermpixels
    int FW, FH;               // grond in pixels (255 x 46)
    int WW, WH;               // lucht in pixels (318 x 169)
    int[] TY;                 // hoogte van de muizengang per x
    List<float[]> stars = new List<float[]>();
    List<float[]> sparkles = new List<float[]>();
    List<int[]> candles = new List<int[]>();

    class Bat { public float hx, hy, x, y, t; public bool fly; public int dir; }
    List<Bat> bats = new List<Bat>();

    class Gust { public float x, y, len, sp, ph, a; }
    class Flake { public float x, y, v, ph; public bool big; }
    class Mote { public float x, y, sp, ph; }
    List<Gust> gusts = new List<Gust>();
    List<Flake> snow = new List<Flake>();
    List<Mote> motes = new List<Mote>();

    PixelLayer windLayer, floorLayer;
    Color32[] floorBase;
    RectTransform rightPanel, floorPanel;

    // de muis
    float mouseX = 10f, mouseEat; int mouseDir = 1; bool chasing;

    // het hartje dat wegrent
    class Runner
    {
        public RectTransform rt; public Image img;
        public float x, v, speed, size, life, ghost; public int dir; public bool near;
    }
    Runner runner;
    Sprite runHeart, runHeartGhost;
    float spawnTimer;

    static readonly Color32 C_BLACK = new Color32(0, 0, 0, 255);

    // ================= OPBOUWEN =================
    bool LoadWorld()
    {
        var txt = Resources.Load<TextAsset>("CardMemory/world/world");
        var floorTex = Resources.Load<Texture2D>("CardMemory/world/floor");
        if (txt == null || floorTex == null) { Debug.LogWarning("Card Memory: world-bestanden ontbreken"); return false; }
        var lines = txt.text.Replace("\r", "").Split('\n');
        var head = lines[0].Split(' ');
        FW = int.Parse(head[0]); FH = int.Parse(head[1]); WW = int.Parse(head[2]); WH = int.Parse(head[3]);
        var t = lines[1].Split(' ');
        TY = new int[t.Length];
        for (int i = 0; i < t.Length; i++) TY[i] = int.Parse(t[i]);
        stars = ParseList(lines[2]); sparkles = ParseList(lines[3]);
        foreach (var c in ParseList(lines[4])) candles.Add(new[] { (int)c[0], (int)c[1] });
        foreach (var b in ParseList(lines[5])) bats.Add(new Bat { hx = b[0], hy = b[1], x = b[0], y = b[1] });
        try { floorBase = floorTex.GetPixels32(); }
        catch { Debug.LogWarning("Card Memory: floor.png is niet leesbaar. Kies Card Memory > Maak scene en open, of zet Read/Write aan."); return false; }
        runHeart = Load("CardMemory/ui/runheart"); runHeartGhost = Load("CardMemory/ui/runheart_ghost");
        return true;
    }

    static List<float[]> ParseList(string line)
    {
        var list = new List<float[]>();
        if (string.IsNullOrEmpty(line)) return list;
        foreach (var item in line.Split(';'))
        {
            var p = item.Trim().Split(' ');
            var v = new float[p.Length];
            for (int i = 0; i < p.Length; i++) v[i] = float.Parse(p[i], System.Globalization.CultureInfo.InvariantCulture);
            list.Add(v);
        }
        return list;
    }

    int Ty(int x) { return TY[Mathf.Clamp(x, 0, TY.Length - 1)]; }

    void BuildWorld(RectTransform right, RectTransform floor)
    {
        rightPanel = right; floorPanel = floor;
        if (!worldOk) return;

        // lucht: vaste tekening + laag met sterren, wind en sneeuw
        var sky = Img(right, "Sky", 0, 0, right.sizeDelta.x, right.sizeDelta.y, Load("CardMemory/world/scene"));
        sky.preserveAspect = false;
        windLayer = new PixelLayer(WW, WH);
        var w = new GameObject("Wind", typeof(RectTransform), typeof(RawImage));
        w.transform.SetParent(right, false);
        var wr = (RectTransform)w.transform; Stretch01(wr);
        var raw = w.GetComponent<RawImage>(); raw.texture = windLayer.tex; raw.raycastTarget = false;

        // grond
        floorLayer = new PixelLayer(FW, FH);
        var f = new GameObject("Crypt", typeof(RectTransform), typeof(RawImage));
        f.transform.SetParent(floor, false);
        var fr = (RectTransform)f.transform; Stretch01(fr);
        var fraw = f.GetComponent<RawImage>(); fraw.texture = floorLayer.tex; fraw.raycastTarget = false;
    }

    static void Stretch01(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    // ================= ELKE FRAME =================
    void UpdateWorld(float dt)
    {
        if (!worldOk || windLayer == null) return;
        float now = Time.time * 1000f;     // milliseconden, zoals in JavaScript
        bool playing = running && !dead && overlay == null && startScreen == null && !PanelOpen;

        // muis + hartje
        if (mouseEat > 0) mouseEat -= dt;
        else if (runner != null && !(runner.ghost > 0))
        {
            chasing = true;
            float target = (runner.x + runner.size / 2f) / P - 8f;
            mouseDir = target < mouseX ? -1 : 1;
            mouseX += mouseDir * Mathf.Min(150f / P * dt, Mathf.Abs(target - mouseX));
            mouseX = Mathf.Clamp(mouseX, 3, FW - 20);
            MoveHeart(dt);
        }
        else
        {
            chasing = runner != null;
            mouseX += mouseDir * (runner != null ? 150f / P : 22f) * dt;
            if (mouseX > FW - 20) { mouseX = FW - 20; mouseDir = -1; }
            if (mouseX < 3) { mouseX = 3; mouseDir = 1; }
            if (runner != null) MoveHeart(dt);
        }
        spawnTimer += dt;
        if (spawnTimer >= 1f)
        {
            spawnTimer = 0f;
            if (playing && runner == null && lives < MaxLives && Random.value < HeartChance()) SpawnHeart();
        }

        DrawFloor(now, dt);
        DrawWind(dt, now);
    }

    // ---------- lucht ----------
    Gust NewGust(float? x = null)
    {
        return new Gust { x = x ?? (-80 - Random.value * 80), y = 2 + Random.value * (WH - 4), len = 30 + Random.value * 50, sp = 40 + Random.value * 50, ph = Random.value * 6, a = .2f + Random.value * .2f };
    }

    void DrawWind(float dt, float now)
    {
        var L = windLayer;
        while (motes.Count < WW * WH / 1400) motes.Add(new Mote { x = Random.value * WW, y = Random.value * WH, sp = 6 + Random.value * 10, ph = Random.value * 6 });
        L.Clear();
        // twinkelende sterren
        var white = new Color32(255, 255, 255, 255); var warm = PixelLayer.Hex("#fff6c0");
        foreach (var s in stars)
        {
            float t = Mathf.Sin(now / 400f + s[2] * 3f);
            if (t > .55f)
            {
                bool big = s.Length > 3 && s[3] > 0;
                var c = big ? warm : white; int x = (int)s[0], y = (int)s[1];
                L.Set(x, y, c);
                if (big && t > .85f) { L.Fill(c, x - 1, y, 3, 1); L.Fill(c, x, y - 1, 1, 3); }
            }
        }
        // lange windstrepen
        while (gusts.Count < Mathf.Max(2, WW * WH / 2400)) gusts.Add(NewGust(Random.value * WW));
        var gc = PixelLayer.Hex("#e6d7ff");
        for (int i = 0; i < gusts.Count; i++)
        {
            var g = gusts[i];
            g.x += g.sp * dt;
            if (g.x - g.len > WW) { gusts[i] = NewGust(); continue; }
            for (int k = 0; k < g.len; k++)
            {
                int xx = Mathf.RoundToInt(g.x - k);
                int yy = Mathf.RoundToInt(g.y + 2.5f * Mathf.Sin((g.x - k) * .07f + g.ph + now / 900f));
                float tt = Mathf.Sin(Mathf.PI * k / g.len);
                L.Blend(xx, yy, gc, g.a * tt); L.Blend(xx, yy + 1, gc, g.a * tt);
            }
        }
        // sneeuw
        while (snow.Count < WW * WH / 800) snow.Add(new Flake { x = Random.value * WW, y = Random.value * WH, v = 16 + Random.value * 16, ph = Random.value * 6, big = Random.value < .25f });
        foreach (var f in snow)
        {
            f.y += f.v * dt;
            if (f.y > WH + 2) { f.y = -2; f.x = Random.value * WW; }
            int xx = Mathf.RoundToInt(f.x + 2 * Mathf.Sin(f.y * .08f + f.ph + now / 1500f)), yy = Mathf.RoundToInt(f.y);
            var c = new Color32(255, 255, 255, 230);
            if (f.big) { L.Fill(c, xx, yy - 1, 1, 3); L.Fill(c, xx - 1, yy, 3, 1); } else L.Set(xx, yy, c);
        }
        // zwevende lichtjes
        foreach (var m in motes)
        {
            m.x += m.sp * dt; if (m.x > WW) m.x = -2;
            int yy = Mathf.RoundToInt(m.y + 3 * Mathf.Sin(m.x * .05f + m.ph));
            float tw = Mathf.Sin(now / 250f + m.ph);
            L.Set(Mathf.RoundToInt(m.x), yy, tw > .6f ? new Color32(255, 230, 140, 230) : new Color32(190, 220, 255, 102));
        }
        L.Apply();
    }

    // ---------- crypte ----------
    void DrawFloor(float now, float dt)
    {
        var L = floorLayer;
        L.CopyFrom(floorBase);
        // glinsterende bloed-kristallen
        var spark = PixelLayer.Hex("#ffd0d6");
        foreach (var s in sparkles)
            if (Mathf.Sin(now / 300f + s[2]) > .85f) { int x = (int)s[0], y = (int)s[1]; L.Fill(spark, x, y - 1, 1, 3); L.Fill(spark, x - 1, y, 3, 1); }
        // kaarsjes
        for (int i = 0; i < candles.Count; i++)
        {
            int x = candles[i][0], y = candles[i][1], fl = (int)(now / 120f + i) % 3;
            L.BlendFill(PixelLayer.Hex("#ffcf4a"), x - 2, y - 2, 5, 5, .18f);
            L.Fill(PixelLayer.Hex("#ff8a2a"), x, y + (fl == 1 ? 0 : 1), 1, fl == 1 ? 2 : 1);
            L.Set(x, y + 1, PixelLayer.Hex("#fff2a8"));
        }
        // vleermuizen: vliegen weg als de muis eraan komt
        float mx = mouseX + 8; var red = PixelLayer.Hex("#ff3a50");
        foreach (var b in bats)
        {
            if (!b.fly && Mathf.Abs(mx - b.hx) < 18) { b.fly = true; b.t = 0; b.dir = Random.value < .5f ? -1 : 1; }
            if (b.fly)
            {
                b.t += dt; b.x = b.hx + b.dir * b.t * 40; b.y = b.hy - Mathf.Sin(b.t * 3) * 3 - b.t * 2;
                if (b.t > 2.4f) { b.fly = false; b.x = b.hx; b.y = b.hy; }
            }
            int x = Mathf.RoundToInt(b.x), y = Mathf.RoundToInt(b.y);
            if (!b.fly) { L.Fill(C_BLACK, x - 1, y, 3, 4); L.Fill(PixelLayer.Hex("#3a2a4a"), x, y, 1, 3); L.Set(x, y + 2, red); L.Set(x, y - 1, C_BLACK); }
            else
            {
                bool up = (int)(now / 90f) % 2 == 1;
                L.Fill(C_BLACK, x - 1, y, 3, 2); L.Set(x, y, red);
                if (up) { L.Fill(C_BLACK, x - 4, y - 2, 3, 1); L.Fill(C_BLACK, x + 2, y - 2, 3, 1); L.Set(x - 2, y - 1, C_BLACK); L.Set(x + 2, y - 1, C_BLACK); }
                else { L.Fill(C_BLACK, x - 4, y + 1, 3, 1); L.Fill(C_BLACK, x + 2, y + 1, 3, 1); }
            }
        }
        // de muis
        int frame = mouseEat > 0 ? (int)(now / 80f) % 2 : (int)(now / (chasing ? 70f : 110f)) % 2;
        DrawMouse(mouseX, Ty(Mathf.RoundToInt(mouseX + 8)) + 5, frame);
        L.Apply();
    }

    void MFill(Color32 c, float ox, float oy, int lx, int ly, int w, int h)
    {
        int x = Mathf.RoundToInt(ox), y = Mathf.RoundToInt(oy);
        int left = mouseDir < 0 ? x + 16 - lx - w : x + lx;
        floorLayer.Fill(c, left, y + ly, w, h);
    }

    void DrawMouse(float x, float y, int frame)
    {
        int by = frame == 1 ? -1 : 0;
        Color32 pink = PixelLayer.Hex("#d77a9a"), dark = PixelLayer.Hex("#2a2a33"), fur = PixelLayer.Hex("#9a9aa8"),
            light = PixelLayer.Hex("#b9b9c6"), belly = PixelLayer.Hex("#e2e2ea"), nose = PixelLayer.Hex("#f19ab5"), leg = PixelLayer.Hex("#6f6f7c");
        MFill(pink, x, y, 0, by - 5, 2, 1); MFill(pink, x, y, -1, by - 4, 1, 1); MFill(pink, x, y, -2, by - 3, 1, 1);
        MFill(dark, x, y, 2, by - 8, 10, 6); MFill(fur, x, y, 2, by - 7, 9, 5); MFill(light, x, y, 3, by - 7, 6, 1); MFill(belly, x, y, 4, by - 3, 6, 1);
        MFill(dark, x, y, 10, by - 9, 5, 5); MFill(fur, x, y, 10, by - 8, 4, 4); MFill(fur, x, y, 14, by - 7, 1, 2); MFill(nose, x, y, 15, by - 6, 1, 1);
        MFill(dark, x, y, 10, by - 11, 3, 3); MFill(fur, x, y, 10, by - 10, 2, 2); MFill(nose, x, y, 11, by - 10, 1, 1);
        MFill(C_BLACK, x, y, 12, by - 7, 1, 1);
        int l = frame;
        MFill(leg, x, y, 3 + l, by - 2, 1, 2); MFill(leg, x, y, 8 + l, by - 2, 1, 2); MFill(leg, x, y, 5 - l, by - 2, 1, 2); MFill(leg, x, y, 10 - l, by - 2, 1, 2);
    }

    // ---------- het hartje ----------
    int HL { get { return Mathf.Min(level, 6); } }
    float HeartChance() { return Mathf.Max(.012f, .04f - (HL - 1) * .007f); }

    void SpawnHeart()
    {
        float size = Mathf.Max(24, 50 - (HL - 1) * 6);
        float fw = floorPanel.sizeDelta.x;
        var go = new GameObject("Running Heart", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(floorPanel, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(size, size);
        var img = go.GetComponent<Image>(); img.sprite = runHeart; img.preserveAspect = true;
        var click = go.AddComponent<HeartClick>(); click.game = this;
        float mxs = (mouseX + 8) * P;
        runner = new Runner { rt = rt, img = img, x = mxs < fw / 2 ? fw * .75f : fw * .15f, dir = Random.value < .5f ? -1 : 1,
            speed = 60 + (HL - 1) * 40, size = size, life = Mathf.Max(4, 10 - (HL - 1) * 1.5f) };
        PlaceHeart(0f);
    }

    void PlaceHeart(float extraUp)
    {
        var r = runner;
        float y = (Ty(Mathf.RoundToInt((r.x + r.size / 2f) / P)) + 5) * P - r.size - extraUp;
        float hop = Mathf.Abs(Mathf.Sin(Time.time * (r.v > 5 ? 20f : 4f))) * 6f;   // huppelen
        r.rt.anchoredPosition = new Vector2(r.x, -(y - hop));
    }

    public void HeartClicked()
    {
        if (runner == null || runner.ghost > 0) return;
        CatchHeart("Got it! +1 life", false);
        Award("catch");
    }

    void MoveHeart(float dt)
    {
        var r = runner; float fw = floorPanel.sizeDelta.x, mxs = (mouseX + 8) * P, hc = r.x + r.size / 2f, d = Mathf.Abs(hc - mxs);
        r.life -= dt;
        if (r.ghost > 0)
        {
            r.ghost -= dt;
            if (r.ghost <= 0) { r.img.sprite = runHeart; r.img.color = Color.white; r.near = false; }
            PlaceHeart(14);
            if (r.life <= 0) HeartGone();
            return;
        }
        if (d < 230 && !r.near)
        {
            r.near = true;
            if (Random.value < Mathf.Min(.7f, .25f + (level - 1) * .1f))
            {
                // soms wordt het hartje een spookje
                r.ghost = 1.8f; r.img.sprite = runHeartGhost; r.img.color = new Color(1, 1, 1, .35f);
                Award("ghost"); FloatText("Boo!", r.x);
                Play(Synth.Beep("boo", new float[,] { { 300, .08f }, { 200, .12f } }));
                return;
            }
        }
        if (d >= 260) r.near = false;
        if (d < 230) { r.dir = hc < mxs ? -1 : 1; r.v = Mathf.Min(r.speed * 1.7f, r.v + r.speed * 4 * dt); }
        else r.v = Mathf.Max(0, r.v - r.speed * 2 * dt);
        r.x += r.dir * r.v * dt;
        r.x = Mathf.Clamp(r.x, 0, fw - r.size);
        PlaceHeart(0);
        if (d < r.size / 2 + 14) { CatchHeart("Yum! +1 life", true); Award("mouse"); return; }
        if (r.life <= 0) HeartGone();
    }

    void HeartGone()
    {
        FloatText("Gone!", runner.x);
        Destroy(runner.rt.gameObject); runner = null;
    }

    void CatchHeart(string txt, bool eat)
    {
        if (runner == null) return;
        var r = runner; runner = null;
        if (eat) { mouseEat = .6f; Play(Synth.Beep("eat", new float[,] { { 520, .05f }, { 1, .03f }, { 520, .05f }, { 1, .03f }, { 780, .1f } })); }
        else Play(Synth.Beep("life", new float[,] { { 660, .06f }, { 990, .1f } }));
        FloatText(txt, r.x);
        if (lives < MaxLives) StartCoroutine(FlyHeart(r.rt));
        else Destroy(r.rt.gameObject);
    }

    // het hartje vliegt naar de levens bovenin
    IEnumerator FlyHeart(RectTransform from)
    {
        from.GetComponent<Image>().raycastTarget = false;
        from.SetParent(stage, true);
        int slot = Mathf.Clamp(lives, 0, hearts.Count - 1);
        var target = hearts[slot].rectTransform;
        Vector3 a = from.position; Vector2 sa = from.sizeDelta;
        for (float t = 0; t < .7f; t += Time.deltaTime)
        {
            if (from == null) yield break;
            float k = Mathf.SmoothStep(0, 1, t / .7f);
            from.position = Vector3.Lerp(a, target.position, k);
            from.sizeDelta = Vector2.Lerp(sa, target.sizeDelta, k);
            yield return null;
        }
        if (from != null) Destroy(from.gameObject);
        if (lives < MaxLives) { lives++; RefreshHud(); StartCoroutine(Pop(hearts[lives - 1].rectTransform)); }
    }

    IEnumerator Pop(RectTransform rt)
    {
        for (float t = 0; t < .35f; t += Time.deltaTime)
        {
            float s = 1f + Mathf.Sin(t / .35f * Mathf.PI) * .4f;
            rt.localScale = new Vector3(s, s, 1); yield return null;
        }
        rt.localScale = Vector3.one;
    }

    void FloatText(string txt, float x)
    {
        var t = Label(floorPanel, txt, 26, GOLD, Mathf.Max(0, x), floorPanel.sizeDelta.y * .3f, 400, 40, TextAnchor.UpperLeft);
        t.fontStyle = FontStyle.Bold; AddShadow(t, 3);
        StartCoroutine(FloatUp(t));
    }

    IEnumerator FloatUp(Text t)
    {
        var rt = t.rectTransform; Vector2 p = rt.anchoredPosition; Color c = t.color;
        for (float k = 0; k < 1.2f; k += Time.deltaTime)
        {
            rt.anchoredPosition = p + new Vector2(0, k * 40);
            t.color = new Color(c.r, c.g, c.b, 1f - Mathf.Max(0, k - .6f) / .6f);
            yield return null;
        }
        Destroy(t.gameObject);
    }

    void ClearRunner()
    {
        if (runner != null && runner.rt != null) Destroy(runner.rt.gameObject);
        runner = null;
    }
}
