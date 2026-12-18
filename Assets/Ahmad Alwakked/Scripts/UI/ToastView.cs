// Het meldingsbalkje bovenin ("BADGE UNLOCKED!"). Meldingen komen in een rij en schuiven één voor één naar binnen.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToastView : MonoBehaviour
{
    [SerializeField] AudioManager audioManager;
    [SerializeField] RectTransform box;
    [SerializeField] Image icon;
    [SerializeField] Text headline;
    [SerializeField] Text title;
    [SerializeField] Text description;

    struct Message { public Sprite Icon; public string Headline, Title, Description; }

    const float HiddenY = 220f;   // hoogte boven het scherm
    const float ShownY = -150f;

    readonly Queue<Message> queue = new Queue<Message>();
    bool busy;

    void Awake() { box.gameObject.SetActive(false); }

    public void Enqueue(Sprite iconSprite, string headlineText, string titleText, string descriptionText)
    {
        queue.Enqueue(new Message { Icon = iconSprite, Headline = headlineText, Title = titleText, Description = descriptionText });
        if (!busy) StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        busy = true;
        while (queue.Count > 0)
        {
            var m = queue.Dequeue();
            icon.sprite = m.Icon;
            headline.text = m.Headline;
            title.text = m.Title;
            description.text = m.Description;
            box.gameObject.SetActive(true);
            audioManager.PlaySfx(Sfx.Toast);
            yield return Slide(HiddenY, ShownY, .45f);
            yield return new WaitForSecondsRealtime(2.6f);
            yield return Slide(ShownY, HiddenY, .35f);
            box.gameObject.SetActive(false);
        }
        busy = false;
    }

    IEnumerator Slide(float fromY, float toY, float time)
    {
        for (float t = 0; t < time; t += Time.unscaledDeltaTime)
        {
            float k = t / time; k = 1f - (1f - k) * (1f - k);
            box.anchoredPosition = new Vector2(box.anchoredPosition.x, Mathf.Lerp(fromY, toY, k));
            yield return null;
        }
        box.anchoredPosition = new Vector2(box.anchoredPosition.x, toY);
    }
}
