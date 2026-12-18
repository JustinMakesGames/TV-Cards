// Eén knop van het hoofdmenu: toont of hij geselecteerd is, laat hem indrukken en naar binnen schuiven.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButton : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] Button button;
    [SerializeField] Image frame;
    [SerializeField] UiMotion labelPulse;     // laat de tekst pulseren als de knop geselecteerd is
    [SerializeField] CanvasGroup group;

    Vector2 home;
    bool homeKnown;
    bool isSelected;

    public Button Button { get { return button; } }
    public RectTransform Rect { get { return (RectTransform)transform; } }

    // Plek van de knop in rust (zonder het optillen of indrukken).
    public Vector2 Home
    {
        get
        {
            if (!homeKnown) { home = Rect.anchoredPosition; homeKnown = true; }
            return home;
        }
    }

    public event Action<MenuButton> Hovered;

    public void OnPointerEnter(PointerEventData e) { Hovered?.Invoke(this); }

    // Geselecteerd: 3 pixels omhoog, iets helderder en de tekst pulseert.
    public void SetSelected(bool selected)
    {
        isSelected = selected;
        Rect.anchoredPosition = Home + new Vector2(0, selected ? 3 : 0);
        frame.color = selected ? new Color(1.12f, 1.12f, 1.12f, 1f) : Color.white;
        labelPulse.enabled = selected;
    }

    // Kort indrukken: 4 pixels omlaag en veel helderder.
    public IEnumerator Press()
    {
        Rect.anchoredPosition = Home + new Vector2(0, -4);
        frame.color = new Color(1.7f, 1.7f, 1.7f, 1f);
        yield return new WaitForSecondsRealtime(0.13f);
        SetSelected(isSelected);
    }

    // Schuift van links naar zijn plek (als de TV aangaat).
    public IEnumerator SlideIn(float delay)
    {
        group.alpha = 0f;
        for (float t = 0; t < delay; t += Time.unscaledDeltaTime) yield return null;
        const float duration = 0.45f;
        float lift = isSelected ? 3f : 0f;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            float k = Mathf.Floor(t / duration * 5f) / 5f;   // 5 blokkerige stapjes
            group.alpha = 1f;
            Rect.anchoredPosition = Home + new Vector2(-70f * (1f - k), lift);
            yield return null;
        }
        group.alpha = 1f;
        SetSelected(isSelected);
    }
}
