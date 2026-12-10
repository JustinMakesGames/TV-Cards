using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public static class CharacterSelectionApplier
{
    public static bool HasSelection => CharacterSelectionSaveManager.Current != null;

    public static Players HostCharacter
    {
        get
        {
            if (!HasSelection) return Players.RedPlayer;

            foreach (CharacterSelectionEntry entry in CharacterSelectionSaveManager.Current.players)
            {
                if (entry.isPlayer && entry.character >= 0) return (Players)entry.character;
            }
            return Players.RedPlayer;
        }
    }

    public static int SeatOf(string playerName)
    {
        if (!HasSelection || !Enum.TryParse(playerName, out Players character)) return -1;

        List<CharacterSelectionEntry> entries = CharacterSelectionSaveManager.Current.players;
        return entries.FindIndex(entry => entry.character == (int)character);
    }

    public static void ApplyRoles(IEnumerable<Transform> players)
    {
        if (!HasSelection) return;

        foreach (Transform player in players)
        {
            if (player == null || !player.TryGetComponent(out PlayerOrCPUChecker checker)) continue;
            checker.SetPlayer(FindEntry(player.name) != null ? PlayerOrCPU.Player : PlayerOrCPU.CPU);
        }
    }

    public static void ApplyDevices(IEnumerable<Transform> players)
    {
        if (!HasSelection) return;

        List<PlayerInput> inputs = new List<PlayerInput>();
        foreach (Transform player in players)
        {
            if (player == null || !player.gameObject.activeInHierarchy || !player.TryGetComponent(out PlayerInput input)) continue;
            inputs.Add(input);
            input.enabled = false;
        }

        foreach (PlayerInput input in inputs)
        {
            InputDevice device = CharacterSelectionSaveManager.GetDevice(FindEntry(input.name));
            if (device == null) continue;

            input.enabled = true;
            if (!input.user.valid) continue;

            if (device is Keyboard && Mouse.current != null) input.SwitchCurrentControlScheme(device, Mouse.current);
            else input.SwitchCurrentControlScheme(device);
        }
    }

    public static void Apply(IEnumerable<Transform> players)
    {
        List<Transform> list = new List<Transform>(players);
        ApplyRoles(list);
        ApplyDevices(list);
    }

    private static CharacterSelectionEntry FindEntry(string playerName)
    {
        if (!Enum.TryParse(playerName, out Players character)) return null;

        foreach (CharacterSelectionEntry entry in CharacterSelectionSaveManager.Current.players)
        {
            if (entry.isPlayer && entry.character == (int)character) return entry;
        }
        return null;
    }
}
