using System.Collections.Generic;
using UnityEngine;

// Collectible on the board that gives the player a random event card.
public class EventCardPickupHandler : CollectibleHandler
{
    [Tooltip("Event card prefabs (with an EventCardHandler) the player can get from this pickup.")]
    [SerializeField] private List<GameObject> possibleEventCards = new List<GameObject>();

    public override void GetCollectible(Transform player)
    {
        base.GetCollectible(player);

        if (possibleEventCards.Count == 0)
        {
            Debug.LogWarning($"{name} has no event cards to give.");
            return;
        }

        if (player.TryGetComponent(out PlayerData playerData))
        {
            GameObject card = possibleEventCards[Random.Range(0, possibleEventCards.Count)];
            playerData.GetBasicCard(new CardStats(card));
        }
    }
}
