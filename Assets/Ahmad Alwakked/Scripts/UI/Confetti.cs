// Vallende confetti-vierkantjes voor het win-scherm.
using UnityEngine;
using UnityEngine.UI;

public class Confetti : MonoBehaviour
{
    [SerializeField] RectTransform container;   // vult het hele scherm
    [SerializeField] Image piecePrefab;
    [SerializeField] int count = 110;

    static readonly Color[] Colors =
    {
        Palette.Gold, Palette.Hex("#e23b4e"), Palette.Cyan, Palette.Hex("#7fbf4a"), Color.white, Palette.Violet
    };

    RectTransform[] pieces;
    float[] delay, duration, startX, drift;
    float elapsed;

    // Gooit de confetti opnieuw naar beneden.
    public void Burst()
    {
        Clear();
        pieces = new RectTransform[count];
        delay = new float[count]; duration = new float[count]; startX = new float[count]; drift = new float[count];
        float width = container.rect.width;
        for (int i = 0; i < count; i++)
        {
            var piece = Instantiate(piecePrefab, container);
            float size = Random.Range(8, 16);
            piece.color = Colors[i % Colors.Length];
            piece.rectTransform.sizeDelta = new Vector2(size, size);
            pieces[i] = piece.rectTransform;
            delay[i] = Random.value * 1.2f;
            duration[i] = 2.2f + Random.value * 1.8f;
            startX[i] = Random.value * width;
            drift[i] = (Random.value - .5f) * 200f;
            Place(i, 0f);
        }
        elapsed = 0f;
        enabled = true;
    }

    public void Clear()
    {
        if (pieces != null)
            foreach (var p in pieces) if (p != null) Destroy(p.gameObject);
        pieces = null;
        enabled = false;
    }

    void Update()
    {
        if (pieces == null) return;
        elapsed += Time.unscaledDeltaTime;
        for (int i = 0; i < pieces.Length; i++) Place(i, Mathf.Clamp01((elapsed - delay[i]) / duration[i]));
    }

    // k = hoever het stukje is (0 = boven, 1 = onder het scherm)
    void Place(int i, float k)
    {
        float height = container.rect.height;
        float y = Mathf.Lerp(20f, -height * 1.1f, k);
        pieces[i].anchoredPosition = new Vector2(startX[i] + drift[i] * k, y);
        pieces[i].localRotation = Quaternion.Euler(0, 0, 720f * k);
    }

    void OnDisable()
    {
        if (pieces == null) return;
        Clear();
    }
}
