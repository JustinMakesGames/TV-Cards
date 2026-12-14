using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShopHandler : MonoBehaviour
{
    public static ShopHandler Instance;

    [Header("Cards")]
    [Tooltip("Every card prefab that can show up in the shop. Each prefab needs a ShopCardHandler component.")]
    [SerializeField] private List<GameObject> possibleShopCards = new List<GameObject>();
    [SerializeField] private int amountOfCardsInShop = 3;

    [Header("UI")]
    [SerializeField] private GameObject shopPanel;
    [Tooltip("Parent (e.g. with a HorizontalLayoutGroup) the shop cards get spawned in.")]
    [SerializeField] private Transform shopCardFolder;
    [Tooltip("Cancel 'card' (needs ShopCancelCardHandler). Gets put at the end of the row so it can be selected like a card.")]
    [SerializeField] private GameObject cancelCard;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float messageDuration = 1.5f;
    [SerializeField] private string cannotBuyMessage = "You can't buy this!";

    private readonly List<GameObject> _spawnedCards = new List<GameObject>();
    private Transform _currentPlayer;
    private Coroutine _messageRoutine;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (!Instance) Instance = this;

        if (shopPanel) shopPanel.SetActive(false);
        if (messageText) messageText.gameObject.SetActive(false);
    }

    public void OpenShop(Transform player)
    {
        if (player == null || !player.TryGetComponent(out PlayerCardPickSystem cardPickSystem))
        {
            ContinueGame();
            return;
        }

        _currentPlayer = player;
        IsOpen = true;

        if (shopPanel) shopPanel.SetActive(true);
        SpawnShopCards();

        cardPickSystem.SetCards(ReturnSelectableCards());
    }

    public void TryBuyCard(ShopCardHandler shopCard, Transform player)
    {
        if (!IsOpen || player != _currentPlayer) return;

        if (!player.TryGetComponent(out PlayerData playerData) || playerData.Coins < shopCard.ReturnPrice())
        {
            ShowMessage(cannotBuyMessage);
            ReturnToCardPicking(shopCard.gameObject);
            return;
        }

        playerData.ChangeCoinAmount(-shopCard.ReturnPrice());
        shopCard.GiveCard(playerData);

        // Player can only buy one card per visit, so the shop closes after a purchase.
        CloseShop();
    }

    public void CancelShop()
    {
        if (!IsOpen) return;
        CloseShop();
    }

    private void SpawnShopCards()
    {
        ClearShopCards();

        if (possibleShopCards.Count == 0)
        {
            Debug.LogWarning("ShopHandler has no possible shop cards assigned.");
            return;
        }

        for (int i = 0; i < amountOfCardsInShop; i++)
        {
            GameObject randomCard = possibleShopCards[Random.Range(0, possibleShopCards.Count)];
            GameObject cardClone = Instantiate(randomCard, shopCardFolder);
            _spawnedCards.Add(cardClone);
        }

        if (cancelCard)
        {
            cancelCard.SetActive(true);
            cancelCard.transform.SetAsLastSibling();
        }
    }

    private List<GameObject> ReturnSelectableCards()
    {
        List<GameObject> cards = new List<GameObject>(_spawnedCards);
        if (cancelCard) cards.Add(cancelCard);
        return cards;
    }

    private void ReturnToCardPicking(GameObject startCard)
    {
        if (_currentPlayer.TryGetComponent(out PlayerCardPickSystem cardPickSystem))
        {
            cardPickSystem.SetCards(ReturnSelectableCards(), startCard);
        }
    }

    private void CloseShop()
    {
        IsOpen = false;
        _currentPlayer = null;

        ClearShopCards();
        HideMessage();
        if (cancelCard) cancelCard.SetActive(false);
        if (shopPanel) shopPanel.SetActive(false);

        ContinueGame();
    }

    private void ClearShopCards()
    {
        foreach (GameObject card in _spawnedCards)
        {
            if (card) Destroy(card);
        }

        _spawnedCards.Clear();
    }

    private void ContinueGame()
    {
        GameManager.Instance.NextTurn();
    }

    private void ShowMessage(string message)
    {
        if (!messageText)
        {
            Debug.Log(message);
            return;
        }

        if (_messageRoutine != null) StopCoroutine(_messageRoutine);
        _messageRoutine = StartCoroutine(ShowMessageRoutine(message));
    }

    private void HideMessage()
    {
        if (_messageRoutine != null) StopCoroutine(_messageRoutine);
        _messageRoutine = null;
        if (messageText) messageText.gameObject.SetActive(false);
    }

    private IEnumerator ShowMessageRoutine(string message)
    {
        messageText.text = message;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(messageDuration);
        messageText.gameObject.SetActive(false);
        _messageRoutine = null;
    }
}
