using System.Collections;
using UnityEngine;

public static class BoardHop
{
    public static float PivotToBottom(Transform piece)
    {
        Renderer pieceRenderer = piece.GetComponentInChildren<Renderer>();
        return pieceRenderer ? pieceRenderer.bounds.min.y - piece.position.y : 0f;
    }

    public static float Top(Transform piece)
    {
        Renderer pieceRenderer = piece.GetComponentInChildren<Renderer>();
        return pieceRenderer ? pieceRenderer.bounds.max.y : piece.position.y;
    }

    public static IEnumerator Hop(Transform piece, Vector3 target, float duration, float height, float stretch)
    {
        Vector3 start = piece.position;
        Vector3 baseScale = piece.localScale;
        float pivotToBottom = PivotToBottom(piece);

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float progress = time / duration;
            float arc = 4f * progress * (1f - progress);
            Vector3 position = Vector3.Lerp(start, target, progress) + Vector3.up * (arc * height);

            SetPose(piece, position, baseScale, pivotToBottom, Mathf.Sin(progress * Mathf.PI) * stretch);
            yield return null;
        }

        piece.localScale = baseScale;
        piece.position = target;
    }

    public static IEnumerator Squash(Transform piece, float duration, float amount)
    {
        Vector3 position = piece.position;
        Vector3 baseScale = piece.localScale;
        float pivotToBottom = PivotToBottom(piece);

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            SetPose(piece, position, baseScale, pivotToBottom, -Mathf.Sin(time / duration * Mathf.PI) * amount);
            yield return null;
        }

        piece.localScale = baseScale;
        piece.position = position;
    }

    public static void SetPose(Transform piece, Vector3 position, Vector3 baseScale, float pivotToBottom, float stretch)
    {
        float heightScale = 1f + stretch;
        float widthScale = 1f - stretch * 0.5f;

        piece.localScale = new Vector3(baseScale.x * widthScale, baseScale.y * heightScale, baseScale.z * widthScale);
        piece.position = position + Vector3.up * (pivotToBottom * (1f - heightScale));
    }
}
