// Speelt een rij plaatjes af op een Image (zoals een GIF). Elk plaatje heeft zijn eigen duur.
using UnityEngine;
using UnityEngine.UI;

public class SpriteFrameAnimator : MonoBehaviour
{
    [SerializeField] Image target;

    Sprite[] frames;
    float[] seconds;
    int index;
    float timer;

    public void Setup(Sprite[] newFrames, float[] newSeconds)
    {
        frames = newFrames;
        seconds = newSeconds;
        index = 0;
        timer = 0f;
        Show();
    }

    void Update()
    {
        if (frames == null || frames.Length < 2) return;
        timer += Time.unscaledDeltaTime;
        float duration = index < seconds.Length ? seconds[index] : 0.25f;
        if (timer < duration) return;
        timer -= duration;
        index = (index + 1) % frames.Length;
        Show();
    }

    void Show()
    {
        if (target != null && frames != null && frames.Length > 0) target.sprite = frames[index];
    }
}
