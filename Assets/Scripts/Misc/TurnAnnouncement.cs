using System.Collections;
using TMPro;
using UnityEngine;

public class TurnAnnouncement : MonoBehaviour
{
    public static TurnAnnouncement Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform popup;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private TMP_Text shadowText;

    [SerializeField] private string turnTitle = "TURN {0}";
    [SerializeField] private string finalTurnTitle = "FINAL TURN!";
    [SerializeField] private string subtitle = "Turn {0} of {1}";

    [SerializeField] private float popInTime = 0.35f;
    [SerializeField] private float overshoot = 1.2f;
    [SerializeField] private float settleTime = 0.15f;
    [SerializeField] private float holdTime = 1.4f;
    [SerializeField] private float popOutTime = 0.3f;
    [SerializeField] private float popOutScale = 1.4f;
    [SerializeField] private float tiltAngle = 6f;

    private void Awake()
    {
        Instance = this;
        if (panel) panel.SetActive(false);
    }

    public IEnumerator Show(int turn, int maxTurns)
    {
        bool finalTurn = turn >= maxTurns;
        titleText.text = finalTurn ? finalTurnTitle : string.Format(turnTitle, turn);
        subtitleText.text = string.Format(subtitle, turn, maxTurns);
        if (shadowText) shadowText.text = titleText.text;

        panel.SetActive(true);

        for (float time = 0f; time < popInTime; time += Time.deltaTime)
        {
            float progress = time / popInTime;
            SetPose(Mathf.Lerp(0f, overshoot, EaseOut(progress)), progress, Mathf.Lerp(-tiltAngle, 0f, progress));
            yield return null;
        }

        for (float time = 0f; time < settleTime; time += Time.deltaTime)
        {
            SetPose(Mathf.Lerp(overshoot, 1f, time / settleTime), 1f, 0f);
            yield return null;
        }

        SetPose(1f, 1f, 0f);
        yield return new WaitForSeconds(holdTime);

        for (float time = 0f; time < popOutTime; time += Time.deltaTime)
        {
            float progress = time / popOutTime;
            SetPose(Mathf.Lerp(1f, popOutScale, progress), 1f - progress, 0f);
            yield return null;
        }

        panel.SetActive(false);
    }

    private void SetPose(float scale, float alpha, float angle)
    {
        popup.localScale = Vector3.one * scale;
        popup.localRotation = Quaternion.Euler(0f, 0f, angle);
        canvasGroup.alpha = alpha;
    }

    private float EaseOut(float t)
    {
        return 1f - (1f - t) * (1f - t);
    }
}
