using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsMenuHandler : MonoBehaviour
{
    [SerializeField] private MainMenuInputHandler mainMenu;
    [SerializeField] private PlayerUISelectionHandler selectionHandler;
    [SerializeField] private GameObject screen;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundSlider;
    [SerializeField] private TMP_Text musicValueText;
    [SerializeField] private TMP_Text soundValueText;
    [SerializeField] private GameObject backButton;
    [SerializeField] private float step = 0.05f;
    [SerializeField] private float repeatDelay = 0.4f;
    [SerializeField] private float repeatRate = 0.06f;

    private GameObject[,] _grid;
    private int _openedFrame = -1;
    private float _nextRepeat;
    private int _heldDirection;

    private void Awake()
    {
        _grid = new GameObject[1, 3];
        _grid[0, 0] = musicSlider.gameObject;
        _grid[0, 1] = soundSlider.gameObject;
        _grid[0, 2] = backButton;
    }

    public void Open()
    {
        mainMenu.HideMenu();
        screen.SetActive(true);
        Canvas.ForceUpdateCanvases();

        musicSlider.SetValueWithoutNotify(VolumeSettings.Music);
        soundSlider.SetValueWithoutNotify(VolumeSettings.Sound);
        RefreshTexts();

        selectionHandler.SetPossibleGameObjects(_grid);
        _openedFrame = Time.frameCount;
        _heldDirection = 0;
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

        Vector2Int direction = MenuDeviceInput.Direction(device);
        if (direction.y != 0) selectionHandler.Move(new Vector2Int(0, -direction.y));

        HandleSliderInput(device);

        if (MenuDeviceInput.BackPressed(device))
        {
            Close();
            return;
        }

        if (MenuDeviceInput.ConfirmPressed(device) && SelectedObject() == backButton) Close();
    }

    private void HandleSliderInput(InputDevice device)
    {
        int held = MenuDeviceInput.HeldHorizontal(device);
        if (held == 0)
        {
            _heldDirection = 0;
            return;
        }

        if (held != _heldDirection)
        {
            _heldDirection = held;
            _nextRepeat = Time.unscaledTime + repeatDelay;
            ChangeSelected(held);
        }
        else if (Time.unscaledTime >= _nextRepeat)
        {
            _nextRepeat = Time.unscaledTime + repeatRate;
            ChangeSelected(held);
        }
    }

    private void ChangeSelected(int direction)
    {
        GameObject selected = SelectedObject();
        if (selected == musicSlider.gameObject) ChangeVolume(VolumeType.Music, musicSlider, direction);
        else if (selected == soundSlider.gameObject) ChangeVolume(VolumeType.Sound, soundSlider, direction);
    }

    private void ChangeVolume(VolumeType type, Slider slider, int direction)
    {
        float value = Mathf.Clamp01(Mathf.Round((slider.value + direction * step) / step) * step);
        slider.SetValueWithoutNotify(value);
        VolumeSettings.Set(type, value);
        RefreshTexts();
    }

    private void RefreshTexts()
    {
        musicValueText.text = Mathf.RoundToInt(musicSlider.value * 100f) + "%";
        soundValueText.text = Mathf.RoundToInt(soundSlider.value * 100f) + "%";
    }

    private GameObject SelectedObject()
    {
        Vector2Int coordinates = selectionHandler.Coordinates;
        return _grid[coordinates.x, coordinates.y];
    }
}
