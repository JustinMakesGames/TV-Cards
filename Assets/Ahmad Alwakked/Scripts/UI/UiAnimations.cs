// Korte animaties voor UI-onderdelen (coroutines). Gebruik: StartCoroutine(UiAnimations.Pop(...)).
using System.Collections;
using UnityEngine;

public static class UiAnimations
{
    // zachte "doorschieter": loopt even voorbij 1 en komt dan terug
    public static float EaseOutBack(float k, float overshoot = 1.70158f)
    {
        k = Mathf.Clamp01(k) - 1f;
        return k * k * ((overshoot + 1f) * k + overshoot) + 1f;
    }

    // Verschijnt na een wachttijd (home = de plek waar het onderdeel hoort te staan): groeit van fromScale naar 1, draait terug naar 0 graden en schuift van fromOffset naar zijn plek.
    public static IEnumerator PopIn(RectTransform rt, Vector2 home, float delay, float duration, float fromScale, float fromRotation, Vector2 fromOffset, float overshoot = 1.70158f)
    {
        rt.localScale = Vector3.zero;
        for (float t = 0; t < delay; t += Time.unscaledDeltaTime) yield return null;
        if (rt == null) yield break;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            if (rt == null) yield break;
            float k = EaseOutBack(t / duration, overshoot);
            float s = Mathf.LerpUnclamped(fromScale, 1f, k);
            rt.localScale = new Vector3(s, s, 1f);
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.LerpUnclamped(fromRotation, 0f, k));
            rt.anchoredPosition = Vector2.LerpUnclamped(home + fromOffset, home, k);
            yield return null;
        }
        if (rt == null) yield break;
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        rt.anchoredPosition = home;
    }

    // Even groter en weer terug (bijvoorbeeld een hartje dat erbij komt).
    public static IEnumerator Pop(RectTransform rt)
    {
        const float duration = 0.35f;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            if (rt == null) yield break;
            float s = 1f + Mathf.Sin(t / duration * Mathf.PI) * 0.4f;
            rt.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        if (rt != null) rt.localScale = Vector3.one;
    }

    // Schudden van links naar rechts.
    public static IEnumerator Shake(RectTransform rt, float duration)
    {
        Vector2 home = rt.anchoredPosition;
        Vector2[] steps = { new Vector2(-10, 4), new Vector2(9, -5), new Vector2(-6, 3), new Vector2(4, -2) };
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            if (rt == null) yield break;
            int i = Mathf.Min(steps.Length, (int)(t / duration * (steps.Length + 1)));   // eerste stukje stil
            rt.anchoredPosition = home + (i == 0 ? Vector2.zero : steps[i - 1]);
            yield return null;
        }
        if (rt != null) rt.anchoredPosition = home;
    }
}
