// Bouwt het hoofdmenu (CARD TV), het startscherm en het TV-uit scherm, zoals in de web-versie.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UiFactory;

public static class MenuBuilder
{
    static readonly Color MenuText = Palette.Hex("#d8ccf4");

    // ---------- hoofdmenu ----------
    public static MainMenuController BuildMainMenu(BuildContext c, Transform stage, ExitScreen exit)
    {
        var ui = c.Ui; var a = c.Assets;
        var root = Stretch(stage, "MainMenu");
        var black = root.gameObject.AddComponent<Image>();
        black.color = Color.black;
        var screen = Stretch(root, "Screen");   // alles wat meekrimpt als de TV uitgaat

        var background = Stretch(screen, "Background").gameObject.AddComponent<Image>();
        background.sprite = a.menuFrames.Length > 0 ? a.menuFrames[0] : null;
        background.raycastTarget = false;
        var animator = background.gameObject.AddComponent<SpriteFrameAnimator>();
        SceneWiring.Ref(animator, "target", background);

        var dust = Stretch(screen, "Particles").gameObject.AddComponent<RawImage>();
        dust.color = Color.clear;   // wordt zichtbaar zodra de deeltjes getekend worden
        dust.raycastTarget = false;
        var particles = dust.gameObject.AddComponent<MenuParticles>();
        SceneWiring.Ref(particles, "output", dust);

        BuildTitle(c, screen);
        BuildSparkles(c, screen);
        var buttons = BuildButtons(c, screen);
        var selector = BuildSelector(screen);

        var footer = ui.Label(screen, "Footer", "MADE BY <color=#ffcf4a>AHMAD ALWAKKED</color>", 3, MenuText, 0, 0, 1920, 27, TextAnchor.UpperCenter, 3);
        footer.supportRichText = true;
        var frt = footer.rectTransform;
        frt.anchorMin = new Vector2(0, 0); frt.anchorMax = new Vector2(1, 0); frt.pivot = new Vector2(0.5f, 0);
        frt.anchoredPosition = new Vector2(0, 22); frt.sizeDelta = new Vector2(0, 27);

        var scan = Stretch(screen, "Scanlines").gameObject.AddComponent<RawImage>();
        scan.texture = c.Sprites.Scanlines;
        scan.uvRect = new Rect(0, 0, 1, 270);   // 1080 / 4 = 270 herhalingen
        scan.raycastTarget = false;
        var noise = Stretch(screen, "Noise").gameObject.AddComponent<RawImage>();
        noise.raycastTarget = false;
        noise.gameObject.SetActive(false);   // alleen zichtbaar tijdens het aanzetten van de TV
        var flash = Stretch(screen, "Flash").gameObject.AddComponent<Image>();
        flash.color = new Color(1, 1, 1, 0);
        flash.raycastTarget = false;

        var crt = root.gameObject.AddComponent<CrtEffect>();
        SceneWiring.Ref(crt, "audioManager", c.Audio);
        SceneWiring.Ref(crt, "screen", screen);
        SceneWiring.Ref(crt, "flash", flash);
        SceneWiring.Ref(crt, "noise", noise);

        var menu = root.gameObject.AddComponent<MainMenuController>();
        SceneWiring.Ref(menu, "assets", a);
        SceneWiring.Ref(menu, "audioManager", c.Audio);
        SceneWiring.Ref(menu, "background", animator);
        SceneWiring.Ref(menu, "crt", crt);
        SceneWiring.Refs(menu, "buttons", buttons);
        SceneWiring.Ref(menu, "selector", selector);
        SceneWiring.Ref(menu, "footer", footer);
        SceneWiring.Ref(menu, "exitScreen", exit);
        return menu;
    }

