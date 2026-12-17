using UnityEngine;

public class NoCardsCardHandler : BasicCardHandler, ICardHandler
{
    public override void OnPressed(Transform player)
    {
        base.OnPressed(player);

        if (player.TryGetComponent(out PlayerTurnHandling playerTurnHandling))
        {
            playerTurnHandling.GoBackToOptions();
        }
    }
}
