// Bouwt de panelen die over het spel heen komen: instellingen, trofeeën, win-scherm, verlies-scherm en de badge-melding.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UiFactory;

public class PanelParts
{
    public RectTransform Root;
    public SettingsPanel Settings;
    public TrophyPanel Trophy;
    public WinPanel Win;
    public GameOverPanel GameOver;
    public ToastView Toast;
}

public static class PanelBuilder
{
    public static PanelParts Build(BuildContext c, Transform stage)
    {
        var parts = new PanelParts();
        parts.Root = Stretch(stage, "Panels");
        parts.Settings = BuildSettings(c, parts.Root);
        parts.Trophy = BuildTrophies(c, parts.Root);
        parts.Win = BuildWin(c, parts.Root);
        parts.GameOver = BuildGameOver(c, parts.Root);
        parts.Toast = BuildToast(c, parts.Root);
        return parts;
    }

    // donker vlak over het hele scherm dat klikken opvangt
    static Image Overlay(Transform parent, string name, float alpha)
    {
        var image = Stretch(parent, name).gameObject.AddComponent<Image>();
        image.color = new Color(0, 0, 0, alpha);
        image.raycastTarget = true;
        return image;
    }

    // paneel in het midden met een rode titel-lint erboven
    static RectTransform Panel(BuildContext c, Transform root, string title, float w, float h)
    {
        Overlay(root, "Backdrop", 0.75f);
        var panel = Centered(root, "Panel", w, h);
        var image = panel.gameObject.AddComponent<Image>();
        image.color = Palette.Panel;
        Border(panel, c.Sprites.Panel);

        var ribbon = Corner(panel, "Ribbon", w / 2 - 200, -30, 400, 70);
        var body = ribbon.gameObject.AddComponent<Image>();
        body.sprite = c.Sprites.Ribbon;
        body.type = Image.Type.Sliced;
        body.raycastTarget = false;
        c.Ui.LabelFill(ribbon, "Title", title, 4, Color.white, TextAnchor.MiddleCenter, 4);
        return panel;
    }

    // ================= INSTELLINGEN =================
    static SettingsPanel BuildSettings(BuildContext c, Transform parent)
    {
        var ui = c.Ui; var sp = c.Sprites;
        var root = Stretch(parent, "SettingsPanel");
        var panel = Panel(c, root, "SETTINGS", 760, 820);

        float y = 70;
        SettingRow(c, panel, "Music", y);
        var musicToggle = ui.PixelButton(panel, "MusicToggle", "ON", 520, y + 12, 180, 56, ButtonStyle.White);
        y += 90;
        SettingRow(c, panel, "Music volume", y);
        var musicSlider = MakeSlider(panel, "MusicSlider", 400, y + 14, 300, 52);
        y += 90;
        SettingRow(c, panel, "Sound effects", y);
        var soundToggle = ui.PixelButton(panel, "SoundToggle", "ON", 520, y + 12, 180, 56, ButtonStyle.White);
        y += 90;
        SettingRow(c, panel, "Sound volume", y);
        var soundSlider = MakeSlider(panel, "SoundSlider", 400, y + 14, 300, 52);
        y += 110;
        var restart = ui.PixelButton(panel, "RestartButton", "RESTART LEVEL", 60, y, 640, 64);
        y += 82;
        var mainMenu = ui.PixelButton(panel, "MainMenuButton", "MAIN MENU", 60, y, 640, 64);
        y += 82;
        var reset = ui.PixelButton(panel, "ResetButton", "RESET PROGRESS", 60, y, 640, 64, ButtonStyle.White);
        reset.targetGraphic.color = Palette.Hex("#e24a5a");
        y += 100;
        var close = ui.PixelButton(panel, "CloseButton", "CLOSE", 60, y, 640, 64, ButtonStyle.Gold);

        var settings = root.gameObject.AddComponent<SettingsPanel>();
        SceneWiring.Ref(settings, "audioManager", c.Audio);
        SceneWiring.Ref(settings, "musicToggle", musicToggle);
        SceneWiring.Ref(settings, "musicToggleLabel", musicToggle.GetComponentInChildren<Text>());
        SceneWiring.Ref(settings, "musicSlider", musicSlider);
        SceneWiring.Ref(settings, "soundToggle", soundToggle);
        SceneWiring.Ref(settings, "soundToggleLabel", soundToggle.GetComponentInChildren<Text>());
        SceneWiring.Ref(settings, "soundSlider", soundSlider);
        SceneWiring.Ref(settings, "restartButton", restart);
        SceneWiring.Ref(settings, "mainMenuButton", mainMenu);
        SceneWiring.Ref(settings, "resetButton", reset);
        SceneWiring.Ref(settings, "resetLabel", reset.GetComponentInChildren<Text>());
        SceneWiring.Ref(settings, "closeButton", close);
        root.gameObject.SetActive(false);
        return settings;
    }

