using UnityEngine;

public class AttackCardPickupHandler : CollectibleHandler
{

    [SerializeField] private TransformEvent giveAttackCardHandler;
    public override void GetCollectible(Transform player)
    {
        base.GetCollectible(player);

        giveAttackCardHandler?.Invoke(player);
    }
}
