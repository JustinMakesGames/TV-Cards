// Houdt bij welk scherm zichtbaar is (hoofdmenu, startscherm of het spel) en doet de zwarte overgang ertussen.
using System;
using System.Collections;
using UnityEngine;

public enum GameScreen { MainMenu, Start, Game }

public class ScreenFlow : MonoBehaviour
{
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject startScreen;
    [SerializeField] GameObject gameScreen;
    [SerializeField] CanvasGroup fade;          // zwart vlak over het hele scherm

    public GameScreen Current { get; private set; } = GameScreen.MainMenu;

    void Awake() { fade.alpha = 0f; fade.gameObject.SetActive(false); }

    public void Show(GameScreen screen)
    {
        Current = screen;
        mainMenu.SetActive(screen == GameScreen.MainMenu);
        startScreen.SetActive(screen == GameScreen.Start);
        gameScreen.SetActive(screen == GameScreen.Game);
    }

    // Fade naar zwart, wissel van scherm, fade weer terug.
    public void Transition(GameScreen screen, Action afterSwitch = null)
    {
        StartCoroutine(FadeRoutine(screen, afterSwitch));
    }

    IEnumerator FadeRoutine(GameScreen screen, Action afterSwitch)
    {
        const float half = 0.25f;
        fade.gameObject.SetActive(true);
        for (float t = 0; t < half; t += Time.unscaledDeltaTime) { fade.alpha = t / half; yield return null; }
        fade.alpha = 1f;
        Show(screen);
        afterSwitch?.Invoke();
        for (float t = 0; t < half; t += Time.unscaledDeltaTime) { fade.alpha = 1f - t / half; yield return null; }
        fade.alpha = 0f;
        fade.gameObject.SetActive(false);
    }
}
