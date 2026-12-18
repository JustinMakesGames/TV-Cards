// De grote tekst midden op het speelveld ("LEVEL 1", "COMBO x3!") die in- en uitfade.
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BannerView : MonoBehaviour
{
    [SerializeField] Text label;

    Coroutine running;

    void Awake() { label.color = Color.clear; }

    // sizeInCells: grootte van de letters in pixel-blokjes (lettergrootte = 9 x dit getal)
    public void Show(string text, int sizeInCells, Color color)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Fade(text, sizeInCells, color));
    }

    IEnumerator Fade(string text, int sizeInCells, Color c)
    {
        label.text = text;
        label.fontSize = sizeInCells * PixelFont.Grid;
        for (float t = 0; t < 1.4f; t += Time.deltaTime)
        {
            float a = t < 0.2f ? t / 0.2f : t > 1.0f ? 1f - (t - 1.0f) / 0.4f : 1f;
            label.color = new Color(c.r, c.g, c.b, a * 0.95f);
            yield return null;
        }
        label.color = new Color(c.r, c.g, c.b, 0);
    }
}