    static void SettingRow(BuildContext c, Transform panel, string label, float y)
    {
        var row = Box(panel, "Row " + label, 40, y, 680, 80, Palette.PanelDark, c.Sprites.Slot).transform;
        c.Ui.Label(row, "Label", label, 3, Color.white, 24, 0, 360, 80, TextAnchor.MiddleLeft);
    }

    // schuifje
    static Slider MakeSlider(Transform parent, string name, float x, float y, float w, float h)
    {
        var root = Corner(parent, name, x, y, w, h);
        var background = Stretch(root, "Background");
        background.offsetMin = new Vector2(0, h * .35f);
        background.offsetMax = new Vector2(0, -h * .35f);
        background.gameObject.AddComponent<Image>().color = Palette.Hex("#3a2a5a");   // vangt ook de klik op het balkje

        var fillArea = Stretch(root, "Fill Area");
        fillArea.offsetMin = new Vector2(0, h * .35f);
        fillArea.offsetMax = new Vector2(0, -h * .35f);
        var fill = Stretch(fillArea, "Fill");
        var fillImage = fill.gameObject.AddComponent<Image>();
        fillImage.color = Palette.Gold;
        fillImage.raycastTarget = false;

        var handleArea = Stretch(root, "Handle Slide Area");
        handleArea.offsetMin = new Vector2(h * .3f, 0);
        handleArea.offsetMax = new Vector2(-h * .3f, 0);
        var handle = NewRect(handleArea, "Handle");
        handle.anchorMin = new Vector2(0, 0);
        handle.anchorMax = new Vector2(0, 1);
        handle.sizeDelta = new Vector2(h * .6f, 0);
        var handleImage = handle.gameObject.AddComponent<Image>();
        AddOutline(handleImage, 3, Color.black);

        var slider = root.gameObject.AddComponent<Slider>();
        slider.fillRect = fill;
        slider.handleRect = handle;
        slider.targetGraphic = handleImage;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0; slider.maxValue = 1; slider.value = 1;
        slider.navigation = new Navigation { mode = Navigation.Mode.None };
        return slider;
    }

