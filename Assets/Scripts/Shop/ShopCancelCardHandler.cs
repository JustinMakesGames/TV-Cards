using UnityEngine;

// The cancel button of the shop. It is selected with the same cursor as the cards.
public class ShopCancelCardHandler : BasicCardHandler, ICardHandler
{
    public override void OnPressed(Transform player)
    {
        base.OnPressed(player);

        if (ShopHandler.Instance) ShopHandler.Instance.CancelShop();
    }
}
