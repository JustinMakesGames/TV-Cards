// Card Memory - gemaakt door Ahmad Alwakked
// Dit script bouwt de hele game zelf op als je op Play drukt. Je hoeft geen UI in te richten.
// Andere delen: MemoryGame.World.cs (lucht, wind, crypte, muis, hartjes) en MemoryGame.Panels.cs (badges, trofeeën, instellingen).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class MemoryGame : MonoBehaviour
{
    // ---------- instellingen ----------
    public const float AnimStep = 0.14f;              // tijd per animatie-plaatje
    static readonly int[] COUNTS = { 4, 6, 8, 12, 16 };
    static readonly Dictionary<int, int> COLS = new Dictionary<int, int> { { 4, 2 }, { 6, 3 }, { 8, 4 }, { 12, 4 }, { 16, 4 } };
    const int MaxLives = 5;

    // kleuren
    static readonly Color BG = Hex("#140a2a"), PANEL = Hex("#24124c"), PANEL_DARK = Hex("#0f0822"), GOLD = Hex("#ffcf4a"),
        WHITE = Color.white, LILAC = Hex("#c8b8ee"), RED = Hex("#ff5a6a"), GREEN = Hex("#7fe07a"),
        TRAY = new Color(0.07f, 0.23f, 0.35f, 0.5f);

    // ---------- data ----------
    public class CharData { public string key, name; public Sprite[] idle; public List<Sprite[]> attacks = new List<Sprite[]>(); }
    List<CharData> chars = new List<CharData>();
    Sprite[] backs; Sprite[][] turns; Sprite heart, heartEmpty;
    Sprite icMus, icMusOff, icSnd, icSndOff, icSet, icTro;
    HashSet<string> got = new HashSet<string>();
    bool worldOk;

    // ---------- spel-status ----------
    int level = 1, score, lives = MaxLives, combo, errors, pairsLeft, cardCount;
    float timeUsed; bool running, locked, dead;
    int backIndex;
    List<CardView> open = new List<CardView>();
    List<CardView> cards = new List<CardView>();
    bool music = true, sound = true;
    float musicVolume = 1f, soundVolume = 1f;
    int lastTick = -1;
    Coroutine checkRoutine, bannerRoutine;
    Sprite starOn, starOff;

    // ---------- UI ----------
    Font font; Canvas canvas; RectTransform stage, tray, gridArea; GridLayoutGroup grid;
    Text tLevel, tTime, tPairs, tCombo, tScore, tColl, banner;
    Image bMusic, bSound;
    List<Image> hearts = new List<Image>(); List<Image> collImgs = new List<Image>();
    GameObject startScreen, overlay;
    AudioSource sfxSrc, musicSrc;

    // De game start vanzelf in een scene die "Memory" of "CardMemory" heet.
    // In een andere scene: zet het script MemoryGame op een leeg GameObject.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        string n = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (n != "CardMemory" && n != "Memory") return;
        if (FindFirstObjectByType<MemoryGame>() == null) new GameObject("Card Memory").AddComponent<MemoryGame>();
    }

    void Start()
    {
        LoadData();
        worldOk = LoadWorld();
        LoadBadges();
        string saved = PlayerPrefs.GetString("pxmem_got", "");
        foreach (var k in saved.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)) if (chars.Any(c => c.key == k)) got.Add(k);

        sfxSrc = gameObject.AddComponent<AudioSource>();
        musicSrc = gameObject.AddComponent<AudioSource>();
        musicSrc.loop = true; musicSrc.clip = Synth.Music();

        var cam = Camera.main;
        if (cam != null) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = BG; }
        var tpl = GameObject.Find(TemplateName);   // jouw bewerkbare Canvas uit de scene
        if (tpl != null) tpl.SetActive(false);
        BuildUI();
        ShowStart();
        if (tpl != null) { ApplyTemplate(tpl.transform, canvas.transform); Destroy(tpl); }
    }

    // ================= BEWERKBAAR CANVAS =================
    // Menu "Card Memory/Zet Canvas in scene (bewerkbaar)" zet het hele scherm als echte objecten in de scene.
    // Wat jij daar aanpast (plek, grootte, kleur, plaatje, tekst, lettergrootte, aan/uit) neemt de game over bij Play.
    public const string TemplateName = "Card Memory Canvas (bewerkbaar)";
    bool baking;

    public GameObject BakeForEditing()
    {
        baking = true;
        try
        {
            LoadData();
            worldOk = LoadWorld();
            LoadBadges();
            BuildUI();
            ShowStart();
            canvas.gameObject.name = TemplateName;
            foreach (var g in canvas.GetComponentsInChildren<Graphic>(true))
            {
                var m = g.gameObject.AddComponent<EditableMark>();
                var im = g as Image; if (im != null) m.origSprite = im.sprite;
                var tx = g as Text; if (tx != null) m.origText = tx.text;
                var ri = g as RawImage; if (ri != null) ri.texture = null;   // lucht/grond worden bij Play live getekend
            }
            return canvas.gameObject;
        }
        finally { baking = false; }
    }

    void ApplyTemplate(Transform from, Transform to)
    {
        CopyLook(from.gameObject, to.gameObject);
        var used = new Dictionary<string, int>();
        for (int i = 0; i < to.childCount; i++)
        {
            var child = to.GetChild(i);
            used.TryGetValue(child.name, out int n); used[child.name] = n + 1;
            var match = FindNth(from, child.name, n);
            if (match != null) ApplyTemplate(match, child);
        }
    }

    static Transform FindNth(Transform parent, string name, int n)
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            var c = parent.GetChild(i);
            if (c.name == name) { if (n == 0) return c; n--; }
        }
        return null;
    }

    static void CopyLook(GameObject a, GameObject b)
    {
        var ra = a.transform as RectTransform; var rb = b.transform as RectTransform;
        if (ra != null && rb != null && b.GetComponent<Canvas>() == null)
        {
            rb.anchorMin = ra.anchorMin; rb.anchorMax = ra.anchorMax; rb.pivot = ra.pivot;
            rb.anchoredPosition = ra.anchoredPosition; rb.sizeDelta = ra.sizeDelta;
            rb.localScale = ra.localScale; rb.localRotation = ra.localRotation;
        }
        if (!a.activeSelf && b.GetComponent<Canvas>() == null) b.SetActive(false);   // de Canvas zelf blijft aan
        var mark = a.GetComponent<EditableMark>();
        var ia = a.GetComponent<Image>(); var ib = b.GetComponent<Image>();
        if (ia != null && ib != null)
        {
            ib.color = ia.color; ib.enabled = ia.enabled; ib.preserveAspect = ia.preserveAspect;
            if (mark == null || ia.sprite != mark.origSprite) ib.sprite = ia.sprite;   // alleen als jij het plaatje veranderde
        }
        var ta = a.GetComponent<Text>(); var tb = b.GetComponent<Text>();
        if (ta != null && tb != null)
        {
            tb.color = ta.color; tb.fontSize = ta.fontSize; tb.alignment = ta.alignment; tb.lineSpacing = ta.lineSpacing; tb.enabled = ta.enabled;
            if (ta.font != null) tb.font = ta.font;
            if (mark == null || ta.text != mark.origText) tb.text = ta.text;          // alleen als jij de tekst veranderde
        }
        var wa = a.GetComponent<RawImage>(); var wb = b.GetComponent<RawImage>();
        if (wa != null && wb != null) wb.color = wa.color;
        var sa = a.GetComponents<Shadow>(); var sb = b.GetComponents<Shadow>();
        for (int i = 0; i < Mathf.Min(sa.Length, sb.Length); i++) { sb[i].effectColor = sa[i].effectColor; sb[i].effectDistance = sa[i].effectDistance; sb[i].enabled = sa[i].enabled; }
    }

    // ================= DATA LADEN =================
    void LoadData()
    {
        backs = new[] { Load("CardMemory/backs/back_0"), Load("CardMemory/backs/back_1") };
        turns = new[] { LoadAll("CardMemory/turn0"), LoadAll("CardMemory/turn1") };
        heart = Load("CardMemory/ui/heart"); heartEmpty = Load("CardMemory/ui/heart_empty");
        icMus = Load("CardMemory/ui/mus"); icMusOff = Load("CardMemory/ui/mus_off");
        icSnd = Load("CardMemory/ui/snd"); icSndOff = Load("CardMemory/ui/snd_off");
        icSet = Load("CardMemory/ui/set"); icTro = Load("CardMemory/ui/tro");
        starOn = Load("CardMemory/ui/star"); starOff = Load("CardMemory/ui/star_off");
        var list = Resources.Load<TextAsset>("CardMemory/characters");
        if (list == null) { Debug.LogError("Card Memory: characters.txt niet gevonden in Resources/CardMemory"); return; }
        foreach (var line in list.text.Split('\n'))
        {
            var p = line.Trim().Split('|');
            if (p.Length < 4) continue;
            var d = new CharData { key = p[0], name = p[1] };
            var all = LoadAll("CardMemory/chars/" + d.key);
            d.idle = all.Where(s => s.name.StartsWith("idle_")).ToArray();
            for (int a = 0; a < 5; a++)
            {
                var at = all.Where(s => s.name.StartsWith("attack" + a + "_")).ToArray();
                if (at.Length > 0) d.attacks.Add(at);
            }
            if (d.idle.Length > 0) chars.Add(d);
        }
    }

    static Sprite Load(string path)
    {
        var s = Resources.Load<Sprite>(path);
        if (s == null) Debug.LogWarning("Card Memory: sprite ontbreekt: " + path);
        return s;
    }

    static Sprite[] LoadAll(string path) { return Resources.LoadAll<Sprite>(path).OrderBy(s => s.name, StringComparer.Ordinal).ToArray(); }

    public Sprite Back(bool hover) { return backs[hover ? 1 - backIndex : backIndex]; }
    public Sprite[] TurnFrames() { return turns[backIndex]; }

    // ================= UI OPBOUWEN (zelfde indeling als de web-versie) =================
    void BuildUI()
    {
        font = Resources.Load<Font>("CardMemory/ui/CardMemoryPixel");   // pixel-art lettertype
        if (font == null) try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
        if (font == null) try { font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
        if (font != null && font.name == "CardMemoryPixel")
        {
            // scherpe pixels: lettertype-plaatje zonder vervaging
            Font.textureRebuilt += f => { if (f == font && f.material != null && f.material.mainTexture != null) f.material.mainTexture.filterMode = FilterMode.Point; };
            if (font.material != null && font.material.mainTexture != null) font.material.mainTexture.filterMode = FilterMode.Point;
        }

        if (!baking && FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem));
            // werkt met het nieuwe én het oude Input System
            var t = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (t != null)
            {
                var m = es.AddComponent(t);
                var mi = t.GetMethod("AssignDefaultActions");   // standaard muis/toetsenbord-acties
                if (mi != null) mi.Invoke(m, null);
            }
            else es.AddComponent<StandaloneInputModule>();
        }
        if (!baking && FindFirstObjectByType<ClickFallback>() == null) gameObject.AddComponent<ClickFallback>();

        var cgo = new GameObject("Card Memory Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = cgo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 100;
        var sc = cgo.GetComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080);
        sc.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;   // het hele 1920x1080-scherm past altijd
        var fill = Stretch(cgo.transform, "Fill").gameObject.AddComponent<Image>(); fill.color = BG; fill.raycastTarget = false;
        stage = (RectTransform)new GameObject("Stage", typeof(RectTransform)).transform;
        stage.SetParent(cgo.transform, false);
        stage.anchorMin = stage.anchorMax = stage.pivot = new Vector2(0.5f, 0.5f);
        stage.sizeDelta = new Vector2(1920, 1080);
        var root = stage;

        // ---- bovenbalk ----
        var bar = Box(root, "TopBar", 12, 12, 1896, 120, PANEL);
        Frame(bar);
        var title = Label(bar, "CARD\nMEMORY", 34, GOLD, 26, 10, 300, 70, TextAnchor.UpperLeft); title.fontStyle = FontStyle.Bold; title.lineSpacing = .85f;
        AddShadow(title, 4);
        Label(bar, "made by Ahmad Alwakked", 18, LILAC, 26, 84, 320, 26, TextAnchor.UpperLeft);
        tLevel = Stat(bar, "Level", 360, 130);
        tTime = Stat(bar, "Time left", 504, 160);
        tPairs = Stat(bar, "Pairs", 678, 130);
        var lifeBox = Box(bar, "Lives", 822, 14, 320, 92, PANEL_DARK);
        Label(lifeBox, "Lives", 20, LILAC, 0, 6, 320, 24, TextAnchor.UpperCenter);
        for (int i = 0; i < MaxLives; i++) hearts.Add(Img(lifeBox, "Heart" + i, 30 + i * 54, 34, 46, 46, heart));
        tCombo = Stat(bar, "Combo", 1156, 130);
        tScore = Stat(bar, "Score", 1300, 190);
        bMusic = IconButton(bar, icMus, 1520, 18, () => { ToggleMusic(); });
        bSound = IconButton(bar, icSnd, 1614, 18, () => { ToggleSound(); });
        IconButton(bar, icTro, 1708, 18, OpenTrophies);
        IconButton(bar, icSet, 1802, 18, OpenSettings);

        // ---- links: uitleg, collectie, badges ----
        var left = Box(root, "Left", 12, 146, 607, 922, PANEL);
        Frame(left);
        Label(left, "How to play", 26, GOLD, 30, 26, 540, 32, TextAnchor.UpperLeft).fontStyle = FontStyle.Bold;
        string[][] how =
        {
            new[] { "1", "Click a card to flip it." },
            new[] { "2", "Find 2 cards that match." },
            new[] { "3", "Wrong? You lose 1 heart." },
            new[] { "4", "Catch a heart: +1 life." },
            new[] { "5", "Beat the clock!" },
        };
        for (int i = 0; i < how.Length; i++)
        {
            float y = 72 + i * 48;
            var nb = Box(left, "Nr" + i, 30, y, 40, 40, GOLD);
            var o = nb.gameObject.AddComponent<Outline>(); o.effectColor = Color.black; o.effectDistance = new Vector2(3, -3);
            Label(nb, how[i][0], 22, Color.black, 0, 0, 40, 40, TextAnchor.MiddleCenter).fontStyle = FontStyle.Bold;
            var t = Label(left, how[i][1], 24, WHITE, 86, y, 500, 40, TextAnchor.MiddleLeft); AddShadow(t, 2);
        }
        Label(left, "Collection", 26, GOLD, 30, 326, 300, 32, TextAnchor.UpperLeft).fontStyle = FontStyle.Bold;
        tColl = Label(left, "0/0", 22, LILAC, 400, 330, 170, 30, TextAnchor.UpperRight);
        var collBox = Box(left, "CollectionGrid", 30, 368, 540, 300, PANEL_DARK);
        for (int i = 0; i < chars.Count; i++)
        {
            int cx = i % 6, cy = i / 6;
            collImgs.Add(Img(collBox, "Coll" + i, 6 + cx * 89, 6 + cy * 96, 84, 90, chars[i].idle[0]));
        }
        BuildBadgeStrip(left, 700);
        Label(left, "Made by Ahmad Alwakked", 18, LILAC, 0, 870, 607, 30, TextAnchor.UpperCenter);

        // ---- rechts: lucht met kaarten ----
        var right = Box(root, "Right", 633, 146, 1275, 678, Hex("#1a0d38"));
        Frame(right);
        var floor = Box(root, "Floor", 633, 838, 1275, 230, Hex("#1a0c14"));
        Frame(floor);
        BuildWorld(right, floor);

        tray = Box(right, "Tray", 0, 0, 100, 100, TRAY);
        tray.anchorMin = tray.anchorMax = tray.pivot = new Vector2(0.5f, 0.5f);
        tray.anchoredPosition = Vector2.zero;
        Frame(tray);
        gridArea = Stretch(tray, "Grid"); gridArea.offsetMin = new Vector2(20, 20); gridArea.offsetMax = new Vector2(-20, -20);
        grid = gridArea.gameObject.AddComponent<GridLayoutGroup>();
        grid.childAlignment = TextAnchor.MiddleCenter;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.spacing = new Vector2(14, 14);

        banner = Label(right, "", 120, new Color(1, 1, 1, 0), 0, 260, 1275, 160, TextAnchor.MiddleCenter);
        banner.fontStyle = FontStyle.Bold; AddShadow(banner, 8);

        DrawCollection();
        RefreshToggles();
    }

    Image IconButton(RectTransform parent, Sprite icon, float x, float y, Action onClick)
    {
        var rt = Box(parent, "Icon Button", x, y, 84, 84, Hex("#3a2070"));
        var bg = rt.GetComponent<Image>(); bg.raycastTarget = true;
        var o1 = rt.gameObject.AddComponent<Outline>(); o1.effectColor = GOLD; o1.effectDistance = new Vector2(3, -3);
        var o2 = rt.gameObject.AddComponent<Outline>(); o2.effectColor = Color.black; o2.effectDistance = new Vector2(3, -3);
        var b = rt.gameObject.AddComponent<UnityEngine.UI.Button>();
        b.onClick.AddListener(() => { ClickFallback.NoteClick(); onClick(); });
        var img = Img(rt, "Icon", 14, 14, 56, 56, icon);
        var s = img.gameObject.AddComponent<Shadow>(); s.effectColor = Color.black; s.effectDistance = new Vector2(3, -3);
        return img;
    }

    // ================= START / LEVELS =================
    void ShowStart()
    {
        if (startScreen != null) Destroy(startScreen);
        startScreen = Box(stage, "StartScreen", 0, 0, 1920, 1080, new Color(0.05f, 0.02f, 0.12f, 0.92f)).gameObject;
        var st = (RectTransform)startScreen.transform;
        var logo = Label(st, "CARD\nMEMORY", 150, GOLD, 0, 120, 1920, 360, TextAnchor.MiddleCenter); logo.fontStyle = FontStyle.Bold;
        AddShadow(logo, 10);
        var show = chars.OrderBy(_ => UnityEngine.Random.value).Take(5).ToList();
        for (int i = 0; i < show.Count; i++)
        {
            var im = Img(st, "Show" + i, 540 + i * 175, 520, 160, 160, show[i].idle[0]);
            if (!baking) StartCoroutine(Bob(im.rectTransform, i * .4f));
        }
        Button(st, "PLAY", 790, 730, 340, 110, () =>
        {
            Destroy(startScreen); startScreen = null;
            if (music) StartMusic();
            Play(Synth.Beep("win", new float[,] { { 523, .1f }, { 659, .1f }, { 784, .1f }, { 1047, .25f } }));
            level = 1; score = 0; lives = MaxLives;
            StartLevel();
        }).fontSize = 54;
        Label(st, "Made by Ahmad Alwakked", 32, LILAC, 0, 880, 1920, 50, TextAnchor.MiddleCenter);
    }

    IEnumerator Bob(RectTransform rt, float offset)
    {
        Vector2 p = rt.anchoredPosition;
        while (rt != null)
        {
            rt.anchoredPosition = p + new Vector2(0, Mathf.Sin((Time.time + offset) * 2.5f) * 12f);
            yield return null;
        }
    }

    void StartLevel()
    {
        if (checkRoutine != null) StopCoroutine(checkRoutine);
        checkRoutine = null;
        ClearRunner();
        cardCount = COUNTS[Mathf.Min(level, 5) - 1];
        combo = 0; errors = 0; timeUsed = 0; running = false; locked = false; dead = false; lastTick = -1;
        pairsLeft = cardCount / 2; open.Clear();
        backIndex = level <= 2 ? 0 : 1;

        foreach (Transform c in gridArea) Destroy(c.gameObject);
        cards.Clear();

        var keys = chars.OrderBy(_ => UnityEngine.Random.value).Take(cardCount / 2).ToList();
        var deck = keys.Concat(keys).OrderBy(_ => UnityEngine.Random.value).ToList();

        // zelfde berekening als de web-versie
        int cols = COLS[cardCount], rows = cardCount / cols;
        float w = 1275 - 76, h = 678 - 72;
        float size = Mathf.Floor(Mathf.Min((w - 14 * (cols - 1)) / cols, (h - 14 * (rows - 1)) / rows, 320));
        grid.constraintCount = cols;
        grid.cellSize = new Vector2(size, size);
        tray.sizeDelta = new Vector2(cols * size + (cols - 1) * 14 + 40, rows * size + (rows - 1) * 14 + 40);

        for (int i = 0; i < deck.Count; i++)
        {
            var go = new GameObject("Card" + i, typeof(RectTransform));
            go.transform.SetParent(gridArea, false);
            var hit = go.AddComponent<Image>(); hit.color = new Color(0, 0, 0, 0);   // klikvlak
            var holder = Stretch(go.transform, "Holder");
            var b = Stretch(holder, "Back").gameObject.AddComponent<Image>();
            var f = Stretch(holder, "Front").gameObject.AddComponent<Image>();
            b.preserveAspect = f.preserveAspect = true;
            b.raycastTarget = f.raycastTarget = false;
            var cv = go.AddComponent<CardView>();
            cv.Setup(this, deck[i], b, f, i * 0.37f);
            cards.Add(cv);
        }
        RefreshHud();
        Banner("LEVEL " + level, 120, WHITE);
    }

    float Limit() { return cardCount * 6 + 10; }
    int Left() { return Mathf.Max(0, Mathf.CeilToInt(Limit() - timeUsed)); }

    void Update()
    {
        UpdateWorld(Mathf.Min(.05f, Time.deltaTime));
        if (!running || dead) return;
        timeUsed += Time.deltaTime;
        int left = Left();
        if (left != lastTick)
        {
            lastTick = left;
            if (left <= 10 && left > 0) Play(Synth.Beep(left <= 5 ? "tick2" : "tick", new float[,] { { left <= 5 ? 990 : 740, .05f } }));
            RefreshHud();
        }
        if (left <= 0) { locked = true; GameOver(true); }
    }

    // ================= KLIKKEN =================
    public void OnCardClicked(CardView c)
    {
        if (locked || dead || c.up || c.done || c.busy || startScreen != null || overlay != null || PanelOpen) return;
        if (!running) running = true;
        c.up = true;
        c.StartCoroutine(c.FlipUp());
        Play(Synth.Beep("flip", new float[,] { { 660, .05f } }));
        open.Add(c);
        if (open.Count < 2) return;
        locked = true;
        checkRoutine = StartCoroutine(Check(open[0], open[1]));
    }

    IEnumerator Check(CardView a, CardView b)
    {
        yield return new WaitForSeconds(0.4f);
        if (a.data == b.data)
        {
            combo++; score += 100 * Mathf.Min(combo, 5);
            a.done = b.done = true;
            Play(Synth.Beep("match", new float[,] { { 660, .07f }, { 880, .07f }, { 1320, .1f } }));
            var atk = a.data.attacks.Count > 0 ? a.data.attacks[UnityEngine.Random.Range(0, a.data.attacks.Count)] : null;
            a.PlayAttack(atk); b.PlayAttack(atk);
            Award("pair"); if (combo >= 3) Award("c3"); if (combo >= 5) Award("c5"); if (score >= 3000) Award("score");
            if (got.Add(a.data.key))
            {
                PlayerPrefs.SetString("pxmem_got", string.Join(",", got)); PlayerPrefs.Save(); DrawCollection();
                if (got.Count >= 8) Award("col8");
                if (got.Count >= chars.Count) Award("col16");
            }
            pairsLeft--; open.Clear(); locked = false; RefreshHud();
            if (combo >= 2) Banner("COMBO x" + combo + "!", 80, GOLD);
            if (pairsLeft == 0) Win();
        }
        else
        {
            errors++; lives--; combo = 0; score = Mathf.Max(0, score - 10);
            Play(Synth.Beep("miss", new float[,] { { 220, .12f }, { 160, .16f } }));
            RefreshHud();
            a.StartCoroutine(a.Shake()); b.StartCoroutine(b.Shake());
            yield return new WaitForSeconds(0.45f);
            a.StartCoroutine(a.FlipDown()); b.StartCoroutine(b.FlipDown());
            yield return new WaitForSeconds(0.3f);
            a.up = b.up = false; open.Clear(); locked = false;
            if (lives <= 0) GameOver(false);
        }
    }

    // ================= WIN / VERLIES =================
    void Win()
    {
        running = false;
        musicSrc.Stop();
        Play(Synth.Victory(), true);
        int left = Left(), bonus = left * 5; score += bonus; RefreshHud();
        if (errors == 0) Award("perf");
        if (left >= Limit() * .6f) Award("fast");
        if (lives == 1) Award("close");
        if (score >= 3000) Award("score");
        if (level + 1 >= 3) Award("l3");
        if (level + 1 >= 5) Award("l5");
        int stars = errors == 0 ? 3 : errors <= 2 ? 2 : 1;
        var p = Overlay("LEVEL\nCOMPLETE!", GOLD);
        StartCoroutine(Confetti((RectTransform)overlay.transform));
        for (int i = 0; i < 3; i++)
        {
            var s = Img(p, "Star" + i, 285 + i * 120, 235, 100, 100, i < stars ? starOn : starOff);
            StartCoroutine(Pop(s.rectTransform));
        }
        Label(p, "Score  " + score + "\nTime bonus  +" + bonus + "\nMistakes  " + errors, 34, WHITE, 0, 350, 900, 170, TextAnchor.MiddleCenter);
        Button(p, "NEXT LEVEL  >", 280, 550, 340, 84, () => { CloseOverlay(); level++; StartLevel(); if (music) StartMusic(); });
    }

    void GameOver(bool timeUp)
    {
        if (dead) return;
        dead = true; running = false; locked = true;
        musicSrc.Stop();
        Play(Synth.Sad(), true);
        var p = Overlay(timeUp ? "TIME'S\nUP!" : "GAME\nOVER", RED);
        Label(p, "You reached level " + level + "\nScore  " + score, 36, WHITE, 0, 300, 900, 150, TextAnchor.MiddleCenter);
        Button(p, "PLAY AGAIN", 280, 550, 340, 84, () => { CloseOverlay(); level = 1; score = 0; lives = MaxLives; StartLevel(); if (music) StartMusic(); });
    }

    RectTransform Overlay(string title, Color col)
    {
        overlay = Box(stage, "Overlay", 0, 0, 1920, 1080, new Color(0, 0, 0, 0.7f)).gameObject;
        var p = Box(overlay.transform, "Panel", 510, 200, 900, 680, PANEL);
        Frame(p);
        var t = Label(p, title, 76, col, 0, 30, 900, 200, TextAnchor.MiddleCenter); t.fontStyle = FontStyle.Bold; AddShadow(t, 6);
        return p;
    }

    void CloseOverlay() { if (overlay != null) Destroy(overlay); overlay = null; }

    IEnumerator Confetti(RectTransform parent)
    {
        Color[] cols = { GOLD, RED, GREEN, Hex("#3fd6f0"), Hex("#c99aff"), WHITE };
        var bits = new List<RectTransform>(); var vel = new List<Vector2>();
        for (int i = 0; i < 70; i++)
        {
            var b = Box(parent, "Confetti", UnityEngine.Random.Range(300f, 1620f), UnityEngine.Random.Range(-300f, -20f), 14, 14, cols[i % cols.Length]);
            b.GetComponent<Image>().raycastTarget = false;
            b.SetAsFirstSibling();
            bits.Add(b); vel.Add(new Vector2(UnityEngine.Random.Range(-60f, 60f), UnityEngine.Random.Range(180f, 360f)));
        }
        for (float t = 0; t < 4f; t += Time.deltaTime)
        {
            for (int i = 0; i < bits.Count; i++)
            {
                if (bits[i] == null) yield break;
                bits[i].anchoredPosition += new Vector2(vel[i].x + Mathf.Sin(t * 4 + i) * 40, -vel[i].y) * Time.deltaTime;
                bits[i].localRotation = Quaternion.Euler(0, 0, t * 200 + i * 20);
            }
            yield return null;
        }
        foreach (var b in bits) if (b != null) Destroy(b.gameObject);
    }

    // ================= HUD =================
    void RefreshHud()
    {
        tLevel.text = level.ToString();
        int l = Left(); tTime.text = (l / 60) + ":" + (l % 60).ToString("00");
        tTime.color = l <= 10 && running ? RED : WHITE;
        tPairs.text = (cardCount / 2 - pairsLeft) + "/" + cardCount / 2;
        tCombo.text = "x" + Mathf.Max(1, combo);
        tScore.text = score.ToString();
        for (int i = 0; i < hearts.Count; i++) hearts[i].sprite = i < lives ? heart : heartEmpty;
    }

    void DrawCollection()
    {
        for (int i = 0; i < chars.Count; i++)
        {
            bool has = got.Contains(chars[i].key);
            collImgs[i].color = has ? Color.white : new Color(0.15f, 0.15f, 0.2f, 1f);
        }
        tColl.text = got.Count + "/" + chars.Count;
    }

    void ToggleMusic()
    {
        music = !music;
        if (music) { if (startScreen == null && overlay == null) StartMusic(); } else musicSrc.Stop();
        RefreshToggles();
    }

    void ToggleSound() { sound = !sound; RefreshToggles(); }

    void RefreshToggles()
    {
        bMusic.sprite = music ? icMus : icMusOff; bMusic.color = music ? Color.white : new Color(1, 1, 1, .5f);
        bSound.sprite = sound ? icSnd : icSndOff; bSound.color = sound ? Color.white : new Color(1, 1, 1, .5f);
    }

    void Banner(string text, int size, Color col)
    {
        if (bannerRoutine != null) StopCoroutine(bannerRoutine);
        bannerRoutine = StartCoroutine(ShowBanner(text, size, col));
    }

    IEnumerator ShowBanner(string text, int size, Color c)
    {
        banner.text = text; banner.fontSize = size;
        for (float t = 0; t < 1.4f; t += Time.deltaTime)
        {
            float a = t < 0.2f ? t / 0.2f : t > 1.0f ? 1f - (t - 1.0f) / 0.4f : 1f;
            banner.color = new Color(c.r, c.g, c.b, a * 0.95f);
            yield return null;
        }
        banner.color = new Color(c.r, c.g, c.b, 0);
    }

    // ================= GELUID =================
    void Play(AudioClip clip, bool isMusic = false)
    {
        if (clip == null || sfxSrc == null) return;
        if (isMusic ? !(music || sound) : !sound) return;
        sfxSrc.PlayOneShot(clip);
    }

    void StartMusic() { musicSrc.volume = musicVolume; if (!musicSrc.isPlaying) musicSrc.Play(); }

    // ================= UI-HULPJES =================
    static Color Hex(string h) { Color c; ColorUtility.TryParseHtmlString(h, out c); return c; }

    // vakje met positie vanaf linksboven (zoals in de web-versie)
    RectTransform Box(Transform parent, string name, float x, float y, float w, float h, Color col)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y); rt.sizeDelta = new Vector2(w, h);
        var img = go.GetComponent<Image>(); img.color = col;
        img.raycastTarget = col.a > 0.5f && name != "Tray";
        return rt;
    }

    RectTransform Stretch(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }

    Image Img(Transform parent, string name, float x, float y, float w, float h, Sprite s)
    {
        var rt = Box(parent, name, x, y, w, h, Color.white);
        var img = rt.GetComponent<Image>(); img.sprite = s; img.preserveAspect = true; img.raycastTarget = false;
        return img;
    }

    Text Label(Transform parent, string text, int size, Color col, float x, float y, float w, float h, TextAnchor anchor)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y); rt.sizeDelta = new Vector2(w, h);
        var t = go.GetComponent<Text>();
        t.font = font; t.text = text; t.fontSize = size; t.color = col; t.alignment = anchor;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        t.gameObject.AddComponent<PixelText>();
        return t;
    }

    Text Stat(Transform bar, string label, float x, float w)
    {
        var b = Box(bar, label, x, 14, w, 92, PANEL_DARK);
        Label(b, label, 20, LILAC, 12, 8, w - 12, 24, TextAnchor.UpperLeft);
        var v = Label(b, "0", 36, WHITE, 12, 40, w - 12, 44, TextAnchor.UpperLeft);
        v.fontStyle = FontStyle.Bold;
        return v;
    }

    Text Button(Transform parent, string text, float x, float y, float w, float h, Action onClick)
    {
        var rt = Box(parent, "Button " + text, x, y, w, h, GOLD);
        var img = rt.GetComponent<Image>(); img.raycastTarget = true;
        var btn = rt.gameObject.AddComponent<UnityEngine.UI.Button>();
        var cb = btn.colors; cb.highlightedColor = new Color(1f, 0.95f, 0.85f); cb.pressedColor = new Color(0.8f, 0.7f, 0.5f); btn.colors = cb;
        btn.onClick.AddListener(() => { ClickFallback.NoteClick(); onClick(); });
        var o = rt.gameObject.AddComponent<Outline>(); o.effectColor = Color.black; o.effectDistance = new Vector2(4, -4);
        var t = Label(rt, text, 28, Color.black, 0, 0, w, h, TextAnchor.MiddleCenter);
        t.fontStyle = FontStyle.Bold;
        return t;
    }

    // pixel-rand: lichte lijn en daarbuiten een zwarte lijn
    void Frame(RectTransform rt)
    {
        if (rt.GetComponent<Image>().color.a < 0.99f)
        {
            // half doorzichtig vak: losse randlijnen
            Line(rt, 0, 0, 1, 0, 6); Line(rt, 0, 1, 1, 1, 6); Line(rt, 0, 0, 0, 1, 6); Line(rt, 1, 0, 1, 1, 6);
            return;
        }
        var o1 = rt.gameObject.AddComponent<Outline>(); o1.effectColor = Hex("#ece6f6"); o1.effectDistance = new Vector2(3, -3);
        var o2 = rt.gameObject.AddComponent<Outline>(); o2.effectColor = Color.black; o2.effectDistance = new Vector2(4, -4);
    }

    void Line(RectTransform parent, float x0, float y0, float x1, float y1, float thick)
    {
        var go = new GameObject("Edge", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(x0, y0); rt.anchorMax = new Vector2(x1, y1);
        rt.sizeDelta = new Vector2(x0 == x1 ? thick : 0, y0 == y1 ? thick : 0);
        var img = go.GetComponent<Image>(); img.color = Hex("#3fd6f0"); img.raycastTarget = false;
    }

    static void AddShadow(Text t, float d)
    {
        var s = t.gameObject.AddComponent<Shadow>(); s.effectColor = Color.black; s.effectDistance = new Vector2(d, -d);
    }
}
