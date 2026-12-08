using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class MinigameCountdown : MonoBehaviour
{
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private int countFrom = 3;
    [SerializeField] private float stepDuration = 0.8f;
    [SerializeField] private string startWord = "START!";
    [SerializeField] private float startShowDuration = 0.8f;
    [SerializeField] private float popScale = 1.6f;
    [SerializeField] private Color numberColor = Color.white;
    [SerializeField] private Color startColor = new Color(1f, 0.85f, 0.2f);

    public void Play(Action onStart)
    {
        StopAllCoroutines();
        StartCoroutine(Run(onStart));
    }

    private IEnumerator Run(Action onStart)
    {
        countdownText.gameObject.SetActive(true);

        for (int number = countFrom; number > 0; number--)
            yield return Pop(number.ToString(), numberColor, stepDuration, false);

        onStart?.Invoke();
        yield return Pop(startWord, startColor, startShowDuration, true);

        countdownText.gameObject.SetActive(false);
    }

    private IEnumerator Pop(string text, Color color, float duration, bool fadeOut)
    {
        countdownText.text = text;
        Transform textTransform = countdownText.transform;

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float progress = time / duration;
            float settle = Mathf.Clamp01(progress / 0.25f);
            textTransform.localScale = Vector3.one * Mathf.Lerp(popScale, 1f, 1f - (1f - settle) * (1f - settle));

            float alpha = fadeOut ? 1f - Mathf.Clamp01((progress - 0.5f) / 0.5f) : 1f;
            countdownText.color = new Color(color.r, color.g, color.b, color.a * alpha);
            yield return null;
        }

        textTransform.localScale = Vector3.one;
    }
}
