// Bouwt het spelscherm: bovenbalk, linkerkolom, speelveld met kaartenbord en de crypte.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UiFactory;

public class GameScreenParts
{
    public GameObject Root;
    public HudView Hud;
    public BoardController Board;
    public WorldController World;
    public BannerView Banner;
    public RectTransform Playfield;
}

public static class GameScreenBuilder
{
    static readonly string[] HowToPlay =
    {
        "Click a card to flip it.", "Find 2 cards that match.", "Wrong? You lose 1 heart.", "Catch a heart: +1 life.", "Beat the clock!",
    };

    public static GameScreenParts Build(BuildContext c, Transform stage)
    {
        var parts = new GameScreenParts();
        var root = Stretch(stage, "GameScreen");
        parts.Root = root.gameObject;

        var hudRoot = Stretch(root, "HUD");
        parts.Hud = hudRoot.gameObject.AddComponent<HudView>();
        BuildTopBar(c, hudRoot, parts.Hud);
        BuildSidePanel(c, hudRoot, parts.Hud);
        SceneWiring.Ref(parts.Hud, "assets", c.Assets);

        BuildPlayfield(c, root, parts);
        var crypt = BuildCrypt(c, root);

        var worldRoot = NewRect(root, "World");
        parts.World = worldRoot.gameObject.AddComponent<WorldController>();
        SceneWiring.Ref(parts.World, "assets", c.Assets);
        SceneWiring.Ref(parts.World, "audioManager", c.Audio);
        SceneWiring.Ref(parts.World, "hud", parts.Hud);
        SceneWiring.Ref(parts.World, "skyLayerImage", root.Find("Playfield/Wind").GetComponent<RawImage>());
        SceneWiring.Ref(parts.World, "floorImage", crypt.Find("Floor").GetComponent<RawImage>());
        SceneWiring.Ref(parts.World, "floorRect", crypt);
        SceneWiring.Ref(parts.World, "flyLayer", stage);
        SceneWiring.Ref(parts.World, "runnerPrefab", c.Prefabs.RunningHeart);
        SceneWiring.Ref(parts.World, "floatingTextPrefab", c.Prefabs.FloatingText);
        return parts;
    }

    // ---------- bovenbalk ----------
    static void BuildTopBar(BuildContext c, RectTransform hudRoot, HudView hud)
    {
        var ui = c.Ui; var sp = c.Sprites;
        var bar = Box(hudRoot, "TopBar", 12, 12, 1896, 120, Palette.Panel, sp.Box).transform;
        ui.Label(bar, "Title", "CARD\nMEMORY", 4, Palette.Gold, 26, 8, 300, 72, TextAnchor.UpperLeft, 4);
        ui.Label(bar, "Subtitle", "made by Ahmad Alwakked", 2, Palette.Lilac, 26, 92, 330, 18);

        var level = Stat(c, bar, "Level", 360, 130);
        var time = Stat(c, bar, "Time left", 504, 160);
        var pairs = Stat(c, bar, "Pairs", 678, 130);

        var lives = Box(bar, "Lives", 822, 14, 320, 92, Palette.PanelDark, sp.Slot).transform;
        ui.Label(lives, "Caption", "Lives", 2, Palette.Lilac, 0, 10, 320, 18, TextAnchor.UpperCenter);
        var hearts = new List<Image>();
        for (int i = 0; i < LevelRules.MaxLives; i++) hearts.Add(Picture(lives, "Heart" + i, 28 + i * 54, 34, 48, 48, c.Assets.heart));

        var combo = Stat(c, bar, "Combo", 1156, 130);
        var score = Stat(c, bar, "Score", 1300, 190);

        var music = IconButton(c, bar, "Music Button", c.Assets.musicOn, 1520, out Image musicIcon);
        var sound = IconButton(c, bar, "Sound Button", c.Assets.soundOn, 1614, out Image soundIcon);
        var trophy = IconButton(c, bar, "Trophy Button", c.Assets.trophy, 1708, out Image _);
        var settings = IconButton(c, bar, "Settings Button", c.Assets.settings, 1802, out Image _);

        SceneWiring.Ref(hud, "levelText", level);
        SceneWiring.Ref(hud, "timeText", time);
        SceneWiring.Ref(hud, "pairsText", pairs);
        SceneWiring.Ref(hud, "comboText", combo);
        SceneWiring.Ref(hud, "scoreText", score);
        SceneWiring.Refs(hud, "hearts", hearts);
        SceneWiring.Ref(hud, "musicButton", music);
        SceneWiring.Ref(hud, "soundButton", sound);
        SceneWiring.Ref(hud, "trophyButton", trophy);
        SceneWiring.Ref(hud, "settingsButton", settings);
        SceneWiring.Ref(hud, "musicIcon", musicIcon);
        SceneWiring.Ref(hud, "soundIcon", soundIcon);
    }