    // "CARD TV": elke letter golft op zijn eigen moment
    static void BuildTitle(BuildContext c, RectTransform screen)
    {
        var logo = Corner(screen, "Title", 866, 150, 290, 132);
        const string word = "CARD TV";
        float x = 12;
        for (int i = 0; i < word.Length; i++)
        {
            if (word[i] == ' ') { x += 15; continue; }
            var letter = c.Ui.Label(logo, "Letter " + word[i], word[i].ToString(), 7, Color.white, x, 34, 42, 63, TextAnchor.MiddleCenter, 0);
            var gradient = letter.gameObject.AddComponent<TextGradient>();   // eerst het verloop, dan pas de randen
            gradient.SetColors(Palette.GoldLight, Palette.GoldDeep);
            AddShadow(letter, new Vector2(0, -6), Palette.Hex("#2a0010"));
            AddOutline(letter, 3, Color.black);
            AddMotion(letter.gameObject, MotionKind.Wave, 8f, 0.5556f, -i * 0.0667f);
            x += 42;
        }

        var card = Picture(screen, "CardIcon", 1170, 176, 64, 76, c.Assets.menuCard);
        CenterPivot(card.rectTransform);
        card.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
        AddShadow(card, 4, Color.black);
        AddMotion(card.gameObject, MotionKind.Float, 8f, 0.2083f, 0f, false, -7f);
    }

    static void BuildSparkles(BuildContext c, RectTransform screen)
    {
        float[][] stars = { new[] { 884f, 172f, .2f }, new[] { 1118f, 252f, 1.1f }, new[] { 1012f, 166f, 1.9f }, new[] { 1262f, 292f, .7f } };
        const float speed = 1f / 2.6f;
        for (int i = 0; i < stars.Length; i++)
        {
            var star = Picture(screen, "Sparkle" + (i + 1), stars[i][0] - 8, stars[i][1] - 8, 20, 20, c.Sprites.Sparkle);
            CenterPivot(star.rectTransform);
            AddMotion(star.gameObject, MotionKind.Twinkle, 0f, speed, -stars[i][2] * speed);
        }
    }

    static List<MenuButton> BuildButtons(BuildContext c, RectTransform screen)
    {
        string[] names = { "PLAY", "SETTINGS", "EXIT" };
        float[] ys = { 437, 543, 649 };
        var list = new List<MenuButton>();
        for (int i = 0; i < names.Length; i++)
        {
            bool gold = i == 0;
            var rt = Corner(screen, "Button " + names[i], 808, ys[i], 304, 84);
            var image = rt.gameObject.AddComponent<Image>();
            image.sprite = gold ? c.Sprites.ButtonGold : c.Sprites.ButtonPurple;
            image.type = Image.Type.Sliced;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;   // MenuButton doet zelf de kleur
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var group = rt.gameObject.AddComponent<CanvasGroup>();

            var label = c.Ui.LabelFill(rt, "Label", names[i], 3, gold ? Palette.Hex("#2a0a00") : Palette.Gold, TextAnchor.MiddleCenter, gold ? 2 : 3);
            if (gold) label.GetComponent<Shadow>().effectColor = Palette.Hex("#ffe9a0");
            var pulse = AddMotion(label.gameObject, MotionKind.Pulse, 0.08f, 1.667f, 0f, true);
            pulse.enabled = false;

            var menuButton = rt.gameObject.AddComponent<MenuButton>();
            SceneWiring.Ref(menuButton, "button", button);
            SceneWiring.Ref(menuButton, "frame", image);
            SceneWiring.Ref(menuButton, "labelPulse", pulse);
            SceneWiring.Ref(menuButton, "group", group);
            list.Add(menuButton);
        }
        return list;
    }

    // vier witte hoek-haken om de gekozen knop
    static RectTransform BuildSelector(RectTransform screen)
    {
        var selector = Corner(screen, "Selector", 796, 425, 328, 108);
        var brackets = Stretch(selector, "Brackets");
        AddMotion(brackets.gameObject, MotionKind.Pulse, 0.04f, 1.25f, 0f, true);
        for (int cornerX = 0; cornerX < 2; cornerX++)
            for (int cornerY = 0; cornerY < 2; cornerY++)
            {
                Arm(brackets, cornerX, cornerY, 26, 6);
                Arm(brackets, cornerX, cornerY, 6, 26);
            }
        return selector;
    }

