// Het hartje dat door de crypte rent. Je kunt erop klikken om het te vangen.
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HeartRunnerView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] Image image;

    public event Action Clicked;

    public RectTransform Rect { get { return (RectTransform)transform; } }
    public Image Image { get { return image; } }

    public void OnPointerClick(PointerEventData e)
    {
        ClickFallback.NoteClick();
        Clicked?.Invoke();
    }
}
