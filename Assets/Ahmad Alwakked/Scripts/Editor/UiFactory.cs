// Maakt uGUI-objecten (vlakken, plaatjes, tekst, knoppen) voor de scene-builders.
// Posities zijn vanaf linksboven in een scherm van 1920x1080, zoals in de web-versie.
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public enum ButtonStyle { Purple, Gold, White }

public class UiFactory
{
    readonly Font font;
    readonly UiSprites sprites;

    // PixelButton.prefab (wordt gezet door PrefabBuilder)
    public GameObject ButtonPrefab { get; set; }

    public UiFactory(Font pixelFont, UiSprites uiSprites)
    {
        font = pixelFont;
        sprites = uiSprites;
    }

    // ---------- lege vlakjes ----------
    public static RectTransform NewRect(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    public static RectTransform Stretch(Transform parent, string name)
    {
        var rt = NewRect(parent, name);
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }

    // vakje met positie vanaf linksboven van de ouder
    public static RectTransform Corner(Transform parent, string name, float x, float y, float w, float h)
    {
        var rt = NewRect(parent, name);
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    // vakje dat midden in de ouder staat
    public static RectTransform Centered(Transform parent, string name, float w, float h, float x = 0, float y = 0)
    {
        var rt = NewRect(parent, name);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x, y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    // Draaipunt in het midden zetten zonder dat het vakje verschuift (voor groeien en draaien).
    public static void CenterPivot(RectTransform rt)
    {
        Vector2 shift = new Vector2((0.5f - rt.pivot.x) * rt.sizeDelta.x, (0.5f - rt.pivot.y) * rt.sizeDelta.y);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition += shift;
    }

    // ---------- plaatjes ----------
    public static Image Fill(Transform parent, string name, float x, float y, float w, float h, Color color, bool clickable = false)
    {
        var img = Corner(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = clickable;
        return img;
    }

    public static Image Picture(Transform parent, string name, float x, float y, float w, float h, Sprite sprite)
    {
        var img = Corner(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        return img;
    }

    // Een rand (9-slice, alleen de rand zelf) over het hele vlak.
    public static Image Border(Transform target, Sprite borderSprite)
    {
        var img = Stretch(target, "Border").gameObject.AddComponent<Image>();
        img.sprite = borderSprite;
        img.type = Image.Type.Sliced;
        img.fillCenter = false;
        img.raycastTarget = false;
        return img;
    }

    // Vlak met rand eromheen.
    public static Image Box(Transform parent, string name, float x, float y, float w, float h, Color color, Sprite borderSprite, bool clickable = false)
    {
        var fill = Fill(parent, name, x, y, w, h, color, clickable);
        Border(fill.transform, borderSprite);
        return fill;
    }

    public static void AddShadow(Graphic g, float distance, Color color)
    {
        var s = g.gameObject.AddComponent<Shadow>();
        s.effectColor = color;
        s.effectDistance = new Vector2(distance, -distance);
    }

    // Schaduw in een eigen richting, bijvoorbeeld recht omlaag (0, -6).
    public static void AddShadow(Graphic g, Vector2 distance, Color color)
    {
        var s = g.gameObject.AddComponent<Shadow>();
        s.effectColor = color;
        s.effectDistance = distance;
    }

    public static Outline AddOutline(Graphic g, float distance, Color color)
    {
        var o = g.gameObject.AddComponent<Outline>();
        o.effectColor = color;
        o.effectDistance = new Vector2(distance, -distance);
        return o;
    }

    public static UiMotion AddMotion(GameObject go, MotionKind kind, float amplitude, float speed, float phase = 0f, bool stepped = false, float rotationRange = 7f)
    {
        var m = go.AddComponent<UiMotion>();
        SceneWiring.Choice(m, "kind", (int)kind);
        SceneWiring.Float(m, "amplitude", amplitude);
        SceneWiring.Float(m, "speed", speed);
        SceneWiring.Float(m, "phase", phase);
        SceneWiring.Bool(m, "stepped", stepped);
        SceneWiring.Float(m, "rotationRange", rotationRange);
        return m;
    }

    // ---------- tekst ----------
    // cells: lettergrootte in pixel-blokjes (de lettergrootte wordt 9 x cells). shadow: -1 = automatisch, 0 = geen.
    public Text Label(Transform parent, string name, string text, int cells, Color color, float x, float y, float w, float h,
        TextAnchor anchor = TextAnchor.UpperLeft, int shadow = -1)
    {
        return StyleText(Corner(parent, name, x, y, w, h), text, cells, color, anchor, shadow);
    }

    // Tekst die het hele vlak van de ouder vult.
    public Text LabelFill(Transform parent, string name, string text, int cells, Color color, TextAnchor anchor = TextAnchor.MiddleCenter, int shadow = -1)
    {
        return StyleText(Stretch(parent, name), text, cells, color, anchor, shadow);
    }

    public Text StyleText(RectTransform rt, string text, int cells, Color color, TextAnchor anchor, int shadow)
    {
        var t = rt.gameObject.AddComponent<Text>();
        t.font = font;
        t.fontSize = PixelFont.Size(cells);
        t.fontStyle = FontStyle.Normal;      // nep-vet maakt pixels wazig
        t.text = text;
        t.color = color;
        t.alignment = anchor;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.supportRichText = false;
        t.raycastTarget = false;
        if (shadow != 0) AddShadow(t, shadow < 0 ? cells : shadow, Color.black);
        return t;
    }

    // ---------- knoppen ----------
    // Zet een knop uit PixelButton.prefab in de scene.
    public Button PixelButton(Transform parent, string name, string text, float x, float y, float w, float h, ButtonStyle style = ButtonStyle.Purple, int cells = 3)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(ButtonPrefab, parent);
        go.name = name;
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);

        var image = go.GetComponent<Image>();
        var label = go.GetComponentInChildren<Text>();
        label.text = text;
        label.fontSize = PixelFont.Size(cells);
        var shadow = label.GetComponent<Shadow>();
        shadow.effectDistance = new Vector2(cells, -cells);
        switch (style)
        {
            case ButtonStyle.Gold:
                image.sprite = sprites.ButtonGold;
                label.color = Palette.Hex("#2a0a00");
                shadow.effectColor = Palette.Hex("#ffe9a0");
                break;
            case ButtonStyle.White:
                image.sprite = sprites.ButtonWhite;
                label.color = Palette.Hex("#1a0a30");
                shadow.effectColor = new Color(1, 1, 1, 0.5f);
                break;
            default:
                image.sprite = sprites.ButtonPurple;
                label.color = Palette.Gold;
                shadow.effectColor = Color.black;
                break;
        }
        return go.GetComponent<Button>();
    }
}
