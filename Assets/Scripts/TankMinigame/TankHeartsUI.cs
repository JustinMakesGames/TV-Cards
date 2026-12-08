using UnityEngine;
using UnityEngine.UI;

public class TankHeartsUI : MonoBehaviour
{
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float eliminatedAlpha = 0.4f;

    public void SetHearts(int amount)
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].sprite = i < amount ? fullHeart : emptyHeart;

        if (amount <= 0 && canvasGroup != null) canvasGroup.alpha = eliminatedAlpha;
    }
}