    // vakje met een klein opschrift en een grote waarde
    static Text Stat(BuildContext c, Transform bar, string caption, float x, float w)
    {
        var box = Box(bar, caption, x, 14, w, 92, Palette.PanelDark, c.Sprites.Slot).transform;
        c.Ui.Label(box, "Caption", caption, 2, Palette.Lilac, 12, 10, w - 24, 18);
        return c.Ui.Label(box, "Value", "0", 4, Color.white, 12, 44, w - 24, 36);
    }

    static Button IconButton(BuildContext c, Transform bar, string name, Sprite icon, float x, out Image iconImage)
    {
        var background = Box(bar, name, x, 18, 84, 84, Palette.IconButton, c.Sprites.SlotGold, true);
        var button = background.gameObject.AddComponent<Button>();
        button.targetGraphic = background;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        iconImage = Picture(background.transform, "Icon", 10, 10, 64, 64, icon);
        AddShadow(iconImage, 3, Color.black);
        return button;
    }

    // ---------- linkerkolom ----------
    static void BuildSidePanel(BuildContext c, RectTransform hudRoot, HudView hud)
    {
        var ui = c.Ui; var sp = c.Sprites;
        var side = Box(hudRoot, "SidePanel", 12, 146, 607, 922, Palette.Panel, sp.Box).transform;
        ui.Label(side, "HowToPlayTitle", "How to play", 3, Palette.Gold, 30, 26, 540, 27);
        for (int i = 0; i < HowToPlay.Length; i++)
        {
            float y = 72 + i * 48;
            var number = Fill(side, "Nr" + (i + 1), 30, y, 40, 40, Palette.Gold);
            AddOutline(number, 3, Color.black);
            ui.LabelFill(number.transform, "Text", (i + 1).ToString(), 3, Color.black, TextAnchor.MiddleCenter, 0);
            ui.Label(side, "Step" + (i + 1), HowToPlay[i], 3, Color.white, 86, y, 500, 40, TextAnchor.MiddleLeft);
        }

        ui.Label(side, "CollectionTitle", "Collection", 3, Palette.Gold, 30, 326, 300, 27);
        var collectionText = ui.Label(side, "CollectionCount", "0/0", 3, Palette.Lilac, 400, 326, 170, 27, TextAnchor.UpperRight);
        var grid = Fill(side, "CollectionGrid", 30, 368, 540, 300, Palette.PanelDark).transform;
        var collection = new List<Image>();
        int characters = Mathf.Max(c.Assets.characters.Count, 1);
        for (int i = 0; i < characters; i++)
        {
            var sprite = c.Assets.characters.Count > i ? c.Assets.characters[i].idle[0] : null;
            collection.Add(Picture(grid, "Character" + (i + 1), 6 + (i % 6) * 89, 6 + (i / 6) * 96, 84, 90, sprite));
        }

        ui.Label(side, "BadgesTitle", "Badges", 3, Palette.Gold, 30, 700, 300, 27);
        var badgeText = ui.Label(side, "BadgeCount", "0/14", 3, Palette.Lilac, 400, 700, 170, 27, TextAnchor.UpperRight);
        var strip = Fill(side, "BadgeStrip", 30, 740, 540, 64, Palette.PanelDark, true);
        var stripButton = strip.gameObject.AddComponent<Button>();
        stripButton.targetGraphic = strip;
        stripButton.navigation = new Navigation { mode = Navigation.Mode.None };
        var badgeImages = new List<Image>();
        for (int i = 0; i < BadgeCatalog.All.Length; i++)
            badgeImages.Add(Picture(strip.transform, "Badge" + (i + 1), 4 + i * 38, 16, 32, 32, c.Assets.BadgeSprite(BadgeCatalog.All[i].Id)));

        ui.Label(side, "Credits", "Made by Ahmad Alwakked", 2, Palette.Lilac, 0, 870, 607, 18, TextAnchor.UpperCenter);

        SceneWiring.Ref(hud, "collectionText", collectionText);
        SceneWiring.Refs(hud, "collectionImages", collection);
        SceneWiring.Ref(hud, "badgeText", badgeText);
        SceneWiring.Refs(hud, "badgeImages", badgeImages);
        SceneWiring.Ref(hud, "badgeStripButton", stripButton);
    }

