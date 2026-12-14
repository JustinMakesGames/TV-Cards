using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CardPickingType
{
    Random,
    TargetPlayer
}

[RequireComponent(typeof(PlayerData))]
public class CPUCardHandling : MonoBehaviour
{
    private PlayerCardPickSystem _playerCardPickSystem;
    private PlayerData _playerData;

    [SerializeField] private CardPickingType cardPickingType = CardPickingType.TargetPlayer;

    [SerializeField] private int minimumCardMovement;
    [SerializeField] private int maximumCardMovement;
    [SerializeField] private float minimumThinkTime;
    [SerializeField] private float maximumThinkTime;

    [SerializeField] private float chosenCardHoverTime = 0.6f;

    [SerializeField] private float minimumBoardThinkTime = 0.08f;
    [SerializeField] private float maximumBoardThinkTime = 0.18f;
    [SerializeField] private float boardCardHoverTime = 0.2f;

    private void Awake()
    {
        _playerCardPickSystem = GetComponent<PlayerCardPickSystem>();
        _playerData = GetComponent<PlayerData>();
    }

    public void StartCardPicking()
    {
        List<GameObject> cards = _playerCardPickSystem.ReturnCards();
        if (cards == null || cards.Count == 0) return;

        if (ContainsCard<TurnOrderCard>(cards))
        {
            StartCoroutine(PickTurnOrderCard());
            return;
        }

        if (ContainsCard<ShopCardHandler>(cards))
        {
            GameObject shopChoice = ChooseShopCard(cards);
            if (shopChoice != null) StartCoroutine(PickCard(shopChoice));
            else if (ShopHandler.Instance) ShopHandler.Instance.CancelShop();
            return;
        }

        if (cardPickingType == CardPickingType.Random)
        {
            StartCoroutine(CalculateRandomCardPicking());
            return;
        }

        GameObject chosenCard = ChooseCard(cards);

        if (chosenCard == null)
        {
            Debug.LogWarning($"{name} (CPU) found nothing to press.");
            return;
        }

        StartCoroutine(PickCard(chosenCard));
    }

    private GameObject ChooseCard(List<GameObject> cards)
    {
        if (ContainsCard<ShopCardHandler>(cards)) return ChooseShopCard(cards);
        if (ContainsCard<TargetPlayerCard>(cards)) return ChooseTargetPlayer(cards);
        if (ContainsCard<EventCardHandler>(cards)) return ChooseEventCard(cards);
        if (ContainsCard<MovementCardHandling>(cards)) return ChooseMovementCard(cards);
        if (ContainsCard<AttackCardHandler>(cards)) return ChooseAttackCard(cards);

        return ChooseOption(cards);
    }

    // CPU buys a random card it can afford, otherwise it presses cancel.
    private GameObject ChooseShopCard(List<GameObject> cards)
    {
        List<GameObject> affordable = new List<GameObject>();
        GameObject cancel = null;

        foreach (GameObject card in cards)
        {
            if (card.TryGetComponent(out ShopCardHandler shopCard) && shopCard.ReturnPrice() <= _playerData.Coins) affordable.Add(card);
            else if (card.TryGetComponent(out ShopCancelCardHandler _)) cancel = card;
        }

        return affordable.Count > 0 ? affordable[Random.Range(0, affordable.Count)] : cancel;
    }

    // CPU picks the target the event card scores highest (e.g. the player with the most coins).
    private GameObject ChooseTargetPlayer(List<GameObject> cards)
    {
        GameObject best = null;
        int bestScore = int.MinValue;

        foreach (GameObject card in cards)
        {
            if (!card.TryGetComponent(out TargetPlayerCard target)) continue;

            int score = target.ReturnScore();
            if (score > bestScore)
            {
                bestScore = score;
                best = card;
            }
        }

        return best;
    }

    private GameObject ChooseEventCard(List<GameObject> cards)
    {
        foreach (GameObject card in cards)
        {
            if (card.TryGetComponent(out EventCardHandler eventCard) && eventCard.IsUseful(transform)) return card;
        }

        foreach (GameObject card in cards)
        {
            if (card.TryGetComponent(out EventCardHandler _)) return card;
        }

        return null;
    }

    private bool HasUsefulEventCard()
    {
        Transform folder = _playerData.ReturnEventCardFolder();
        if (!folder) return false;

        foreach (Transform child in folder)
        {
            if (child.TryGetComponent(out EventCardHandler eventCard) && eventCard.IsUseful(transform)) return true;
        }

        return false;
    }

    private GameObject ChooseOption(List<GameObject> cards)
    {
        GameObject eventOption = ReturnOption(cards, _playerData.ReturnEventCardFolder());
        if (eventOption && HasUsefulEventCard()) return eventOption;

        GameObject movementOption = ReturnOption(cards, _playerData.ReturnMovementCardFolder());
        if (movementOption && CPUBoardHelper.HasMovementCards(_playerData)) return movementOption;

        GameObject attackOption = ReturnOption(cards, _playerData.ReturnAttackCardFolder());
        if (attackOption && ReturnBestAttackCard() != null) return attackOption;

        foreach (GameObject card in cards)
        {
            if (card.TryGetComponent(out EndTurnCardHandler _)) return card;
        }

        return null;
    }

