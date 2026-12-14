using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackHandler : MonoBehaviour
{
    [SerializeField] private GameObject cardFolder;

    public void StartAttack(List<GameObject> gridTiles, int range, int damage)
    {
        foreach (GameObject tile in gridTiles)
        {
            if (tile.TryGetComponent(out GridTile gridTile))
            {
                foreach (Transform otherPlayer in gridTile.ReturnPlayers())
                {
                    if (!otherPlayer || otherPlayer == transform) continue;
                    StealHearts(otherPlayer, damage);
                }
            }
        }


        if (cardFolder) cardFolder.SetActive(false);

        if (TryGetComponent(out PlayerTurnHandling playerTurnHandling))
        {
            playerTurnHandling.PlayerChooseCard();
        }
    }

    private void StealHearts(Transform otherPlayer, int damage)
    {
        int stolenHearts = 0;

        if (otherPlayer.TryGetComponent(out PlayerData otherPlayerData))
        {
            stolenHearts = Mathf.Clamp(damage, 0, otherPlayerData.HeartPoints);
            otherPlayerData.ChangeHeartPointsAmount(-stolenHearts);
        }

        if (TryGetComponent(out PlayerData playerData))
        {
            playerData.ChangeHeartPointsAmount(stolenHearts);
        }
    }
}
