using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public class CharacterSelectionEntry
{
    public Players player;
    public bool isPlayer;
    public int character = -1;
    public int deviceId = -1;
    public string deviceName;
}

[Serializable]
public class CharacterSelectionSaveData
{
    public List<CharacterSelectionEntry> players = new List<CharacterSelectionEntry>();
}

public static class CharacterSelectionSaveManager
{
    private const string FileName = "CharacterSelection.json";

    public static CharacterSelectionSaveData Current { get; private set; }

    private static string Path => Application.persistentDataPath + "/" + FileName;

    public static void SaveSelection(CharacterSelectionSaveData data)
    {
        Current = data;
        File.WriteAllText(Path, JsonUtility.ToJson(data, true));
        Debug.Log("Saved character selection");
    }

    public static CharacterSelectionSaveData LoadSelection()
    {
        if (Current != null) return Current;
        if (!File.Exists(Path)) return null;

        Current = JsonUtility.FromJson<CharacterSelectionSaveData>(File.ReadAllText(Path));
        return Current;
    }

    public static InputDevice GetDevice(CharacterSelectionEntry entry)
    {
        return entry == null || entry.deviceId < 0 ? null : InputSystem.GetDeviceById(entry.deviceId);
    }
}
