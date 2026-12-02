using UnityEngine;

public class EndTurnCardHandler : BasicCardHandler, ICardHandler
{

    [SerializeField] private TransformEvent movementCardEvent;
    public override void OnPressed(Transform player)
    {
        base.OnPressed(player);
        transform.parent.gameObject.SetActive(false);

        movementCardEvent?.Invoke(player);

        if (player.TryGetComponent(out PlayerData playerData))
        {
            GameObject[,] grid = GridHandler.Instance.ReturnGrid();

            Vector2Int position = playerData.ReturnPlayerPosition();

            if (grid[position.x, position.y].TryGetComponent(out GridTile tile))
            {
                tile.OnStay();
            }
        }
    }
}
