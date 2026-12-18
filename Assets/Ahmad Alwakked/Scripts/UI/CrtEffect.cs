// Het "TV aan" en "TV uit" effect van het hoofdmenu: een lichtstreepje dat groeit of krimpt, plus ruis.
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CrtEffect : MonoBehaviour
{
    [SerializeField] AudioManager audioManager;
    [SerializeField] RectTransform screen;    // alles wat meekrimpt
    [SerializeField] Image flash;             // wit vlak voor de felle gloed
    [SerializeField] RawImage noise;          // TV-ruis

    const float Thin = 0.004f;                // dikte van het streepje
    PixelLayer noiseLayer;

    void Awake()
    {
        noiseLayer = new PixelLayer(240, 135);
        noise.texture = noiseLayer.tex;
        noise.gameObject.SetActive(false);
    }

    public IEnumerator PowerOn()
    {
        audioManager.PlaySfx(Sfx.TvNoise);
        audioManager.PlaySfx(Sfx.TvOn);
        StartCoroutine(NoiseBurst(0.15f, 0.45f));
        const float duration = 0.8f;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            float p = t / duration;
            if (p < 0.25f) Apply(Mathf.Lerp(Thin, 1f, p / 0.25f), Thin, 1f);                         // streepje wordt breed
            else if (p < 0.625f) Apply(1f, Mathf.Lerp(Thin, 1f, (p - 0.25f) / 0.375f), Mathf.Lerp(1f, 0.35f, (p - 0.25f) / 0.375f));
            else Apply(1f, 1f, Mathf.Lerp(0.35f, 0f, (p - 0.625f) / 0.375f));
            yield return null;
        }
        Apply(1f, 1f, 0f);
    }

    public IEnumerator PowerOff()
    {
        audioManager.PlaySfx(Sfx.TvOff);
        audioManager.PlaySfx(Sfx.TvNoise);
        const float duration = 0.5f;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            float p = t / duration;
            if (p < 0.45f) Apply(1f, Mathf.Lerp(1f, Thin, p / 0.45f), Mathf.Lerp(0f, 0.7f, p / 0.45f));   // beeld wordt een streep
            else if (p < 0.85f) Apply(Mathf.Lerp(1f, Thin, (p - 0.45f) / 0.4f), Thin, 1f);              // streep wordt een stipje
            else Apply(0f, 0f, 1f);
            yield return null;
        }
        Apply(0f, 0f, 0f);
    }

    void Apply(float scaleX, float scaleY, float flashAlpha)
    {
        screen.localScale = new Vector3(scaleX, scaleY, 1f);
        flash.color = new Color(1f, 1f, 1f, flashAlpha);
    }

    IEnumerator NoiseBurst(float delay, float duration)
    {
        for (float t = 0; t < delay; t += Time.unscaledDeltaTime) yield return null;
        noise.gameObject.SetActive(true);
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            byte alpha = (byte)(255f * (1f - t / duration) * 0.85f);
            for (int i = 0; i < noiseLayer.px.Length; i++)
            {
                byte v = (byte)Random.Range(0, 256);
                noiseLayer.px[i] = new Color32(v, v, v, alpha);
            }
            noiseLayer.Apply();
            yield return null;
        }
        noise.gameObject.SetActive(false);
    }
}