    // ---------- speelveld met kaartenbord ----------
    static void BuildPlayfield(BuildContext c, RectTransform root, GameScreenParts parts)
    {
        var sp = c.Sprites;
        var playfield = Fill(root, "Playfield", 633, 146, 1275, 678, Palette.PlayfieldSky);
        parts.Playfield = playfield.rectTransform;

        var sky = Stretch(playfield.transform, "Sky").gameObject.AddComponent<Image>();
        sky.sprite = c.Assets.sky;
        sky.raycastTarget = false;
        var wind = Stretch(playfield.transform, "Wind").gameObject.AddComponent<RawImage>();
        wind.color = Color.clear;   // de game zet dit aan zodra de wind-laag getekend wordt
        wind.raycastTarget = false;

        var tray = Centered(playfield.transform, "Board", 100, 100);
        var trayImage = tray.gameObject.AddComponent<Image>();
        trayImage.color = Palette.Tray;
        trayImage.raycastTarget = false;
        Border(tray, sp.Tray);
        var cards = Stretch(tray, "Cards");
        cards.offsetMin = new Vector2(20, 20);
        cards.offsetMax = new Vector2(-20, -20);
        var grid = cards.gameObject.AddComponent<GridLayoutGroup>();
        grid.childAlignment = TextAnchor.MiddleCenter;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 2;
        grid.spacing = new Vector2(14, 14);
        grid.cellSize = new Vector2(100, 100);

        Border(playfield.transform, sp.Box);

        var banner = c.Ui.Label(playfield.transform, "Banner", "", 13, Color.clear, 0, 260, 1275, 160, TextAnchor.MiddleCenter, 8);
        parts.Banner = banner.gameObject.AddComponent<BannerView>();
        SceneWiring.Ref(parts.Banner, "label", banner);

        parts.Board = tray.gameObject.AddComponent<BoardController>();
        SceneWiring.Ref(parts.Board, "assets", c.Assets);
        SceneWiring.Ref(parts.Board, "cardPrefab", c.Prefabs.Card);
        SceneWiring.Ref(parts.Board, "playfield", playfield.rectTransform);
        SceneWiring.Ref(parts.Board, "tray", tray);
        SceneWiring.Ref(parts.Board, "gridArea", cards);
        SceneWiring.Ref(parts.Board, "grid", grid);
    }

    // ---------- de crypte onderin ----------
    static RectTransform BuildCrypt(BuildContext c, RectTransform root)
    {
        var crypt = Fill(root, "Crypt", 633, 838, 1275, 230, Palette.PlayfieldFloor);
        var floor = Stretch(crypt.transform, "Floor").gameObject.AddComponent<RawImage>();
        floor.texture = c.Assets.floorTexture;
        floor.raycastTarget = false;
        Border(crypt.transform, c.Sprites.Box);
        return crypt.rectTransform;
    }
}
