using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class MinigameExplanationScreen : MonoBehaviour
{
    [SerializeField] private List<MinigameReadySlot> slots = new List<MinigameReadySlot>();
    [SerializeField] private TMP_Text readyText;
    [SerializeField] private float startDelay = 1f;

    private Action _onAllReady;
    private bool _starting;

    public void Show(Action onAllReady)
    {
        _onAllReady = onAllReady;
        gameObject.SetActive(true);

        foreach (MinigameReadySlot slot in slots) slot.Begin(OnSlotAccepted);

        OnSlotAccepted(null);
    }

    private void OnSlotAccepted(MinigameReadySlot slot)
    {
        if (_starting || slots.Any(s => !s.IsReady)) return;

        _starting = true;
        StartCoroutine(StartAfterDelay());
    }

    private IEnumerator StartAfterDelay()
    {
        if (readyText != null) readyText.gameObject.SetActive(true);
        yield return new WaitForSeconds(startDelay);

        _onAllReady?.Invoke();
        gameObject.SetActive(false);
    }
}
