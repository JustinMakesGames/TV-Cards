using UnityEngine;
using UnityEngine.InputSystem;

public class CreditsMenuHandler : MonoBehaviour
{
    [SerializeField] private MainMenuInputHandler mainMenu;
    [SerializeField] private PlayerUISelectionHandler selectionHandler;
    [SerializeField] private GameObject screen;
    [SerializeField] private GameObject backButton;

    private GameObject[,] _grid;
    private int _openedFrame = -1;

    private void Awake()
    {
        _grid = new GameObject[1, 1];
        _grid[0, 0] = backButton;
    }

    public void Open()
    {
        mainMenu.HideMenu();
        screen.SetActive(true);
        Canvas.ForceUpdateCanvases();

        selectionHandler.SetPossibleGameObjects(_grid);
        _openedFrame = Time.frameCount;
    }

    public void Close()
    {
        if (!screen.activeSelf) return;

        screen.SetActive(false);
        mainMenu.ReturnToMenu();
    }

    private void Update()
    {
        if (!screen.activeSelf || Time.frameCount == _openedFrame) return;

        InputDevice device = mainMenu.ClaimedDevice;
        if (device == null) return;

        if (MenuDeviceInput.BackPressed(device) || MenuDeviceInput.ConfirmPressed(device)) Close();
    }
}
