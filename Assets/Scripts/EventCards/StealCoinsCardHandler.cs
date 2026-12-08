using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Event card: the player picks another player and steals coins from them.
public class StealCoinsCardHandler : EventCardHandler
{
    [SerializeField] private int coinsToSteal = 5;
    [Tooltip("Card that gets spawned for every other player, so the player can pick who to steal from. Needs a TargetPlayerCard component.")]
    [SerializeField] private GameObject targetCardPrefab;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text amountText;

    private readonly List<GameObject> _targetCards = new List<GameObject>();
    private readonly List<GameObject> _hiddenCards = new List<GameObject>();
    private Transform _user;

    private void Awake()
    {
        if (titleText) titleText.text = "Steal";
        if (amountText) amountText.text = $"{coinsToSteal} coins";
    }

    public override string ReturnDescription()
    {
        return $"Steal\n{coinsToSteal} coins";
    }

    public override bool IsUseful(Transform player)
    {
        foreach (Transform opponent in ReturnOpponents(player))
        {
            if (opponent.TryGetComponent(out PlayerData data) && data.Coins > 0) return true;
        }

        return false;
    }

    protected override void UseEvent(Transform player)
    {
        List<Transform> opponents = ReturnOpponents(player);

        if (opponents.Count == 0 || targetCardPrefab == null)
        {
            if (targetCardPrefab == null) Debug.LogWarning($"{name} has no target card prefab assigned.");
            FinishEvent(player);
            return;
        }

        _user = player;
        Transform folder = transform.parent;

        // Hide the event cards so only the "who do you steal from" cards are shown.
        _hiddenCards.Clear();
        foreach (Transform card in folder)
        {
            if (!card.gameObject.activeSelf) continue;
            card.gameObject.SetActive(false);
            _hiddenCards.Add(card.gameObject);
        }

        _targetCards.Clear();
        foreach (Transform opponent in opponents)
        {
            GameObject targetCard = Instantiate(targetCardPrefab, folder);
            if (targetCard.TryGetComponent(out TargetPlayerCard target))
            {
                target.Setup(this, opponent);
            }

            _targetCards.Add(targetCard);
        }

        if (player.TryGetComponent(out PlayerCardPickSystem cardPickSystem))
        {
            cardPickSystem.SetCards(new List<GameObject>(_targetCards));
        }
    }

    // Called by a TargetPlayerCard when the player picks who to steal from.
    public void StealFrom(Transform target)
    {
        if (_user == null) return;

        int stolen = 0;
        if (target.TryGetComponent(out PlayerData targetData))
        {
            stolen = Mathf.Min(coinsToSteal, targetData.Coins);
            targetData.ChangeCoinAmount(-stolen);
        }

        if (_user.TryGetComponent(out PlayerData userData))
        {
            userData.ChangeCoinAmount(stolen);
        }

        Transform user = _user;
        CleanupTargets();
        FinishEvent(user);
    }

    // Removes the target cards and shows the hidden event cards again.
    // Also called when the player backs out of choosing a target.
    public void CleanupTargets()
    {
        foreach (GameObject targetCard in _targetCards)
        {
            if (targetCard) Destroy(targetCard);
        }

        foreach (GameObject card in _hiddenCards)
        {
            if (card) card.SetActive(true);
        }

        _targetCards.Clear();
        _hiddenCards.Clear();
        _user = null;
    }

    private List<Transform> ReturnOpponents(Transform player)
    {
        List<Transform> opponents = new List<Transform>();
        if (!GameManager.Instance || GameManager.Instance.ReturnPlayers() == null) return opponents;

        foreach (Transform other in GameManager.Instance.ReturnPlayers())
        {
            if (other != null && other != player) opponents.Add(other);
        }

        return opponents;
    }
}
