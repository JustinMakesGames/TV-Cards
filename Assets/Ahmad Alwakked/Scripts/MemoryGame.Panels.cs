// Badges, trofeeën, meldingen en het instellingen-menu.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class MemoryGame
{
    static readonly string[][] BADGES =
    {
        new[] { "pair", "First Pair", "Find your first pair" },
        new[] { "c3", "Combo x3", "Make a combo of 3" },
        new[] { "c5", "Combo Master", "Make a combo of 5" },
        new[] { "perf", "Perfect", "Win a level with no mistakes" },
        new[] { "fast", "Speedy", "Win a level very fast" },
        new[] { "close", "Close Call", "Win a level with 1 life left" },
        new[] { "catch", "Heart Catcher", "Catch a running heart" },
        new[] { "mouse", "Mouse Snack", "Let the mouse eat a heart" },
        new[] { "ghost", "Boo!", "See a heart turn into a ghost" },
        new[] { "l3", "Gold Cards", "Reach level 3" },
        new[] { "l5", "Champion", "Reach level 5" },
        new[] { "col8", "Collector", "Find 8 characters" },
        new[] { "col16", "Complete", "Find all characters" },
        new[] { "score", "High Score", "Get 3000 points" },
    };
    static readonly string[] CUP_NAMES = { "Bronze", "Silver", "Gold" };
    static readonly int[] CUP_NEED = { 5, 10, 14 };

    HashSet<string> badges = new HashSet<string>();
    Dictionary<string, Sprite> badgeSprites = new Dictionary<string, Sprite>();
    Sprite[] cupSprites;
    List<Image> badgeStrip = new List<Image>();
    Text tBadges;

    GameObject trophyPanel, settingsPanel;
    bool wasRunningBeforePanel;
    bool PanelOpen { get { return trophyPanel != null || settingsPanel != null; } }

    RectTransform toast;
    readonly Queue<object[]> toastQueue = new Queue<object[]>();
    bool toastBusy;

    static readonly Color LOCKED = new Color(0.22f, 0.2f, 0.3f, 1f);

    // ================= BADGES =================
    void LoadBadges()
    {
        foreach (var b in BADGES) badgeSprites[b[0]] = Load("CardMemory/ui/badge_" + b[0]);
        cupSprites = new[] { Load("CardMemory/ui/cup_bronze"), Load("CardMemory/ui/cup_silver"), Load("CardMemory/ui/cup_gold") };
        foreach (var k in PlayerPrefs.GetString("pxmem_badges", "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)) badges.Add(k);
    }

    void SaveBadges()
    {
        PlayerPrefs.SetString("pxmem_badges", string.Join(",", badges));
        PlayerPrefs.Save();
    }

    public void Award(string id)
    {
        if (badges.Contains(id)) return;
        string[] b = Array.Find(BADGES, x => x[0] == id);
        if (b == null) return;
        int before = badges.Count;
        badges.Add(id); SaveBadges();
        toastQueue.Enqueue(new object[] { badgeSprites[id], "BADGE UNLOCKED!", b[1], b[2] });
        for (int i = 0; i < 3; i++)
            if (before < CUP_NEED[i] && badges.Count >= CUP_NEED[i])
                toastQueue.Enqueue(new object[] { cupSprites[i], "TROPHY!", CUP_NAMES[i] + " Trophy", "You earned " + CUP_NEED[i] + " badges" });
        DrawBadges();
        if (!toastBusy) StartCoroutine(RunToasts());
    }

    void BuildBadgeStrip(RectTransform left, float y)
    {
        Label(left, "Badges", 24, GOLD, 30, y, 300, 30, TextAnchor.UpperLeft).fontStyle = FontStyle.Bold;
        tBadges = Label(left, "0/14", 22, LILAC, 400, y + 2, 170, 30, TextAnchor.UpperRight);
        var strip = Box(left, "BadgeStrip", 30, y + 40, 540, 64, PANEL_DARK);
        var img = strip.GetComponent<Image>(); img.raycastTarget = true;
        var btn = strip.gameObject.AddComponent<UnityEngine.UI.Button>();
        btn.onClick.AddListener(() => { ClickFallback.NoteClick(); OpenTrophies(); });
        for (int i = 0; i < BADGES.Length; i++)
            badgeStrip.Add(Img(strip, "Badge" + i, 8 + i * 37.5f, 14, 36, 36, badgeSprites[BADGES[i][0]]));
        DrawBadges();
    }

    void DrawBadges()
    {
        for (int i = 0; i < badgeStrip.Count; i++) badgeStrip[i].color = badges.Contains(BADGES[i][0]) ? Color.white : LOCKED;
        if (tBadges != null) tBadges.text = badges.Count + "/" + BADGES.Length;
    }

    // ================= MELDING BOVENIN =================
    IEnumerator RunToasts()
    {
        toastBusy = true;
        while (toastQueue.Count > 0)
        {
            var t = toastQueue.Dequeue();
            if (toast != null) Destroy(toast.gameObject);
            toast = Box(stage, "Toast", 610, -220, 700, 110, PANEL);
            Frame(toast);
            Img(toast, "Icon", 20, 15, 80, 80, (Sprite)t[0]);
            Label(toast, (string)t[1], 18, GREEN, 120, 14, 560, 24, TextAnchor.UpperLeft).fontStyle = FontStyle.Bold;
            Label(toast, (string)t[2], 26, GOLD, 120, 40, 560, 32, TextAnchor.UpperLeft).fontStyle = FontStyle.Bold;
            Label(toast, (string)t[3], 22, WHITE, 120, 74, 560, 28, TextAnchor.UpperLeft);
            Play(Synth.Beep("toast", new float[,] { { 660, .07f }, { 880, .07f }, { 1320, .16f } }));
            yield return StartCoroutine(Slide(toast, -220, 150, .45f));
            yield return new WaitForSecondsRealtime(2.6f);
            yield return StartCoroutine(Slide(toast, 150, -220, .35f));
            if (toast != null) Destroy(toast.gameObject);
            toast = null;
        }
        toastBusy = false;
    }

    IEnumerator Slide(RectTransform rt, float fromY, float toY, float time)
    {
        for (float t = 0; t < time; t += Time.unscaledDeltaTime)
        {
            if (rt == null) yield break;
            float k = t / time; k = 1f - (1f - k) * (1f - k);
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -Mathf.Lerp(fromY, toY, k));
            yield return null;
        }
        if (rt != null) rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -toY);
    }

    // ================= PANELEN =================
    void PausePanel()
    {
        if (!PanelOpen) wasRunningBeforePanel = running;
        running = false;
    }

    void ResumePanel()
    {
        if (!PanelOpen && wasRunningBeforePanel && !dead && overlay == null) running = true;
        wasRunningBeforePanel = false;
    }

    RectTransform PanelBase(out GameObject holder, string title, float w, float h)
    {
        holder = Box(stage, "Panel " + title, 0, 0, 1920, 1080, new Color(0, 0, 0, 0.75f)).gameObject;
        var p = Box(holder.transform, "Panel", (1920 - w) / 2, (1080 - h) / 2, w, h, PANEL);
        Frame(p);
        var ribbon = Box(p, "Ribbon", w / 2 - 200, -30, 400, 70, Hex("#e23b4e"));
        Frame(ribbon);
        var t = Label(ribbon, title, 38, WHITE, 0, 0, 400, 70, TextAnchor.MiddleCenter);
        t.fontStyle = FontStyle.Bold; AddShadow(t, 4);
        return p;
    }

    // ---------- trofeeën ----------
    public void OpenTrophies()
    {
        if (PanelOpen) return;
        PausePanel();
        Play(Synth.Beep("flip", new float[,] { { 660, .05f } }));
        var p = PanelBase(out trophyPanel, "TROPHIES", 1180, 900);
        for (int i = 0; i < 3; i++)
        {
            bool has = badges.Count >= CUP_NEED[i];
            var c = Box(p, "Cup" + i, 590 - 330 + i * 230 - 100, 60, 200, 210, PANEL_DARK);
            var ci = Img(c, "Cup", 50, 12, 100, 100, cupSprites[i]);
            ci.color = has ? Color.white : LOCKED;
            Label(c, CUP_NAMES[i].ToUpper(), 22, has ? GOLD : LILAC, 0, 120, 200, 30, TextAnchor.UpperCenter).fontStyle = FontStyle.Bold;
            Label(c, has ? "Unlocked!" : Mathf.Min(badges.Count, CUP_NEED[i]) + " / " + CUP_NEED[i] + " badges", 20, has ? GREEN : LILAC, 0, 158, 200, 30, TextAnchor.UpperCenter);
        }
        for (int i = 0; i < BADGES.Length; i++)
        {
            bool has = badges.Contains(BADGES[i][0]);
            int col = i % 3, row = i / 3;
            var b = Box(p, "Row" + i, 40 + col * 370, 300 + row * 92, 360, 84, PANEL_DARK);
            Img(b, "Icon", 12, 12, 60, 60, badgeSprites[BADGES[i][0]]).color = has ? Color.white : LOCKED;
            Label(b, BADGES[i][1], 20, has ? GOLD : LILAC, 84, 10, 270, 26, TextAnchor.UpperLeft).fontStyle = FontStyle.Bold;
            var d = Label(b, BADGES[i][2], 18, has ? WHITE : LILAC, 84, 38, 270, 44, TextAnchor.UpperLeft);
            d.horizontalOverflow = HorizontalWrapMode.Wrap;
        }
        Button(p, "CLOSE", 390, 800, 400, 70, CloseTrophies);
    }

    void CloseTrophies()
    {
        if (trophyPanel != null) Destroy(trophyPanel);
        trophyPanel = null;
        ResumePanel();
    }

    // ---------- instellingen ----------
    Text tSetMusic, tSetSound;

    public void OpenSettings()
    {
        if (PanelOpen) return;
        PausePanel();
        Play(Synth.Beep("flip", new float[,] { { 660, .05f } }));
        var p = PanelBase(out settingsPanel, "SETTINGS", 760, 820);
        float y = 70;
        SettingRow(p, "Music", y); tSetMusic = Button(p, "", 520, y + 12, 180, 56, () => { ToggleMusic(); SyncSettings(); }); y += 90;
        SettingRow(p, "Music volume", y); MakeSlider(p, 400, y + 14, 300, 52, musicVolume, v => { musicVolume = v; musicSrc.volume = v; }); y += 90;
        SettingRow(p, "Sound effects", y); tSetSound = Button(p, "", 520, y + 12, 180, 56, () => { ToggleSound(); SyncSettings(); }); y += 90;
        SettingRow(p, "Sound volume", y); MakeSlider(p, 400, y + 14, 300, 52, soundVolume, v => { soundVolume = v; sfxSrc.volume = v; Play(Synth.Beep("flip", new float[,] { { 660, .05f } })); }); y += 110;
        Button(p, "RESTART LEVEL", 60, y, 640, 64, () => { CloseSettings(false); StartLevel(); }); y += 82;
        Button(p, "MAIN MENU", 60, y, 640, 64, () => { CloseSettings(false); level = 1; score = 0; lives = MaxLives; StartLevel(); musicSrc.Stop(); ShowStart(); }); y += 82;
        Text reset = null;
        reset = Button(p, "RESET PROGRESS", 60, y, 640, 64, () =>
        {
            got.Clear(); badges.Clear();
            PlayerPrefs.DeleteKey("pxmem_got"); PlayerPrefs.DeleteKey("pxmem_badges"); PlayerPrefs.Save();
            DrawCollection(); DrawBadges();
            reset.text = "PROGRESS CLEARED";
        });
        reset.transform.parent.GetComponent<Image>().color = Hex("#e24a5a");
        y += 100;
        Button(p, "CLOSE", 60, y, 640, 64, () => CloseSettings(true));
        SyncSettings();
    }

    void SettingRow(RectTransform p, string label, float y)
    {
        var r = Box(p, "Row " + label, 40, y, 680, 80, PANEL_DARK);
        Label(r, label, 28, WHITE, 24, 0, 360, 80, TextAnchor.MiddleLeft);
    }

    void SyncSettings()
    {
        if (tSetMusic != null) { tSetMusic.text = music ? "ON" : "OFF"; tSetMusic.transform.parent.GetComponent<Image>().color = music ? GREEN : RED; }
        if (tSetSound != null) { tSetSound.text = sound ? "ON" : "OFF"; tSetSound.transform.parent.GetComponent<Image>().color = sound ? GREEN : RED; }
    }

    void CloseSettings(bool resume)
    {
        if (settingsPanel != null) Destroy(settingsPanel);
        settingsPanel = null;
        if (resume) ResumePanel(); else wasRunningBeforePanel = false;
    }

    // schuifje van code gemaakt
    Slider MakeSlider(RectTransform parent, float x, float y, float w, float h, float value, Action<float> onChange)
    {
        var root = Box(parent, "Slider", x, y, w, h, new Color(0, 0, 0, 0));
        var bg = Stretch(root, "Background"); bg.offsetMin = new Vector2(0, h * .35f); bg.offsetMax = new Vector2(0, -h * .35f);
        var bgi = bg.gameObject.AddComponent<Image>(); bgi.color = Hex("#3a2a5a");
        var fillArea = Stretch(root, "Fill Area"); fillArea.offsetMin = new Vector2(0, h * .35f); fillArea.offsetMax = new Vector2(0, -h * .35f);
        var fill = Stretch(fillArea, "Fill"); var fi = fill.gameObject.AddComponent<Image>(); fi.color = GOLD; fi.raycastTarget = false;
        var handleArea = Stretch(root, "Handle Slide Area"); handleArea.offsetMin = new Vector2(h * .3f, 0); handleArea.offsetMax = new Vector2(-h * .3f, 0);
        var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
        handle.transform.SetParent(handleArea, false);
        var hrt = (RectTransform)handle.transform; hrt.sizeDelta = new Vector2(h * .6f, 0);
        var hi = handle.GetComponent<Image>(); hi.color = WHITE;
        var o = handle.AddComponent<Outline>(); o.effectColor = Color.black; o.effectDistance = new Vector2(3, -3);
        var s = root.gameObject.AddComponent<Slider>();
        s.fillRect = fill; s.handleRect = hrt; s.targetGraphic = hi;
        s.direction = Slider.Direction.LeftToRight; s.minValue = 0; s.maxValue = 1; s.value = value;
        s.onValueChanged.AddListener(v => onChange(v));
        return s;
    }
}
