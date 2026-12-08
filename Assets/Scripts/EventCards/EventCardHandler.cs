using UnityEngine;

// Base class for every event card. Event cards live in the player's EventCards folder,
// are used once and are then removed from the player's hand.
// Make a new event card by inheriting from this class and overriding UseEvent.
public abstract class EventCardHandler : BasicCardHandler, ICardHandler
{
    public override void OnPressed(Transform player)
    {
        base.OnPressed(player);
        UseEvent(player);
    }

    // Do the event here. Call FinishEvent when the event is done.
    protected abstract void UseEvent(Transform player);

    // Short text that explains the card, used on shop cards (e.g. "Steal\n5 coins").
    public abstract string ReturnDescription();

    // Whether using this card right now would do anything. The CPU uses this to decide if it plays the card.
    public virtual bool IsUseful(Transform player)
    {
        return true;
    }

    // Removes the card from the player's hand and gives the player back their turn options.
    protected void FinishEvent(Transform player)
    {
        if (player.TryGetComponent(out PlayerData playerData))
        {
            playerData.RemoveBasicCard(this);
        }

        Transform folder = transform.parent;
        transform.SetParent(null);
        Destroy(gameObject);

        if (folder) folder.gameObject.SetActive(false);

        if (player.TryGetComponent(out PlayerTurnHandling playerTurnHandling))
        {
            playerTurnHandling.PlayerChooseCard();
        }
    }
}
