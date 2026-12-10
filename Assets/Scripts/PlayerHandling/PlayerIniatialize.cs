using System.Linq;
using UnityEngine;

public class PlayerIniatialize : MonoBehaviour
{
    [SerializeField] private Transform[] players;
    [SerializeField] private bool lineUpBySeat;
    [SerializeField] private Transform[] playerCameras;

    private void Awake()
    {
        CharacterSelectionApplier.ApplyRoles(players);
        if (lineUpBySeat) LineUpBySeat();
    }

    private void Start()
    {
        CharacterSelectionApplier.ApplyDevices(players);
        PlayerHolder.SetPlayers(players);
    }

    private void LineUpBySeat()
    {
        if (!CharacterSelectionApplier.HasSelection) return;

        Vector3[] spots = players.Select(player => player.position).OrderBy(position => position.x).ToArray();
        Vector3[] offsets = new Vector3[players.Length];

        for (int i = 0; i < players.Length; i++)
        {
            int seat = CharacterSelectionApplier.SeatOf(players[i].name);
            if (seat < 0 || seat >= spots.Length) continue;
            offsets[i] = spots[seat] - players[i].position;
        }

        for (int i = 0; i < players.Length; i++)
        {
            players[i].position += offsets[i];
            if (playerCameras != null && i < playerCameras.Length && playerCameras[i] != null) playerCameras[i].position += offsets[i];
        }
    }
}
