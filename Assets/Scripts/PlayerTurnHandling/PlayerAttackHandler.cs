using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackHandler : MonoBehaviour
{
    [SerializeField] private GameObject cardFolder;

    [Header("Stomp animation")]
    [SerializeField] private float stompHopDuration = 0.45f;
    [SerializeField] private float stompHopHeight = 1.4f;
    [SerializeField] private float stompStretch = 0.2f;
    [SerializeField] private float stompLandSquash = 0.3f;
    [SerializeField] private float stompLandDuration = 0.12f;
    [SerializeField] private float returnHopDuration = 0.4f;
    [SerializeField] private float returnHopHeight = 1f;

    [Header("Hit reaction")]
    [SerializeField] private float hitSquash = 0.5f;
    [SerializeField] private float hitDuration = 0.45f;
    [SerializeField] private int hitBlinks = 3;
    [SerializeField] private float hitShake = 0.08f;

    public void StartAttack(List<GameObject> gridTiles, int range, int damage)
    {
        StartCoroutine(HandleAttack(ReturnTargets(gridTiles), damage));
    }

    private List<Transform> ReturnTargets(List<GameObject> gridTiles)
    {
        List<Transform> targets = new List<Transform>();

        foreach (GameObject tile in gridTiles)
        {
            if (!tile || !tile.TryGetComponent(out GridTile gridTile)) continue;

            foreach (Transform otherPlayer in gridTile.ReturnPlayers())
            {
                if (!otherPlayer || otherPlayer == transform || targets.Contains(otherPlayer)) continue;
                targets.Add(otherPlayer);
            }
        }

        return targets;
    }

    private IEnumerator HandleAttack(List<Transform> targets, int damage)
    {
        if (cardFolder) cardFolder.SetActive(false);

        Transform piece = TryGetComponent(out PlayerData playerData) ? playerData.ReturnPlayerObject() : null;

        if (piece && targets.Count > 0)
        {
            Vector3 home = piece.position;
            float pivotToBottom = BoardHop.PivotToBottom(piece);
            Coroutine lastHit = null;

            foreach (Transform target in targets)
            {
                Transform targetPiece = target.TryGetComponent(out PlayerData targetData) ? targetData.ReturnPlayerObject() : null;

                if (targetPiece)
                {
                    Vector3 stompPosition = new Vector3(targetPiece.position.x, BoardHop.Top(targetPiece) - pivotToBottom, targetPiece.position.z);
                    yield return BoardHop.Hop(piece, stompPosition, stompHopDuration, stompHopHeight, stompStretch);

                    lastHit = StartCoroutine(PlayHitReaction(targetPiece));
                }

                StealHearts(target, damage);

                if (targetPiece) yield return BoardHop.Squash(piece, stompLandDuration, stompLandSquash);
            }

            yield return BoardHop.Hop(piece, home, returnHopDuration, returnHopHeight, stompStretch);
            yield return BoardHop.Squash(piece, stompLandDuration, stompLandSquash * 0.5f);

            if (lastHit != null) yield return lastHit;
        }
        else
        {
            foreach (Transform target in targets) StealHearts(target, damage);
        }

        if (TryGetComponent(out PlayerTurnHandling playerTurnHandling))
        {
            playerTurnHandling.PlayerChooseCard();
        }
    }

    private IEnumerator PlayHitReaction(Transform targetPiece)
    {
        Vector3 position = targetPiece.position;
        Vector3 baseScale = targetPiece.localScale;
        float pivotToBottom = BoardHop.PivotToBottom(targetPiece);
        Renderer[] renderers = targetPiece.GetComponentsInChildren<Renderer>();

        for (float time = 0f; time < hitDuration; time += Time.deltaTime)
        {
            float progress = time / hitDuration;
            float squash = -hitSquash * (1f - progress) * Mathf.Cos(progress * Mathf.PI * 3f);
            Vector3 shake = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)) * (hitShake * (1f - progress));

            BoardHop.SetPose(targetPiece, position + shake, baseScale, pivotToBottom, squash);

            bool visible = Mathf.FloorToInt(progress * hitBlinks * 2f) % 2 == 0;
            foreach (Renderer pieceRenderer in renderers) pieceRenderer.enabled = visible;

            yield return null;
        }

        foreach (Renderer pieceRenderer in renderers) pieceRenderer.enabled = true;
        targetPiece.localScale = baseScale;
        targetPiece.position = position;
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
