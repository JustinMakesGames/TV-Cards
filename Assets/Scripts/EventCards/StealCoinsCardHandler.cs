using TMPro;
using UnityEngine;

// Event card: the player picks another player and steals coins from them.
public class StealCoinsCardHandler : TargetEventCardHandler
{
    [SerializeField] private int coinsToSteal = 5;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text amountText;

    private void Awake()
    {
        if (titleText) titleText.text = "Steal";
        if (amountText) amountText.text = $"{coinsToSteal} coins";
    }

    public override string ReturnDescription()
    {
        return $"Steal\n{coinsToSteal} coins";
    }

    public override string ReturnTargetInfo(Transform user, Transform target)
    {
        return $"{ReturnCoins(target)} coins";
    }

    public override int ReturnTargetScore(Transform user, Transform target)
    {
        return ReturnCoins(target);
    }

    protected override void ApplyToTarget(Transform user, Transform target)
    {
        int stolen = 0;
        if (target.TryGetComponent(out PlayerData targetData))
        {
            stolen = Mathf.Min(coinsToSteal, targetData.Coins);
            targetData.ChangeCoinAmount(-stolen);
        }

        if (user.TryGetComponent(out PlayerData userData))
        {
            userData.ChangeCoinAmount(stolen);
        }
    }

    private int ReturnCoins(Transform player)
    {
        return player.TryGetComponent(out PlayerData data) ? data.Coins : 0;
    }
}
