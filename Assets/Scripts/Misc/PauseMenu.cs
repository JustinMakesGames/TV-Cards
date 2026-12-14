using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject screen;
    [SerializeField] private MainMenuInputHandler menu;
    [SerializeField] private SettingsMenuHandler settings;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private readonly List<PlayerInput> _pausedInputs = new List<PlayerInput>();
    private float _timeScale = 1f;
    private bool _closing;

    private void Update()
    {
        if (_closing || SceneFader.IsFading) return;

        if (!IsPaused)
        {
            InputDevice device = PlayerDevices().FirstOrDefault(MenuDeviceInput.PausePressed);
            if (device != null) Pause(device);
            return;
        }

        if (menu.ClaimedDevice == null || !menu.ClaimedDevice.added)
        {
            settings.Close();
            return;
        }

        if (menu.AcceptsInput && MenuDeviceInput.PausePressed(menu.ClaimedDevice)) Continue();
    }

    private void OnDestroy()
    {
        if (!IsPaused) return;

        IsPaused = false;
        Time.timeScale = 1f;
    }

    public void Continue()
    {
        if (!IsPaused || _closing) return;

        StartCoroutine(Close());
    }

    public void ExitToMainMenu()
    {
        if (!IsPaused || _closing) return;

        _closing = true;
        MinigameSession.End();
        SceneFader.RestartGame(mainMenuSceneName);
    }

    private void Pause(InputDevice device)
    {
        IsPaused = true;
        _timeScale = Time.timeScale;
        Time.timeScale = 0f;

        foreach (PlayerInput input in PlayerInput.all)
        {
            if (!input.inputIsActive) continue;

            input.DeactivateInput();
            _pausedInputs.Add(input);
        }

        screen.SetActive(true);
        menu.Open(device);
    }

    private IEnumerator Close()
    {
        _closing = true;
        menu.HideMenu();
        screen.SetActive(false);

        yield return null;

        foreach (PlayerInput input in _pausedInputs)
        {
            if (input != null && input.isActiveAndEnabled) input.ActivateInput();
        }
        _pausedInputs.Clear();

        Time.timeScale = _timeScale;
        IsPaused = false;
        _closing = false;
    }

    private static IEnumerable<InputDevice> PlayerDevices()
    {
        if (CharacterSelectionApplier.HasSelection)
        {
            return CharacterSelectionSaveManager.Current.players
                .Where(entry => entry.isPlayer)
                .Select(CharacterSelectionSaveManager.GetDevice)
                .Where(device => device != null);
        }

        IEnumerable<InputDevice> devices = Gamepad.all;
        return Keyboard.current != null ? devices.Append(Keyboard.current) : devices;
    }
}
