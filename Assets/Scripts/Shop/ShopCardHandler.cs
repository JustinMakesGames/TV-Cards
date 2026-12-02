using TMPro;
using UnityEngine;

public enum ShopCardType
{
    Basic,
    Movement,
    Attack
}

// Put this on a shop card prefab. When pressed it tries to buy the card.
public class ShopCardHandler : BasicCardHandler, ICardHandler
{
    [SerializeField] private int price;
    [SerializeField] private TMP_Text priceText;

    [Header("What the player gets")]
    [SerializeField] private ShopCardType cardType;
    [Tooltip("The card prefab that gets added to the player's hand when bought.")]
    [SerializeField] private GameObject cardToGive;
    [SerializeField] private int movement;
    [SerializeField] private int range;
    [SerializeField] private int damage;

    private void Awake()
    {
        if (priceText) priceText.text = price.ToString();
    }

    public int ReturnPrice()
    {
        return price;
    }

    public override void OnPressed(Transform player)
    {
        base.OnPressed(player);

        if (ShopHandler.Instance) ShopHandler.Instance.TryBuyCard(this, player);
    }

    public void GiveCard(PlayerData playerData)
    {
        if (!cardToGive)
        {
            Debug.LogWarning($"{name} has no card to give assigned.");
            return;
        }

        switch (cardType)
        {
            case ShopCardType.Basic:
                playerData.GetBasicCard(new CardStats(cardToGive));
                break;
            case ShopCardType.Movement:
                playerData.GetMovementCard(new MovementCardStats(cardToGive, movement));
                break;
            case ShopCardType.Attack:
                playerData.GetAttackCard(new AttackCardStats(cardToGive, range, damage));
                break;
        }
    }
}
