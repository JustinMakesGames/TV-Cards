// Het win-scherm "LEVEL COMPLETE": draaiende stralen, confetti, lint, sterren, gevonden figuren en cijfers.
// Hetzelfde scherm als in de web-versie.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Alles wat het win-scherm moet laten zien.
public struct WinResult
{
    public int Level, Stars, SecondsLeft, Mistakes, TimeBonus, ScoreBefore, ScoreAfter;
    public IList<CharacterData> Found;
}

public class WinPanel : MonoBehaviour
{
    [SerializeField] CardMemoryAssets assets;
    [SerializeField] RectTransform panel;
    [SerializeField] RectTransform ribbon;
    [SerializeField] Text levelText;
    [SerializeField] Image[] stars;
    [SerializeField] Image[] foundImages;
    [SerializeField] Text timeValue;
    [SerializeField] Text mistakesValue;
    [SerializeField] Text bonusValue;
    [SerializeField] Text scoreValue;
    [SerializeField] Button nextButton;
    [SerializeField] Confetti confetti;

    public bool IsOpen { get { return gameObject.activeSelf; } }

    public event Action NextLevelClicked;

    void Awake() { ClickFallback.Listen(nextButton, Hide); }

    // Sluit het scherm en meldt dat de speler verder wil.
    void Hide()
    {
        confetti.Clear();
        gameObject.SetActive(false);
        NextLevelClicked?.Invoke();
    }

    public void Show(WinResult r)
    {
        gameObject.SetActive(true);
        levelText.text = "LEVEL " + r.Level;
        timeValue.text = LevelRules.FormatTime(r.SecondsLeft);
        mistakesValue.text = r.Mistakes.ToString();
        bonusValue.text = "+" + r.TimeBonus;
        scoreValue.text = r.ScoreBefore.ToString();

        StopAllCoroutines();
        StartCoroutine(UiAnimations.PopIn(panel, Vector2.zero, 0f, .6f, .6f, 0f, new Vector2(0, 120)));
        StartCoroutine(UiAnimations.PopIn(ribbon, ribbon.anchoredPosition, .15f, .6f, .2f, 8f, Vector2.zero));
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].sprite = i < r.Stars ? assets.star : assets.starOff;
            StartCoroutine(UiAnimations.PopIn(stars[i].rectTransform, stars[i].rectTransform.anchoredPosition, .45f + i * .3f, .55f, 0f, 90f, Vector2.zero, 2.5f));
        }
        // gevonden figuren: in het midden naast elkaar zetten (64 breed, 10 ruimte ertussen)
        int count = Mathf.Min(r.Found.Count, foundImages.Length);
        float left = (panel.rect.width - (count * 64 + (count - 1) * 10)) / 2f;
        for (int i = 0; i < foundImages.Length; i++)
        {
            bool has = i < count;
            foundImages[i].gameObject.SetActive(has);
            if (!has) continue;
            var rt = foundImages[i].rectTransform;
            rt.anchoredPosition = new Vector2(left + i * 74 + 32, rt.anchoredPosition.y);   // +32: draaipunt ligt in het midden
            foundImages[i].sprite = r.Found[i].idle[0];
            StartCoroutine(UiAnimations.PopIn(rt, rt.anchoredPosition, 1.2f + i * .08f, .4f, 0f, 90f, Vector2.zero, 2.5f));
        }
        StartCoroutine(CountUpScore(r.ScoreBefore, r.ScoreAfter));
        confetti.Burst();
    }

    // De score telt op nadat de rest in beeld is.
    IEnumerator CountUpScore(int from, int to)
    {
        for (float t = 0; t < 1.3f; t += Time.unscaledDeltaTime) yield return null;
        const float duration = .9f;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            scoreValue.text = Mathf.RoundToInt(Mathf.Lerp(from, to, t / duration)).ToString();
            yield return null;
        }
        scoreValue.text = to.ToString();
    }
}
