// Reserve-klikken: als het Input System om welke reden dan ook geen klikken doorgeeft,
// stuurt dit script de klik zelf naar de knop/kaart onder de muis.
// Het gebruikt OnGUI-muisgebeurtenissen; die komen altijd binnen, ook in de Game view.
// Heeft het gewone systeem de klik al afgehandeld, dan doet dit script niets (geen dubbele klik).
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClickFallback : MonoBehaviour
{
    static int lastModuleClickFrame = -100;
    int downFrame = -100;

    // Elke klik-handler meldt hier dat het gewone systeem de klik heeft afgehandeld.
    public static void NoteClick() { lastModuleClickFrame = Time.frameCount; }

    // Handig: knop koppelen aan een actie en de klik melden.
    public static void Listen(Button button, Action action)
    {
        button.onClick.AddListener(() => { NoteClick(); action(); });
    }

    void OnGUI()
    {
        var e = Event.current;
        if (e == null || e.button != 0) return;
        if (e.type == EventType.MouseDown) downFrame = Time.frameCount;
        else if (e.type == EventType.MouseUp)
        {
            var pos = new Vector2(e.mousePosition.x, Screen.height - e.mousePosition.y);
            StartCoroutine(ClickLater(pos, downFrame < 0 ? Time.frameCount : downFrame));
        }
    }

    IEnumerator ClickLater(Vector2 pos, int pressFrame)
    {
        // geef het Input System 3 frames de tijd om de klik zelf af te handelen
        yield return null; yield return null; yield return null;
        if (lastModuleClickFrame >= pressFrame - 2) yield break;

        var es = EventSystem.current;
        if (es == null) yield break;
        var data = new PointerEventData(es) { position = pos, button = PointerEventData.InputButton.Left };
        var hits = new List<RaycastResult>();
        es.RaycastAll(data, hits);
        if (hits.Count == 0) yield break;
        var target = ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
        if (target == null) yield break;
        data.pointerPress = target;
        data.pointerCurrentRaycast = hits[0];
        ExecuteEvents.Execute(target, data, ExecuteEvents.pointerClickHandler);
    }
}