    // ================= TROFEEËN =================
    static TrophyPanel BuildTrophies(BuildContext c, Transform parent)
    {
        var ui = c.Ui; var sp = c.Sprites;
        var root = Stretch(parent, "TrophyPanel");
        var panel = Panel(c, root, "TROPHIES", 1180, 900);

        var cupImages = new List<Image>(); var cupNames = new List<Text>(); var cupStatus = new List<Text>();
        for (int i = 0; i < 3; i++)
        {
            var cup = Box(panel, "Cup" + (i + 1), 490 + (i - 1) * 230, 60, 200, 210, Palette.PanelDark, sp.Slot).transform;
            cupImages.Add(Picture(cup, "Icon", 52, 14, 96, 96, c.Assets.Cup(i)));
            cupNames.Add(ui.Label(cup, "Name", "", 3, Palette.Lilac, 0, 124, 200, 27, TextAnchor.UpperCenter));
            cupStatus.Add(ui.Label(cup, "Status", "", 2, Palette.Lilac, 0, 164, 200, 18, TextAnchor.UpperCenter));
        }

        var badgeImages = new List<Image>(); var badgeTitles = new List<Text>(); var badgeDescriptions = new List<Text>();
        for (int i = 0; i < BadgeCatalog.All.Length; i++)
        {
            var info = BadgeCatalog.All[i];
            var row = Box(panel, "Badge" + (i + 1), 40 + (i % 3) * 370, 300 + (i / 3) * 92, 360, 84, Palette.PanelDark, sp.Slot).transform;
            badgeImages.Add(Picture(row, "Icon", 10, 10, 64, 64, c.Assets.BadgeSprite(info.Id)));
            badgeTitles.Add(ui.Label(row, "Title", info.Title, 3, Palette.Lilac, 84, 8, 266, 27));
            var description = ui.Label(row, "Description", info.Description, 2, Palette.Lilac, 84, 40, 266, 36);
            description.horizontalOverflow = HorizontalWrapMode.Wrap;
            badgeDescriptions.Add(description);
        }
        var close = ui.PixelButton(panel, "CloseButton", "CLOSE", 390, 800, 400, 70, ButtonStyle.Gold);

        var trophy = root.gameObject.AddComponent<TrophyPanel>();
        SceneWiring.Ref(trophy, "assets", c.Assets);
        SceneWiring.Ref(trophy, "audioManager", c.Audio);
        SceneWiring.Ref(trophy, "closeButton", close);
        SceneWiring.Refs(trophy, "cupImages", cupImages);
        SceneWiring.Refs(trophy, "cupNames", cupNames);
        SceneWiring.Refs(trophy, "cupStatus", cupStatus);
        SceneWiring.Refs(trophy, "badgeImages", badgeImages);
        SceneWiring.Refs(trophy, "badgeTitles", badgeTitles);
        SceneWiring.Refs(trophy, "badgeDescriptions", badgeDescriptions);
        root.gameObject.SetActive(false);
        return trophy;
    }

