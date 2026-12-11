using System.Collections.Generic;
using UnityEngine;

public abstract class TargetEventCardHandler : EventCardHandler
{
    [Tooltip("Card that gets spawned for every other player, so the player can pick a target. Needs a TargetPlayerCard component.")]
    [SerializeField] private GameObject targetCardPrefab;

    private readonly List<GameObject> _targetCards = new List<GameObject>();
    private readonly List<GameObject> _hiddenCards = new List<GameObject>();
    private Transform _user;

    protected abstract void ApplyToTarget(Transform user, Transform target);

    public abstract string ReturnTargetInfo(Transform user, Transform target);

    public abstract int ReturnTargetScore(Transform user, Transform target);

    public override bool IsUseful(Transform player)
    {
        foreach (Transform opponent in ReturnOpponents(player))
        {
            if (ReturnTargetScore(player, opponent) > 0) return true;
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

        // Hide the event cards so only the target cards are shown.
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
                target.Setup(this, player, opponent);
            }

            _targetCards.Add(targetCard);
        }

        if (player.TryGetComponent(out PlayerCardPickSystem cardPickSystem))
        {
            cardPickSystem.SetCards(new List<GameObject>(_targetCards));
        }
    }

    // Called by a TargetPlayerCard when the player picks a target.
    public void ChooseTarget(Transform target)
    {
        if (_user == null) return;

        Transform user = _user;
        ApplyToTarget(user, target);
        CleanupTargets();
        FinishEvent(user);
    }

    // Removes the target cards and shows the hidden event cards again.
    // Also called when the player backs out of choosing a target.
    public void CleanupTargets()
    {
        List<GameObject> targetCards = new List<GameObject>(_targetCards);
        List<GameObject> hiddenCards = new List<GameObject>(_hiddenCards);

        _targetCards.Clear();
        _hiddenCards.Clear();
        _user = null;

        foreach (GameObject targetCard in targetCards)
        {
            if (targetCard) Destroy(targetCard);
        }

        foreach (GameObject card in hiddenCards)
        {
            if (card) card.SetActive(true);
        }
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
