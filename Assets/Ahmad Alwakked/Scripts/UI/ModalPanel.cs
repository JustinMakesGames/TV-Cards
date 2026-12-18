// Basis voor panelen die over het spel heen komen (instellingen, trofeeën).
using System;
using UnityEngine;

public abstract class ModalPanel : MonoBehaviour
{
    public bool IsOpen { get { return gameObject.activeSelf; } }

    public event Action Opened;
    public event Action Closed;

    protected void OpenPanel()
    {
        gameObject.SetActive(true);
        Opened?.Invoke();
    }

    public void Close()
    {
        if (!IsOpen) return;
        gameObject.SetActive(false);
        Closed?.Invoke();
    }
}
