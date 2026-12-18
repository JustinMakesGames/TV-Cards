// Het hoofdmenu "CARD TV": bewegende achtergrond, knoppen PLAY / SETTINGS / EXIT, pijltjestoetsen en TV-effecten.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public const string GameSceneName = "Memory";

    // Staat aan als het menu de scene Memory laadt: het spel slaat dan het menu over en toont meteen het startscherm.
    public static bool SkipMenuOnLoad;

    [SerializeField] CardMemoryAssets assets;
    [SerializeField] AudioManager audioManager;
    [SerializeField] SpriteFrameAnimator background;
    [SerializeField] CrtEffect crt;
    [SerializeField] MenuButton[] buttons;      // PLAY, SETTINGS, EXIT
    [SerializeField] RectTransform selector;    // de witte haakjes om de gekozen knop
    [SerializeField] Text footer;
    [SerializeField] ExitScreen exitScreen;

    const int PlayIndex = 0, SettingsIndex = 1;   // de derde knop (EXIT) is de rest

    int selected;
    bool busy;
    int bestScore;

    public event Action PlayRequested;
    public event Action SettingsRequested;

    // Uit te zetten terwijl een paneel (instellingen) over het menu ligt.
    public bool InputEnabled { get; set; } = true;

    void Awake()
    {
        background.Setup(assets.menuFrames, assets.menuFrameSeconds);
        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            ClickFallback.Listen(buttons[i].Button, () => { if (InputEnabled && !busy) StartCoroutine(Activate(index)); });
            buttons[i].Hovered += b => { if (InputEnabled && !busy) Select(Array.IndexOf(buttons, b), true); };
        }
        exitScreen.TurnedOn += () => { busy = false; StartCoroutine(Boot()); };
    }

    void OnEnable()
    {
        busy = false;
        RefreshFooter();
        StartCoroutine(Boot());
    }

    public void SetBestScore(int score)
    {
        bestScore = score;
        RefreshFooter();
    }

    void RefreshFooter()
    {
        string best = bestScore > 0 ? "BEST <color=#ffcf4a>" + bestScore + "</color>  •  " : "";
        footer.text = best + "MADE BY <color=#ffcf4a>AHMAD ALWAKKED</color>";
    }

    // TV gaat aan: beeld verschijnt, knoppen schuiven binnen en daarna verschijnen de haakjes.
    IEnumerator Boot()
    {
        selector.gameObject.SetActive(false);
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].SetSelected(false);
            StartCoroutine(buttons[i].SlideIn(0.25f + i * 0.12f));
        }
        Select(selected, false);
        yield return crt.PowerOn();
        selector.gameObject.SetActive(true);
    }

    void Update()
    {
        if (!InputEnabled || busy) return;
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame) Select(selected + 1, true);
        else if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame) Select(selected - 1, true);
        else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
            StartCoroutine(Activate(selected));
    }

    void Select(int index, bool withSound)
    {
        index = (index + buttons.Length) % buttons.Length;
        if (withSound && index != selected) audioManager.PlaySfx(Sfx.Flip);
        selected = index;
        for (int i = 0; i < buttons.Length; i++) buttons[i].SetSelected(i == index);
        var home = buttons[index].Home;
        var size = buttons[index].Rect.sizeDelta;
        selector.anchoredPosition = home + new Vector2(-12, 12);
        selector.sizeDelta = size + new Vector2(24, 24);
    }

    IEnumerator Activate(int index)
    {
        busy = true;
        Select(index, false);
        audioManager.PlaySfx(Sfx.MenuClick);
        yield return buttons[index].Press();
        if (index == SettingsIndex)
        {
            busy = false;
            SettingsRequested?.Invoke();
            yield break;
        }
        yield return crt.PowerOff();
        if (index == PlayIndex)
        {
            busy = false;
            Play();
        }
        else exitScreen.Show();   // blijft 'busy' tot de TV weer aangezet wordt
    }

    // PLAY: staat dit menu niet in de scene Memory, laad die dan. Anders gaat het spel zelf verder.
    void Play()
    {
        if (SceneManager.GetActiveScene().name != GameSceneName)
        {
            SkipMenuOnLoad = true;
            SceneManager.LoadScene(GameSceneName);
            return;
        }
        PlayRequested?.Invoke();
    }
}
