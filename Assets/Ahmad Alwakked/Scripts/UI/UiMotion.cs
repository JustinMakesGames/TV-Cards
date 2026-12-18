// Kleine eindeloze bewegingen voor UI-onderdelen: zweven, knipperen, pulseren, golven, draaien.
// Je stelt de soort en de snelheid in in de Inspector. Eén periode duurt 1 / speed seconden.
using UnityEngine;
using UnityEngine.UI;

public enum MotionKind { Bob, Float, Twinkle, Pulse, Wave, Spin, Blink }

public class UiMotion : MonoBehaviour
{
    [SerializeField] MotionKind kind = MotionKind.Bob;
    [SerializeField] float amplitude = 10f;      // pixels (Bob, Float, Wave), schaalfactor (Pulse) of zichtbaarheid in de 'uit'-stand (Blink)
    [SerializeField] float speed = 1f;           // perioden per seconde
    [SerializeField] float phase;                // verschuiving in perioden
    [SerializeField] bool stepped;               // Pulse: blokkerig wisselen in plaats van zacht
    [SerializeField] float rotationRange = 7f;   // Float: extra draaiing in graden

    RectTransform rt;
    Graphic graphic;
    Vector2 homePosition;
    Vector3 homeScale;
    float homeRotation;
    Color homeColor;

    void Awake()
    {
        rt = (RectTransform)transform;
        graphic = GetComponent<Graphic>();
    }

    void OnEnable()
    {
        homePosition = rt.anchoredPosition;
        homeScale = rt.localScale;
        homeRotation = rt.localEulerAngles.z;
        if (graphic != null) homeColor = graphic.color;
    }

    void OnDisable()
    {
        rt.anchoredPosition = homePosition;
        rt.localScale = homeScale;
        rt.localRotation = Quaternion.Euler(0, 0, homeRotation);
        if (graphic != null) graphic.color = homeColor;
    }

    void Update()
    {
        float t = Time.unscaledTime * speed + phase;
        switch (kind)
        {
            case MotionKind.Bob:
                rt.anchoredPosition = homePosition + new Vector2(0, Mathf.Sin(t * Mathf.PI * 2f) * amplitude);
                break;
            case MotionKind.Float:
                float k = Mathf.Floor(Mathf.PingPong(t * 2f, 1f) * 6f) / 6f;   // 6 blokkerige stapjes
                rt.anchoredPosition = homePosition + new Vector2(0, k * amplitude);
                rt.localRotation = Quaternion.Euler(0, 0, homeRotation + k * rotationRange);
                break;
            case MotionKind.Twinkle:
                UpdateTwinkle(Mathf.Repeat(t, 1f));
                break;
            case MotionKind.Pulse:
                float p = stepped ? (Mathf.Repeat(t, 1f) < 0.5f ? 0f : 1f) : Mathf.SmoothStep(0f, 1f, Mathf.PingPong(t * 2f, 1f));
                rt.localScale = homeScale * (1f + amplitude * p);
                break;
            case MotionKind.Wave:
                rt.anchoredPosition = homePosition + new Vector2(0, WaveOffset(Mathf.Repeat(t, 1f)));
                break;
            case MotionKind.Spin:
                rt.localRotation = Quaternion.Euler(0, 0, homeRotation - t * 360f);
                break;
            case MotionKind.Blink:
                float on = Mathf.Repeat(t, 1f) < 0.5f ? 1f : amplitude;
                if (graphic != null) graphic.color = new Color(homeColor.r, homeColor.g, homeColor.b, homeColor.a * on);
                break;
        }
    }

    // sterretje: even uit, dan zichtbaar, groter, en daarna half zichtbaar (zoals in de web-versie)
    void UpdateTwinkle(float p)
    {
        float alpha = 0.5f, scale = 0.7f;
        if (p < 0.08f) { alpha = 0f; scale = 1f; }
        else if (p < 0.18f) { alpha = 1f; scale = 1f; }
        else if (p < 0.28f) { alpha = 1f; scale = 1.5f; }
        else if (p < 0.36f) { alpha = 1f; scale = 1f; }
        if (graphic != null) graphic.color = new Color(homeColor.r, homeColor.g, homeColor.b, homeColor.a * alpha);
        rt.localScale = homeScale * scale;
    }

    // letter die even omhoog springt, iets zakt en terugkomt (in stapjes van 2 pixels)
    float WaveOffset(float p)
    {
        float y;
        if (p < 0.2f) y = Mathf.Lerp(0f, amplitude, p / 0.2f);
        else if (p < 0.4f) y = Mathf.Lerp(amplitude, -amplitude * 0.25f, (p - 0.2f) / 0.2f);
        else if (p < 0.6f) y = Mathf.Lerp(-amplitude * 0.25f, 0f, (p - 0.4f) / 0.2f);
        else y = 0f;
        return Mathf.Round(y / 2f) * 2f;
    }
}
