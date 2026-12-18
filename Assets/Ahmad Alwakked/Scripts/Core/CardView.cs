// Eén kaart: omdraaien, idle- en attack-animatie, andere achterkant bij hover.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public const float AnimStep = 0.14f;   // tijd per animatie-plaatje

    [SerializeField] RectTransform holder;   // schudt bij een fout
    [SerializeField] Image back;
    [SerializeField] Image front;

    Sprite backNormal, backHover;
    Sprite[] turnFrames;
    Sprite[] current;
    bool attacking;
    int frame;
    float timer;
    float bobOffset;

    public CharacterData Data { get; private set; }
    public bool FaceUp { get; private set; }   // de kaart ligt open
    public bool Matched { get; set; }          // het paar is gevonden
    public bool Busy { get; private set; }     // er loopt een draai-animatie

    public event Action<CardView> Clicked;

    public void Setup(CharacterData data, Sprite normalBack, Sprite hoverBack, Sprite[] turn, float bob)
    {
        Data = data; backNormal = normalBack; backHover = hoverBack; turnFrames = turn; bobOffset = bob;
        back.sprite = backNormal;
        front.sprite = data.idle[0];
        front.rectTransform.localScale = new Vector3(0f, 1f, 1f);
        current = data.idle;
    }

    void Update()
    {
        // zacht op en neer zweven zolang de kaart dicht ligt
        float y = Mathf.Sin((Time.time + bobOffset) * 2.4f) * 4f;
        back.rectTransform.anchoredPosition = !FaceUp && !Matched ? new Vector2(0, y) : Vector2.zero;

        if (!(FaceUp || Matched) || Busy) return;
        timer += Time.deltaTime;
        if (timer < AnimStep) return;
        timer = 0f;
        frame++;
        if (frame >= current.Length)
        {
            if (attacking) { attacking = false; current = Data.idle; }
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

    public void OnPointerClick(PointerEventData e)
    {
        ClickFallback.NoteClick();
        Clicked?.Invoke(this);
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (!FaceUp && !Matched && !Busy) back.sprite = backHover;
    }

    public void OnPointerExit(PointerEventData e)
    {
        if (!FaceUp && !Matched && !Busy) back.sprite = backNormal;
    }

    public void FlipUp()
    {
        FaceUp = true;
        StartCoroutine(FlipUpRoutine());
    }

    public void FlipDown() { StartCoroutine(FlipDownRoutine()); }

    public void Shake() { StartCoroutine(ShakeRoutine()); }

    // omdraaien zoals in de web-versie: eerst 6 plaatjes van de draai-animatie, dan de voorkant openklappen
    IEnumerator FlipUpRoutine()
    {
        Busy = true;
        back.enabled = true;
        for (int i = 0; i < 6 && i < turnFrames.Length; i++) { back.sprite = turnFrames[i]; yield return new WaitForSeconds(0.025f); }
        back.enabled = false;
        current = Data.idle; frame = 0; attacking = false; front.sprite = current[0];
        foreach (float x in new[] { .15f, .4f, .65f, .88f, 1f })
        {
            front.rectTransform.localScale = new Vector3(x, 1f, 1f);
            yield return new WaitForSeconds(0.025f);
        }
        Busy = false;
    }

    IEnumerator FlipDownRoutine()
    {
        Busy = true;
        foreach (float x in new[] { .88f, .65f, .4f, .15f, 0f })
        {
            front.rectTransform.localScale = new Vector3(x, 1f, 1f);
            yield return new WaitForSeconds(0.025f);
        }
        back.enabled = true;
        for (int i = 5; i < 10 && i < turnFrames.Length; i++) { back.sprite = turnFrames[i]; yield return new WaitForSeconds(0.025f); }
        back.sprite = backNormal;
        FaceUp = false;
        Busy = false;
    }

    IEnumerator ShakeRoutine()
    {
        Vector2 home = holder.anchoredPosition;
        for (int i = 0; i < 8; i++)
        {
            holder.anchoredPosition = home + new Vector2((i % 2 == 0 ? 1 : -1) * 8f, 0);
            yield return new WaitForSeconds(0.05f);
        }
        holder.anchoredPosition = home;
    }
}