    // ================= WIN-SCHERM =================
    static WinPanel BuildWin(BuildContext c, Transform parent)
    {
        var ui = c.Ui; var sp = c.Sprites;
        var root = Stretch(parent, "WinPanel");
        Overlay(root, "Backdrop", 0.65f);

        var rays = Centered(root, "Rays", 2400, 2400).gameObject.AddComponent<Image>();
        rays.sprite = sp.Rays;
        rays.raycastTarget = false;
        AddMotion(rays.gameObject, MotionKind.Spin, 0f, 0.05f);

        var confettiRect = Stretch(root, "Confetti");
        var confetti = confettiRect.gameObject.AddComponent<Confetti>();
        SceneWiring.Ref(confetti, "container", confettiRect);
        SceneWiring.Ref(confetti, "piecePrefab", c.Prefabs.ConfettiPiece);

        var panel = Centered(root, "Panel", 820, 691);
        var panelImage = panel.gameObject.AddComponent<Image>();
        panelImage.color = Palette.Hex("#261448");
        Border(panel, sp.Panel);
        var gold = Palette.Hex("#ffc20e");
        Fill(panel, "StudTopLeft", 4, 4, 18, 18, gold);
        Fill(panel, "StudTopRight", 820 - 22, 4, 18, 18, gold);
        Fill(panel, "StudBottomLeft", 4, 691 - 22, 18, 18, gold);
        Fill(panel, "StudBottomRight", 820 - 22, 691 - 22, 18, 18, gold);

        var levelText = ui.Label(panel, "LevelText", "LEVEL 1", 3, Palette.Lilac, 0, 40, 820, 27, TextAnchor.UpperCenter);

        // lint met staarten (de staarten komen achter het lint)
        var ribbon = Corner(panel, "Ribbon", 175, 91, 470, 100);
        var tailColor = Palette.Hex("#8a1426");
        AddOutline(Fill(ribbon, "TailLeft", -30, 18, 40, 100, tailColor), 4, Color.black);
        AddOutline(Fill(ribbon, "TailRight", 460, 18, 40, 100, tailColor), 4, Color.black);
        var body = Stretch(ribbon, "Body").gameObject.AddComponent<Image>();
        body.sprite = sp.Ribbon;
        body.type = Image.Type.Sliced;
        body.raycastTarget = false;
        var ribbonText = ui.LabelFill(body.transform, "Label", "COMPLETE!", 7, Palette.GoldLight, TextAnchor.MiddleCenter, 0);
        AddShadow(ribbonText, new Vector2(0, -8), new Color(0, 0, 0, 0.55f));
        AddOutline(ribbonText, 4, Color.black);
        CenterPivot(ribbon);

        // sterren: de middelste is groter
        var stars = new List<Image>();
        float[] sizes = { 96, 128, 96 };
        float[] xs = { 232, 346, 492 };
        for (int i = 0; i < 3; i++)
        {
            var star = Picture(panel, "Star" + (i + 1), xs[i], 210 + (128 - sizes[i]) / 2, sizes[i], sizes[i], c.Assets.star);
            AddShadow(star, new Vector2(0, -8), Color.black);
            CenterPivot(star.rectTransform);
            stars.Add(star);
        }

        // gevonden figuren (maximaal 8; WinPanel zet ze in het midden)
        var found = new List<Image>();
        for (int i = 0; i < 8; i++)
        {
            var image = Picture(panel, "Found" + (i + 1), 119 + i * 74, 344, 64, 64, null);
            AddShadow(image, new Vector2(0, -4), Color.black);
            CenterPivot(image.rectTransform);
            found.Add(image);
        }

        var timeValue = Slot(c, panel, "Time left", 0, 0, false);
        var mistakesValue = Slot(c, panel, "Mistakes", 1, 0, false);
        var bonusValue = Slot(c, panel, "Time bonus", 0, 1, false);
        var scoreValue = Slot(c, panel, "Score", 1, 1, true);

        var next = ui.PixelButton(panel, "NextButton", "NEXT LEVEL >", 250, 579, 320, 70, ButtonStyle.Gold);
        AddMotion(next.gameObject, MotionKind.Pulse, 0.06f, 0.5f);

        var win = root.gameObject.AddComponent<WinPanel>();
        SceneWiring.Ref(win, "assets", c.Assets);
        SceneWiring.Ref(win, "panel", panel);
        SceneWiring.Ref(win, "ribbon", ribbon);
        SceneWiring.Ref(win, "levelText", levelText);
        SceneWiring.Refs(win, "stars", stars);
        SceneWiring.Refs(win, "foundImages", found);
        SceneWiring.Ref(win, "timeValue", timeValue);
        SceneWiring.Ref(win, "mistakesValue", mistakesValue);
        SceneWiring.Ref(win, "bonusValue", bonusValue);
        SceneWiring.Ref(win, "scoreValue", scoreValue);
        SceneWiring.Ref(win, "nextButton", next);
        SceneWiring.Ref(win, "confetti", confetti);
        root.gameObject.SetActive(false);
        return win;
    }

    // vakje met een opschrift links en een waarde rechts
    static Text Slot(BuildContext c, Transform panel, string label, int column, int row, bool gold)
    {
        var box = Box(panel, "Slot " + label, 50 + column * 366, 428 + row * 70, 354, 58,
            gold ? Palette.Hex("#1c1406") : Palette.PanelDark, gold ? c.Sprites.SlotGold : c.Sprites.Slot).transform;
        c.Ui.Label(box, "Label", label, 3, Palette.Ink, 16, 0, 200, 58, TextAnchor.MiddleLeft);
        return c.Ui.Label(box, "Value", "0", 3, Palette.Gold, 150, 0, 188, 58, TextAnchor.MiddleRight);
    }

