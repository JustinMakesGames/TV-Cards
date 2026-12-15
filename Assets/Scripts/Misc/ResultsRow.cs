using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultsRow : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text placementText;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text gainText;

    private static readonly string[] PlacementNames = { "1st", "2nd", "3rd", "4th" };

    public void Setup(PlayerData playerData, int placement, int gain)
    {
        if (background) background.color = Color.Lerp(playerData.playerColor, Color.white, 0.5f);
        if (placementText) placementText.text = placement - 1 < PlacementNames.Length ? PlacementNames[placement - 1] : $"#{placement}";
        if (nameText) nameText.text = playerData.playerName;
        if (gainText) gainText.text = $"+{gain}";

        SetCoins(playerData.Coins);
        ShowGain(false);
    }

    public void SetCoins(int coins)
    {
        if (coinsText) coinsText.text = $"{coins} coins";
    }

    public void ShowGain(bool show)
    {
        if (gainText) gainText.gameObject.SetActive(show);
    }

    public void SetGainScale(float scale)
    {
        if (gainText) gainText.transform.localScale = Vector3.one * scale;
    }
}
