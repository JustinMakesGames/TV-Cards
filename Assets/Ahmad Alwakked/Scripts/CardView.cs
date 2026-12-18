// Eén kaart: omdraaien, idle- en attack-animatie, andere achterkant bij hover.
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public MemoryGame game;
    public MemoryGame.CharData data;
    public Image back, front;
    public bool up, done, busy;

    Sprite[] current;
    bool attacking;
    int frame;
    float timer;
    Vector3 basePos;
    float bobOffset;

    public void Setup(MemoryGame g, MemoryGame.CharData d, Image b, Image f, float bob)
    {
        game = g; data = d; back = b; front = f; bobOffset = bob;
        back.sprite = game.Back(false);
        front.sprite = d.idle[0];
        front.rectTransform.localScale = new Vector3(0f, 1f, 1f);
        current = d.idle;
    }

    void Update()
    {
        // zacht op en neer zweven
        float y = Mathf.Sin((Time.time + bobOffset) * 2.4f) * 4f;
        if (!up && !done) back.rectTransform.anchoredPosition = new Vector2(0, y);
        else back.rectTransform.anchoredPosition = Vector2.zero;

        if (!(up || done) || busy) return;
        timer += Time.deltaTime;
        if (timer < MemoryGame.AnimStep) return;
        timer = 0f;
        frame++;
        if (frame >= current.Length)
        {
            if (attacking) { attacking = false; current = data.idle; }
            frame = 0;
        }
        front.sprite = current[frame];
    }

    public void PlayAttack(Sprite[] attack)
    {
        if (attack == null || attack.Length == 0) return;
        current = attack; attacking = true; frame = 0; timer = 0f;
        front.sprite = current[0];
    }

    public void OnPointerClick(PointerEventData e) { ClickFallback.NoteClick(); game.OnCardClicked(this); }

    public void OnPointerEnter(PointerEventData e)
    {
        if (!up && !done && !busy) back.sprite = game.Back(true);
    }

    public void OnPointerExit(PointerEventData e)
    {
        if (!up && !done && !busy) back.sprite = game.Back(false);
    }

    // omdraaien zoals in de web-versie: eerst 6 plaatjes van de draai-animatie, dan de voorkant openklappen
    public IEnumerator FlipUp()
    {
        busy = true;
        var t = game.TurnFrames();
        back.enabled = true;
        for (int i = 0; i < 6 && i < t.Length; i++) { back.sprite = t[i]; yield return new WaitForSeconds(0.025f); }
        back.enabled = false;
        current = data.idle; frame = 0; attacking = false; front.sprite = current[0];
        foreach (float x in new[] { .15f, .4f, .65f, .88f, 1f })
        {
            front.rectTransform.localScale = new Vector3(x, 1f, 1f);
            yield return new WaitForSeconds(0.025f);
        }
        busy = false;
    }

    public IEnumerator FlipDown()
    {
        busy = true;
        foreach (float x in new[] { .88f, .65f, .4f, .15f, 0f })
        {
            front.rectTransform.localScale = new Vector3(x, 1f, 1f);
            yield return new WaitForSeconds(0.025f);
        }
        var t = game.TurnFrames();
        back.enabled = true;
        for (int i = 5; i < 10 && i < t.Length; i++) { back.sprite = t[i]; yield return new WaitForSeconds(0.025f); }
        back.sprite = game.Back(false);
        busy = false;
    }

    public IEnumerator Shake()
    {
        var rt = (RectTransform)back.transform.parent;   // de 'holder', niet de cel van het grid
        Vector2 p = rt.anchoredPosition;
        for (int i = 0; i < 8; i++)
        {
            rt.anchoredPosition = p + new Vector2((i % 2 == 0 ? 1 : -1) * 8f, 0);
            yield return new WaitForSeconds(0.05f);
        }
        rt.anchoredPosition = p;
    }
}
