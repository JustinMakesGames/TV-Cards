using UnityEngine;

public class ShopGridHandler : GridTile
{
    public override void OnStay()
    {
        Transform player = ReturnPlayer();

        if (ShopHandler.Instance == null || player == null)
        {
            base.OnStay();
            return;
        }

        ShopHandler.Instance.OpenShop(player);
    }
}
