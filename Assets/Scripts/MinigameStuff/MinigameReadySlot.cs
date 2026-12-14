using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MinigameReadySlot : MonoBehaviour
{
    [SerializeField] private PlayerOrCPUChecker player;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject prompt;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private Color waitingColor = new Color(1f, 1f, 1f, 0.75f);
    [SerializeField] private Color readyColor = Color.white;

    private Action<MinigameReadySlot> _onAccepted;
    private Gamepad _gamepad;
    private bool _waiting;

    public bool IsReady { get; private set; }

    public void Begin(Action<MinigameReadySlot> onAccepted)
    {
        _onAccepted = onAccepted;

        if (player == null || player.PlayerOrCPU() == PlayerOrCPU.CPU)
        {
            SetReady("CPU - Ready!");
            return;
        }

        if (player.TryGetComponent(out PlayerInput playerInput))
            _gamepad = playerInput.devices.OfType<Gamepad>().FirstOrDefault();

        _waiting = true;
        statusText.text = "Waiting...";
        statusText.color = waitingColor;
        promptText.text = _gamepad != null ? "Press A" : "Press SPACE";
    }

    private void Update()
    {
        if (!_waiting || PauseMenu.IsPaused) return;

        bool pressed = _gamepad != null
            ? _gamepad.buttonSouth.wasPressedThisFrame
            : Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        if (pressed) Accept();
    }

    private void Accept()
    {
        _waiting = false;
        SetReady("Ready!");
        _onAccepted?.Invoke(this);
    }

    private void SetReady(string message)
    {
        IsReady = true;
        statusText.text = message;
        statusText.color = readyColor;
        statusText.fontStyle = FontStyles.Bold;
        prompt.SetActive(false);
    }
}