    static void Arm(Transform parent, int cornerX, int cornerY, float w, float h)
    {
        var rt = NewRect(parent, "Arm");
        var anchor = new Vector2(cornerX, cornerY);
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = Vector2.zero;
        var image = rt.gameObject.AddComponent<Image>();
        image.raycastTarget = false;
        AddShadow(image, 3, Color.black);
    }

    // ---------- startscherm ----------
    public static StartScreen BuildStartScreen(BuildContext c, Transform stage)
    {
        var ui = c.Ui;
        var root = Stretch(stage, "StartScreen");
        var backdrop = root.gameObject.AddComponent<Image>();
        backdrop.color = new Color(0.04f, 0.015f, 0.1f, 0.95f);

        var title = ui.Label(root, "Title", "CARD\nMEMORY", 13, Color.white, 0, 215, 1920, 270, TextAnchor.MiddleCenter, 0);
        var gradient = title.gameObject.AddComponent<TextGradient>();
        gradient.SetColors(Palette.GoldLight, Palette.GoldDeep);
        AddShadow(title, new Vector2(0, -14), new Color(0, 0, 0, 0.6f));
        AddOutline(title, 6, Color.black);
        AddMotion(title.gameObject, MotionKind.Pulse, 0.04f, 0.3125f);

        var showcase = new List<Image>();
        for (int i = 0; i < 5; i++)
        {
            var image = Picture(root, "Character" + (i + 1), 657 + i * 124, 493, 110, 110, null);
            AddShadow(image, new Vector2(0, -8), Color.black);
            AddMotion(image.gameObject, MotionKind.Bob, 10f, 0.4167f, i * 0.1f);
            showcase.Add(image);
        }

        ui.Label(root, "Hint", "Find all the pairs. Watch out for the mouse!", 3, Palette.Ink, 0, 636, 1920, 27, TextAnchor.UpperCenter, 3);
        var play = ui.PixelButton(root, "PlayButton", "PLAY", 850, 703, 220, 88, ButtonStyle.Gold, 4);
        AddMotion(play.gameObject, MotionKind.Pulse, 0.06f, 0.5f);
        var by = ui.Label(root, "MadeBy", "Made by <color=#ffcf4a>Ahmad Alwakked</color>", 3, Palette.Lilac, 0, 823, 1920, 27, TextAnchor.UpperCenter, 3);
        by.supportRichText = true;

        var screen = root.gameObject.AddComponent<StartScreen>();
        SceneWiring.Refs(screen, "showcase", showcase);
        SceneWiring.Ref(screen, "playButton", play);
        return screen;
    }

    // ---------- TV-uit scherm ----------
    public static ExitScreen BuildExitScreen(BuildContext c, Transform stage)
    {
        var ui = c.Ui;
        var root = Stretch(stage, "ExitScreen");
        var black = root.gameObject.AddComponent<Image>();
        black.color = Color.black;
        var button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = black;
        button.transition = Selectable.Transition.None;
        button.navigation = new Navigation { mode = Navigation.Mode.None };

        var thanks = ui.Label(root, "Thanks", "THANKS FOR PLAYING!", 4, Palette.Gold, 0, 470, 1920, 36, TextAnchor.UpperCenter, 4);
        thanks.GetComponent<Shadow>().effectColor = Palette.Hex("#5a0018");
        var turnOn = ui.Label(root, "TurnOn", "CLICK TO TURN ON", 2, MenuText, 0, 550, 1920, 18, TextAnchor.UpperCenter, 3);
        AddMotion(turnOn.gameObject, MotionKind.Blink, 0f, 0.8333f);
        var led = Fill(root, "Led", 1920 - 90 - 12, 1080 - 70 - 12, 12, 12, Palette.Hex("#ff2a3a"));
        AddOutline(led, 4, Palette.Hex("#3a000a"));
        AddMotion(led.gameObject, MotionKind.Blink, 0.35f, 0.5f);

        var exit = root.gameObject.AddComponent<ExitScreen>();
        SceneWiring.Ref(exit, "turnOnButton", button);
        root.gameObject.SetActive(false);
        return exit;
    }
}
