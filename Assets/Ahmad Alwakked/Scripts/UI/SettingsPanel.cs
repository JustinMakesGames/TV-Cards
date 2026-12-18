// Het instellingen-menu: muziek en geluid aan/uit, volumes, level opnieuw, hoofdmenu en voortgang wissen.
using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : ModalPanel
{
    [SerializeField] AudioManager audioManager;

    [Header("Geluid")]
    [SerializeField] Button musicToggle;
    [SerializeField] Text musicToggleLabel;
    [SerializeField] Slider musicSlider;
    [SerializeField] Button soundToggle;
    [SerializeField] Text soundToggleLabel;
    [SerializeField] Slider soundSlider;

    [Header("Knoppen")]
    [SerializeField] Button restartButton;
    [SerializeField] Button mainMenuButton;
    [SerializeField] Button resetButton;
    [SerializeField] Text resetLabel;
    [SerializeField] Button closeButton;

    public event Action RestartRequested, MainMenuRequested, ResetRequested;

    void Awake()
    {
        ClickFallback.Listen(musicToggle, audioManager.ToggleMusic);
        ClickFallback.Listen(soundToggle, audioManager.ToggleSound);
        musicSlider.onValueChanged.AddListener(audioManager.SetMusicVolume);
        soundSlider.onValueChanged.AddListener(v => { audioManager.SetSoundVolume(v); audioManager.PlaySfx(Sfx.Flip); });
        ClickFallback.Listen(restartButton, () => { Close(); RestartRequested?.Invoke(); });
        ClickFallback.Listen(mainMenuButton, () => { Close(); MainMenuRequested?.Invoke(); });
        ClickFallback.Listen(resetButton, () => { ResetRequested?.Invoke(); resetLabel.text = "PROGRESS CLEARED"; });
        ClickFallback.Listen(closeButton, Close);
        audioManager.SettingsChanged += Refresh;
    }

    void OnDestroy()
    {
        if (audioManager != null) audioManager.SettingsChanged -= Refresh;
    }

    // inGame: false in het hoofdmenu; dan kun je het level niet herstarten.
    public void Open(bool inGame)
    {
        OpenPanel();
        audioManager.PlaySfx(Sfx.Flip);
        restartButton.interactable = inGame;
        mainMenuButton.interactable = inGame;
        resetLabel.text = "RESET PROGRESS";
        musicSlider.SetValueWithoutNotify(audioManager.MusicVolume);
        soundSlider.SetValueWithoutNotify(audioManager.SoundVolume);
        Refresh();
    }

    void Refresh()
    {
        Show(musicToggle, musicToggleLabel, audioManager.MusicOn);
        Show(soundToggle, soundToggleLabel, audioManager.SoundOn);
    }

    static void Show(Button button, Text label, bool on)
    {
        label.text = on ? "ON" : "OFF";
        button.targetGraphic.color = on ? Palette.Green : Palette.Red;
    }
}
