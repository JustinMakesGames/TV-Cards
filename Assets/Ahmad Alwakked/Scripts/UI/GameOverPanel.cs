// Het verlies-scherm ("GAME OVER" of "TIME'S UP!"). Hetzelfde scherm als in de web-versie.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] RectTransform content;
    [SerializeField] Text titleText;
    [SerializeField] Outline titleGlow;      // rode gloed die gaat flikkeren
    [SerializeField] Text levelLine;
    [SerializeField] Text scoreLine;
    [SerializeField] Button playAgainButton;

    public bool IsOpen { get { return gameObject.activeSelf; } }

    public event Action PlayAgainClicked;

    void Awake() { ClickFallback.Listen(playAgainButton, Hide); }

    void Hide()
    {
        gameObject.SetActive(false);
        PlayAgainClicked?.Invoke();
    }

    public void Show(bool timeUp, int level, int score)
    {
        gameObject.SetActive(true);
        titleText.text = timeUp ? "TIME'S\nUP!" : "GAME\nOVER";
        levelLine.text = "You reached level " + level + ".";
        scoreLine.text = "Score: " + score;
        StopAllCoroutines();
        StartCoroutine(UiAnimations.PopIn(content, Vector2.zero, 0f, .6f, .6f, 0f, new Vector2(0, 120)));
        StartCoroutine(Flicker());
    }

    // Na een tijdje gaat de titel rood gloeien en weer uit.
    IEnumerator Flicker()
    {
        titleGlow.effectColor = new Color(1f, 0.16f, 0.29f, 0f);
        yield return new WaitForSecondsRealtime(.8f);
        bool on = false;
        while (true)
        {
            on = !on;
            titleGlow.effectColor = new Color(1f, 0.16f, 0.29f, on ? .55f : 0f);
            yield return new WaitForSecondsRealtime(.6f);
        }
    }
}
