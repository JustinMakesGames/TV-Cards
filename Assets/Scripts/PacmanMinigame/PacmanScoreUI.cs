using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PacmanScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text respawnText;
    [SerializeField] private Image powerFill;
    [SerializeField] private CanvasGroup content;
    [SerializeField] private float deadAlpha = 0.35f;

    public void SetScore(int score)
    {
        scoreText.text = score.ToString();
    }

    public void SetPower(float amount)
    {
        powerFill.fillAmount = amount;
    }

    public void SetRespawn(int seconds)
    {
        content.alpha = seconds > 0 ? deadAlpha : 1f;
        respawnText.text = seconds > 0 ? seconds.ToString() : "";
    }
}
