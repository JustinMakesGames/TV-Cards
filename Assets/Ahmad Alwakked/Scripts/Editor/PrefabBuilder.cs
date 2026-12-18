// Maakt de Prefabs in Assets/Ahmad Alwakked/Prefabs: Card, PixelButton, ConfettiPiece, FloatingText en RunningHeart.
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class PrefabSet
{
    public GameObject Button;
    public CardView Card;
    public Image ConfettiPiece;
    public FloatingText FloatingText;
    public HeartRunnerView RunningHeart;
}

public static class PrefabBuilder
{
    public static PrefabSet BuildAll(CardMemoryAssets assets, UiSprites sprites, UiFactory ui)
    {
        SetupFolders.Ensure(CardMemoryPaths.Prefabs);
        var set = new PrefabSet();
        set.Button = BuildButton(sprites, ui);
        ui.ButtonPrefab = set.Button;
        set.Card = BuildCard();
        set.ConfettiPiece = BuildConfettiPiece();
        set.FloatingText = BuildFloatingText(ui);
        set.RunningHeart = BuildRunningHeart(assets);
        return set;
    }

    static GameObject Save(GameObject go, string name)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, CardMemoryPaths.Prefabs + "/" + name + ".prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    static RectTransform TopLeftRoot(string name, float w, float h)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    // Knop met 9-slice plaatje en tekst in het midden.
    static GameObject BuildButton(UiSprites sprites, UiFactory ui)
    {
        var rt = TopLeftRoot("PixelButton", 340, 84);
        var image = rt.gameObject.AddComponent<Image>();
        image.sprite = sprites.ButtonPurple;
        image.type = Image.Type.Sliced;
        var button = rt.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        var colors = button.colors;
        colors.normalColor = new Color(0.92f, 0.92f, 0.92f, 1f);
        colors.highlightedColor = Color.white;
        colors.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        colors.selectedColor = colors.normalColor;
        colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.7f);
        colors.fadeDuration = 0.05f;
        button.colors = colors;
        ui.LabelFill(rt, "Label", "BUTTON", 3, Palette.Gold);
        return Save(rt.gameObject, "PixelButton");
    }

    // Kaart: doorzichtig klikvlak met daarin de achterkant en de voorkant.
    static CardView BuildCard()
    {
        var root = new GameObject("Card", typeof(RectTransform), typeof(Image));
        var hit = root.GetComponent<Image>();
        hit.color = Color.clear;                    // onzichtbaar, maar vangt wel de klik
        var holder = UiFactory.Stretch(root.transform, "Holder");
        var back = UiFactory.Stretch(holder, "Back").gameObject.AddComponent<Image>();
        var front = UiFactory.Stretch(holder, "Front").gameObject.AddComponent<Image>();
        back.preserveAspect = front.preserveAspect = true;
        back.raycastTarget = front.raycastTarget = false;
        var view = root.AddComponent<CardView>();
        SceneWiring.Ref(view, "holder", holder);
        SceneWiring.Ref(view, "back", back);
        SceneWiring.Ref(view, "front", front);
        return Save(root, "Card").GetComponent<CardView>();
    }

    static Image BuildConfettiPiece()
    {
        var rt = TopLeftRoot("ConfettiPiece", 12, 12);
        var image = rt.gameObject.AddComponent<Image>();
        image.raycastTarget = false;
        return Save(rt.gameObject, "ConfettiPiece").GetComponent<Image>();
    }

    static FloatingText BuildFloatingText(UiFactory ui)
    {
        var rt = TopLeftRoot("FloatingText", 400, 27);
        ui.StyleText(rt, "", 3, Palette.Gold, TextAnchor.UpperLeft, 3);
        rt.gameObject.AddComponent<FloatingText>();
        return Save(rt.gameObject, "FloatingText").GetComponent<FloatingText>();
    }

    static HeartRunnerView BuildRunningHeart(CardMemoryAssets assets)
    {
        var rt = TopLeftRoot("RunningHeart", 50, 50);
        var image = rt.gameObject.AddComponent<Image>();
        image.sprite = assets.runHeart;
        image.preserveAspect = true;
        var view = rt.gameObject.AddComponent<HeartRunnerView>();
        SceneWiring.Ref(view, "image", image);
        return Save(rt.gameObject, "RunningHeart").GetComponent<HeartRunnerView>();
    }
}
