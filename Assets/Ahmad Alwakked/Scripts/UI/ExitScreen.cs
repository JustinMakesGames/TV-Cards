// Het zwarte "TV uit" scherm na EXIT. Na een paar seconden sluit het spel af; een klik of toets zet de TV weer aan.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ExitScreen : MonoBehaviour
{
    [SerializeField] Button turnOnButton;          // onzichtbare knop over het hele scherm
    [SerializeField] float secondsBeforeQuit = 3f;

    public event Action TurnedOn;

    void Awake() { ClickFallback.Listen(turnOnButton, TurnOn); }

    public void Show()
    {
        gameObject.SetActive(true);
        StartCoroutine(QuitAfterDelay());
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.anyKey.wasPressedThisFrame) TurnOn();
    }

    void TurnOn()
    {
        StopAllCoroutines();
        gameObject.SetActive(false);
        TurnedOn?.Invoke();
    }

    IEnumerator QuitAfterDelay()
    {
        yield return new WaitForSecondsRealtime(secondsBeforeQuit);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // in de editor: stop de Play-modus
#else
        Application.Quit();
#endif
    }
}
