using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public static class MenuDeviceInput
{
    public static InputDevice FindPressedDevice(ICollection<InputDevice> exclude = null)
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && (exclude == null || !exclude.Contains(keyboard)) && keyboard.anyKey.wasPressedThisFrame)
            return keyboard;

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (exclude != null && exclude.Contains(gamepad)) continue;
            if (AnyGamepadInput(gamepad)) return gamepad;
        }
        return null;
    }

    public static Vector2Int Direction(InputDevice device)
    {
        bool up = false, down = false, left = false, right = false;

        if (device is Gamepad gamepad)
        {
            up = gamepad.dpad.up.wasPressedThisFrame || gamepad.leftStick.up.wasPressedThisFrame;
            down = gamepad.dpad.down.wasPressedThisFrame || gamepad.leftStick.down.wasPressedThisFrame;
            left = gamepad.dpad.left.wasPressedThisFrame || gamepad.leftStick.left.wasPressedThisFrame;
            right = gamepad.dpad.right.wasPressedThisFrame || gamepad.leftStick.right.wasPressedThisFrame;
        }
        else if (device is Keyboard keyboard)
        {
            up = keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame;
            down = keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame;
            left = keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame;
            right = keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame;
        }

        if (up) return Vector2Int.up;
        if (down) return Vector2Int.down;
        if (left) return Vector2Int.left;
        if (right) return Vector2Int.right;
        return Vector2Int.zero;
    }

    public static int HeldHorizontal(InputDevice device)
    {
        bool left = false, right = false;

        if (device is Gamepad gamepad)
        {
            left = gamepad.dpad.left.isPressed || gamepad.leftStick.left.isPressed;
            right = gamepad.dpad.right.isPressed || gamepad.leftStick.right.isPressed;
        }
        else if (device is Keyboard keyboard)
        {
            left = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
            right = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;
        }

        if (left == right) return 0;
        return left ? -1 : 1;
    }

    public static bool ConfirmPressed(InputDevice device)
    {
        if (device is Gamepad gamepad) return gamepad.buttonSouth.wasPressedThisFrame;
        if (device is Keyboard keyboard)
            return keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame;
        return false;
    }

    public static bool BackPressed(InputDevice device)
    {
        if (device is Gamepad gamepad) return gamepad.buttonEast.wasPressedThisFrame;
        if (device is Keyboard keyboard) return keyboard.escapeKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame;
        return false;
    }

    public static bool PausePressed(InputDevice device)
    {
        if (device is Gamepad gamepad) return gamepad.startButton.wasPressedThisFrame;
        if (device is Keyboard keyboard) return keyboard.escapeKey.wasPressedThisFrame;
        return false;
    }

    private static bool AnyGamepadInput(Gamepad gamepad)
    {
        ButtonControl[] controls =
        {
            gamepad.buttonSouth, gamepad.buttonEast, gamepad.buttonNorth, gamepad.buttonWest, gamepad.startButton,
            gamepad.dpad.up, gamepad.dpad.down, gamepad.dpad.left, gamepad.dpad.right,
            gamepad.leftStick.up, gamepad.leftStick.down, gamepad.leftStick.left, gamepad.leftStick.right
        };

        foreach (ButtonControl control in controls)
        {
            if (control.wasPressedThisFrame) return true;
        }
        return false;
    }
}