    // ================= VERLIES-SCHERM =================
    static GameOverPanel BuildGameOver(BuildContext c, Transform parent)
    {
        var ui = c.Ui;
        var root = Stretch(parent, "GameOverPanel");
        Overlay(root, "Backdrop", 0.7f);
        var content = Centered(root, "Content", 760, 420);

        var title = ui.Label(content, "Title", "GAME\nOVER", 8, Color.white, 0, 28, 760, 166, TextAnchor.MiddleCenter, 0);
        title.lineSpacing = 1.15f;
        var gradient = title.gameObject.AddComponent<TextGradient>();
        gradient.SetColors(Palette.Hex("#ff9aae"), Palette.RedDark);
        var glow = AddOutline(title, 14, new Color(1f, 0.16f, 0.29f, 0f));
        AddShadow(title, new Vector2(0, -10), new Color(0, 0, 0, 0.55f));
        AddOutline(title, 5, Color.black);

        var levelLine = ui.Label(content, "LevelLine", "You reached level 1.", 3, Palette.Ink, 0, 211, 760, 27, TextAnchor.UpperCenter);
        var scoreLine = ui.Label(content, "ScoreLine", "Score: 0", 3, Palette.Ink, 0, 255, 760, 27, TextAnchor.UpperCenter);
        var again = ui.PixelButton(content, "PlayAgainButton", "Play again", 270, 320, 220, 64, ButtonStyle.Gold);
        AddMotion(again.gameObject, MotionKind.Pulse, 0.06f, 0.5f);

        var panel = root.gameObject.AddComponent<GameOverPanel>();
        SceneWiring.Ref(panel, "content", content);
        SceneWiring.Ref(panel, "titleText", title);
        SceneWiring.Ref(panel, "titleGlow", glow);
        SceneWiring.Ref(panel, "levelLine", levelLine);
        SceneWiring.Ref(panel, "scoreLine", scoreLine);
        SceneWiring.Ref(panel, "playAgainButton", again);
        root.gameObject.SetActive(false);
        return panel;
    }

    // ================= BADGE-MELDING =================
    static ToastView BuildToast(BuildContext c, Transform parent)
    {
        var ui = c.Ui;
        var root = Stretch(parent, "Toast");
        var box = NewRect(root, "Box");
        box.anchorMin = box.anchorMax = box.pivot = new Vector2(0.5f, 1f);
        box.sizeDelta = new Vector2(700, 110);
        box.anchoredPosition = new Vector2(0, 220);   // boven het scherm; de melding schuift naar beneden
        var image = box.gameObject.AddComponent<Image>();
        image.color = Palette.Panel;
        image.raycastTarget = false;
        Border(box, c.Sprites.Box);

        var icon = Picture(box, "Icon", 12, 7, 96, 96, null);
        var headline = ui.Label(box, "Headline", "BADGE UNLOCKED!", 2, Palette.Green, 120, 12, 560, 18);
        var title = ui.Label(box, "Title", "Badge", 3, Palette.Gold, 120, 36, 560, 27);
        var description = ui.Label(box, "Description", "Description", 2, Color.white, 120, 72, 560, 18);

        var toast = root.gameObject.AddComponent<ToastView>();
        SceneWiring.Ref(toast, "audioManager", c.Audio);
        SceneWiring.Ref(toast, "box", box);
        SceneWiring.Ref(toast, "icon", icon);
        SceneWiring.Ref(toast, "headline", headline);
        SceneWiring.Ref(toast, "title", title);
        SceneWiring.Ref(toast, "description", description);
        box.gameObject.SetActive(false);
        return toast;
    }
}
