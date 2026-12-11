using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SwapPlacesCardHandler : TargetEventCardHandler
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;

    private void Awake()
    {
        if (titleText) titleText.text = "Swap";
        if (subtitleText) subtitleText.text = "places";
    }

    public override string ReturnDescription()
    {
        return "Swap\nplaces";
    }

    public override string ReturnTargetInfo(Transform user, Transform target)
    {
        if (!user.TryGetComponent(out PlayerData userData) || !target.TryGetComponent(out PlayerData targetData)) return "";

        int distance = CPUBoardHelper.ReturnDistance(userData.ReturnPlayerPosition(), targetData.ReturnPlayerPosition());
        return distance == 1 ? "1 tile" : $"{distance} tiles";
    }

    public override int ReturnTargetScore(Transform user, Transform target)
    {
        if (!user.TryGetComponent(out PlayerData userData) || !target.TryGetComponent(out PlayerData targetData)) return 0;

        Vector2Int userPosition = userData.ReturnPlayerPosition();
        Vector2Int targetPosition = targetData.ReturnPlayerPosition();

        List<Vector2Int> opponentsNow = CPUBoardHelper.ReturnOpponentPositions(user);
        List<Vector2Int> opponentsAfterSwap = new List<Vector2Int>(opponentsNow);
        opponentsAfterSwap.Remove(targetPosition);
        opponentsAfterSwap.Add(userPosition);

        int damageNow = ReturnBestDamage(userData, userPosition, opponentsNow);
        int damageAfterSwap = ReturnBestDamage(userData, targetPosition, opponentsAfterSwap);

        return Mathf.Max(0, damageAfterSwap - damageNow);
    }

    protected override void ApplyToTarget(Transform user, Transform target)
    {
        if (!user.TryGetComponent(out PlayerData userData) || !target.TryGetComponent(out PlayerData targetData)) return;

        Vector2Int userPosition = userData.ReturnPlayerPosition();
        Vector2Int targetPosition = targetData.ReturnPlayerPosition();

        userData.SetPosition(targetPosition);
        targetData.SetPosition(userPosition);
    }

    private int ReturnBestDamage(PlayerData playerData, Vector2Int position, List<Vector2Int> opponents)
    {
        int bestDamage = 0;

        foreach (AttackCardHandler card in CPUBoardHelper.ReturnAttackCards(playerData))
        {
            if (CPUBoardHelper.CanHitFrom(position, card.ReturnRange(), opponents))
            {
                bestDamage = Mathf.Max(bestDamage, card.ReturnDamage());
            }
        }

        return bestDamage;
    }
}
