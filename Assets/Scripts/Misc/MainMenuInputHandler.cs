using UnityEngine;
using UnityEngine.InputSystem;

public class MainMenuInputHandler : MonoBehaviour
{
    [SerializeField] private PlayerUISelectionHandler selectionHandler;
    [SerializeField] private GameObject[] buttons;
    [SerializeField] private GameObject backButton;
    [SerializeField] private GameObject titleScreen;
    [SerializeField] private GameObject menuScreen;

    private InputDevice _device;
    private GameObject[,] _grid;
    private int _ignoreInputFrame = -1;
    private Vector2Int _returnCoordinates;

    public InputDevice ClaimedDevice => _device;
    public bool AcceptsInput => enabled && Time.frameCount != _ignoreInputFrame;

    private void Awake()
    {
        _grid = new GameObject[1, buttons.Length];
        for (int i = 0; i < buttons.Length; i++) _grid[0, i] = buttons[i];
    }

    private void Update()
    {
        if (_device != null && !_device.added) _device = null;

        if (_device == null)
        {
            InputDevice pressed = MenuDeviceInput.FindPressedDevice();
            if (pressed != null) Claim(pressed);
            return;
        }

        if (SceneFader.IsFading || Time.frameCount == _ignoreInputFrame) return;

        Vector2Int direction = MenuDeviceInput.Direction(_device);
        if (direction.y != 0) selectionHandler.Move(new Vector2Int(0, -direction.y));

        if (MenuDeviceInput.ConfirmPressed(_device)) Confirm();
        else if (MenuDeviceInput.BackPressed(_device)) SelectBackButton();
    }

    public void Open(InputDevice device)
    {
        enabled = true;
        _ignoreInputFrame = Time.frameCount;
        Claim(device);
    }

    public void HideMenu()
    {
        _returnCoordinates = selectionHandler.Coordinates;
        if (menuScreen != null) menuScreen.SetActive(false);
        enabled = false;
    }

    public void ReturnToMenu()
    {
        if (menuScreen != null) menuScreen.SetActive(true);
        enabled = true;
        _ignoreInputFrame = Time.frameCount;
        Canvas.ForceUpdateCanvases();
        selectionHandler.SetPossibleGameObjects(_grid);
        selectionHandler.SelectCoordinates(_returnCoordinates);
    }

    private void Claim(InputDevice device)
    {
        _device = device;
        if (titleScreen != null) titleScreen.SetActive(false);
        if (menuScreen != null) menuScreen.SetActive(true);
        Canvas.ForceUpdateCanvases();
        selectionHandler.SetPossibleGameObjects(_grid);
    }

    private void Confirm()
    {
        Vector2Int coordinates = selectionHandler.Coordinates;
        selectionHandler.Press();

        if (SceneFader.IsFading || !enabled) return;

        selectionHandler.SetPossibleGameObjects(_grid);
        selectionHandler.SelectCoordinates(coordinates);
    }

    private void SelectBackButton()
    {
        if (backButton == null) return;

        int index = System.Array.IndexOf(buttons, backButton);
        if (index >= 0) selectionHandler.SelectCoordinates(new Vector2Int(0, index));
    }
}
