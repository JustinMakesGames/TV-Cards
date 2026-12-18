using UnityEngine;
using UnityEngine.EventSystems;

// klikken op het rennende hartje
public class HeartClick : MonoBehaviour, IPointerClickHandler
{
    public MemoryGame game;
    public void OnPointerClick(PointerEventData e) { ClickFallback.NoteClick(); if (game != null) game.HeartClicked(); }
}