    private GameObject ChooseMovementCard(List<GameObject> cards)
    {
        if (!TryGetComponent(out CPUMovementHandler movementHandler))
        {
            movementHandler = gameObject.AddComponent<CPUMovementHandler>();
        }

        Vector2Int position = _playerData.ReturnPlayerPosition();
        List<GameObject> bestCards = new List<GameObject>();
        int bestScore = int.MaxValue;

        foreach (GameObject card in cards)
        {
            if (!card.TryGetComponent(out MovementCardHandling movementCard)) continue;

            movementHandler.PlanPath(position, movementCard.ReturnMovement(), out int score);

            if (score < bestScore)
            {
                bestScore = score;
                bestCards.Clear();
            }

            if (score == bestScore) bestCards.Add(card);
        }

        return bestCards.Count > 0 ? bestCards[Random.Range(0, bestCards.Count)] : null;
    }

    private GameObject ChooseAttackCard(List<GameObject> cards)
    {
        AttackCardHandler bestCard = ReturnBestAttackCard();
        if (bestCard != null && cards.Contains(bestCard.gameObject)) return bestCard.gameObject;

        foreach (GameObject card in cards)
        {
            if (card.TryGetComponent(out AttackCardHandler _)) return card;
        }

        return null;
    }

    private AttackCardHandler ReturnBestAttackCard()
    {
        Vector2Int position = _playerData.ReturnPlayerPosition();
        List<Vector2Int> opponents = CPUBoardHelper.ReturnOpponentPositions(transform);

        List<AttackCardHandler> bestCards = new List<AttackCardHandler>();
        int bestDamage = int.MinValue;

        foreach (AttackCardHandler card in CPUBoardHelper.ReturnAttackCards(_playerData))
        {
            if (!CPUBoardHelper.CanHitFrom(position, card.ReturnRange(), opponents)) continue;

            if (card.ReturnDamage() > bestDamage)
            {
                bestDamage = card.ReturnDamage();
                bestCards.Clear();
            }

            if (card.ReturnDamage() == bestDamage) bestCards.Add(card);
        }

        return bestCards.Count > 0 ? bestCards[Random.Range(0, bestCards.Count)] : null;
    }

    private GameObject ReturnOption(List<GameObject> cards, Transform folder)
    {
        if (!folder) return null;

        foreach (GameObject card in cards)
        {
            if (card.TryGetComponent(out OptionsCardHandler option) && option.ReturnCardFolder() == folder)
            {
                return card;
            }
        }

        return null;
    }

    private bool ContainsCard<T>(List<GameObject> cards) where T : Component
    {
        foreach (GameObject card in cards)
        {
            if (card.TryGetComponent(out T _)) return true;
        }

        return false;
    }

    private IEnumerator CalculateRandomCardPicking()
    {
        int randomCardMovement = Random.Range(minimumCardMovement, maximumCardMovement + 1);

        for (int i = 0; i < randomCardMovement; i++)
        {
            yield return new WaitForSeconds(GetBoardThinkTime());
            if (!_playerCardPickSystem.CanChooseCard) yield break;
            int randomDirection = (Random.Range(0, 2) == 0 ? 1 : -1);

            _playerCardPickSystem.HandleMovement(randomDirection);
        }
        yield return new WaitForSeconds(GetBoardThinkTime());

        _playerCardPickSystem.SelectCard();
    }

    private IEnumerator PickTurnOrderCard()
    {
        GameObject chosenCard = null;

        while (_playerCardPickSystem.CanChooseCard)
        {
            List<GameObject> cards = _playerCardPickSystem.ReturnCards();
            if (cards == null || cards.Count == 0) yield break;

            if (!cards.Contains(chosenCard))
            {
                chosenCard = cards[Random.Range(0, cards.Count)];
            }

            int targetIndex = cards.IndexOf(chosenCard);
            int currentIndex = _playerCardPickSystem.ReturnCurrentLocation();

            if (targetIndex == currentIndex)
            {
                yield return new WaitForSeconds(Mathf.Max(chosenCardHoverTime, GetRandomThinkTime()));

                if (_playerCardPickSystem.ReturnCards().Contains(chosenCard)
                    && _playerCardPickSystem.ReturnCurrentLocation() == _playerCardPickSystem.ReturnCards().IndexOf(chosenCard))
                {
                    _playerCardPickSystem.SelectCard();
                    yield break;
                }

                continue;
            }

            yield return new WaitForSeconds(GetRandomThinkTime());
            _playerCardPickSystem.HandleMovement(ReturnShortestDirection(currentIndex, targetIndex, cards.Count));
        }
    }

    private IEnumerator PickCard(GameObject chosenCard)
    {
        while (_playerCardPickSystem.CanChooseCard)
        {
            List<GameObject> cards = _playerCardPickSystem.ReturnCards();
            int targetIndex = cards.IndexOf(chosenCard);
            int currentIndex = _playerCardPickSystem.ReturnCurrentLocation();

            if (targetIndex < 0 || targetIndex == currentIndex) break;

            yield return new WaitForSeconds(GetBoardThinkTime());
            _playerCardPickSystem.HandleMovement(ReturnShortestDirection(currentIndex, targetIndex, cards.Count));
        }

        yield return new WaitForSeconds(Mathf.Max(boardCardHoverTime, GetBoardThinkTime()));

        _playerCardPickSystem.SelectCard();
    }

    private int ReturnShortestDirection(int from, int to, int count)
    {
        int forward = (to - from + count) % count;
        int backward = (from - to + count) % count;
        return forward <= backward ? 1 : -1;
    }

    private float GetRandomThinkTime()
    {
        return Random.Range(minimumThinkTime, maximumThinkTime);
    }

    private float GetBoardThinkTime()
    {
        return Random.Range(minimumBoardThinkTime, maximumBoardThinkTime);
    }
}
