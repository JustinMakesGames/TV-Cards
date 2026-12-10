using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UIImage = UnityEngine.UI.Image;

public class CharacterSelectHandler : MonoBehaviour
{
    [SerializeField] private MainMenuInputHandler mainMenu;
    [SerializeField] private GameObject screen;
    [SerializeField] private GameObject[] hideWhileOpen;
    [SerializeField] private CharacterSelectSlot[] slots;
    [SerializeField] private GameObject[] characterOptions;
    [SerializeField] private Button readyButton;
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private float takenAlpha = 0.35f;

    private GameObject[,] _hostGrid;
    private GameObject[,] _guestGrid;
    private Color[] _optionColors;
    private int _openedFrame = -1;
    private bool _starting;

    private void Awake()
    {
        _hostGrid = new GameObject[characterOptions.Length + 1, 1];
        _guestGrid = new GameObject[characterOptions.Length, 1];
        _optionColors = new Color[characterOptions.Length];

        for (int i = 0; i < characterOptions.Length; i++)
        {
            _hostGrid[i, 0] = characterOptions[i];
            _guestGrid[i, 0] = characterOptions[i];
            _optionColors[i] = characterOptions[i].GetComponent<UIImage>().color;
        }
        _hostGrid[characterOptions.Length, 0] = readyButton.gameObject;
    }

    public void Open()
    {
        mainMenu.HideMenu();
        foreach (GameObject hidden in hideWhileOpen) hidden.SetActive(false);
        screen.SetActive(true);
        Canvas.ForceUpdateCanvases();

        foreach (CharacterSelectSlot slot in slots) slot.Leave();
        slots[0].Join(mainMenu.ClaimedDevice, _hostGrid);

        _openedFrame = Time.frameCount;
        _starting = false;
        RefreshOptions();
    }

    private void Close()
    {
        foreach (CharacterSelectSlot slot in slots) slot.Leave();
        screen.SetActive(false);
        foreach (GameObject hidden in hideWhileOpen) hidden.SetActive(true);
        mainMenu.ReturnToMenu();
    }

    private void Update()
    {
        if (!screen.activeSelf || _starting || SceneFader.IsFading || Time.frameCount == _openedFrame) return;

        for (int i = 1; i < slots.Length; i++)
        {
            if (slots[i].Joined && !slots[i].Device.added) slots[i].Leave();
        }

        TryJoin();

        for (int i = 0; i < slots.Length; i++)
        {
            if (!screen.activeSelf || _starting) return;
            if (slots[i].Joined && slots[i].JoinedFrame != Time.frameCount) HandleSlot(i);
        }

        readyButton.interactable = AllChosen();
    }

    private void TryJoin()
    {
        List<InputDevice> used = new List<InputDevice>();
        foreach (CharacterSelectSlot slot in slots)
        {
            if (slot.Joined) used.Add(slot.Device);
        }

        InputDevice device = MenuDeviceInput.FindPressedDevice(used);
        if (device == null) return;

        CharacterSelectSlot free = Array.Find(slots, slot => !slot.Joined);
        if (free != null) free.Join(device, _guestGrid);
    }

    private void HandleSlot(int index)
    {
        CharacterSelectSlot slot = slots[index];

        Vector2Int direction = MenuDeviceInput.Direction(slot.Device);
        if (direction.x != 0) slot.Move(direction.x);

        if (MenuDeviceInput.ConfirmPressed(slot.Device)) Confirm(index);
        else if (MenuDeviceInput.BackPressed(slot.Device)) Back(index);
    }

    private void Confirm(int index)
    {
        CharacterSelectSlot slot = slots[index];
        GameObject hovered = slot.HoveredObject;

        if (hovered == readyButton.gameObject)
        {
            if (index == 0 && AllChosen()) StartGame();
            return;
        }

        int option = Array.IndexOf(characterOptions, hovered);
        if (option < 0 || IsTakenByOther(option, index)) return;

        slot.ClearChoice();
        RefreshOptions();
        slot.Choose(option, hovered);
        RefreshOptions();
    }

    private void Back(int index)
    {
        CharacterSelectSlot slot = slots[index];

        if (slot.HasChosen) slot.ClearChoice();
        else if (index == 0) Close();
        else slot.Leave();

        RefreshOptions();
    }

    private bool IsTakenByOther(int option, int index)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (i != index && slots[i].Joined && slots[i].Choice == option) return true;
        }
        return false;
    }

    private bool AllChosen()
    {
        foreach (CharacterSelectSlot slot in slots)
        {
            if (slot.Joined && !slot.HasChosen) return false;
        }
        return slots[0].Joined;
    }

    private void RefreshOptions()
    {
        for (int i = 0; i < characterOptions.Length; i++)
        {
            Color color = _optionColors[i];
            if (IsTakenByOther(i, -1)) color.a *= takenAlpha;
            characterOptions[i].GetComponent<UIImage>().color = color;
        }
        readyButton.interactable = AllChosen();
    }

    private void AssignCPUCharacters(CharacterSelectionSaveData data)
    {
        List<int> free = new List<int>();
        for (int i = 0; i < characterOptions.Length; i++)
        {
            if (!data.players.Exists(entry => entry.isPlayer && entry.character == i)) free.Add(i);
        }

        foreach (CharacterSelectionEntry entry in data.players)
        {
            if (entry.isPlayer || free.Count == 0) continue;

            int pick = UnityEngine.Random.Range(0, free.Count);
            entry.character = free[pick];
            free.RemoveAt(pick);
        }
    }

    private void StartGame()
    {
        _starting = true;

        CharacterSelectionSaveData data = new CharacterSelectionSaveData();
        for (int i = 0; i < slots.Length; i++)
        {
            CharacterSelectSlot slot = slots[i];
            data.players.Add(new CharacterSelectionEntry
            {
                player = (Players)i,
                isPlayer = slot.Joined,
                character = slot.Choice,
                deviceId = slot.Joined ? slot.Device.deviceId : -1,
                deviceName = slot.Joined ? slot.Device.name : null
            });
        }

        AssignCPUCharacters(data);
        CharacterSelectionSaveManager.SaveSelection(data);
        SceneFader.LoadScene(gameSceneName);
    }
}
