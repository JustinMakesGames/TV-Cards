using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct ResultsEntry
{
    public PlayerData playerData;
    public int placement;
    public int coins;

    public ResultsEntry(PlayerData playerData, int placement, int coins)
    {
        this.playerData = playerData;
        this.placement = placement;
        this.coins = coins;
    }
}

public class ResultsScreen : MonoBehaviour
{
    public static ResultsScreen Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private List<ResultsRow> rows = new List<ResultsRow>();
    [SerializeField] private float rowDelay = 0.3f;
    [SerializeField] private float gainDelay = 0.6f;
    [SerializeField] private float gainPopTime = 0.25f;
    [SerializeField] private float countDuration = 1.2f;
    [SerializeField] private float holdTime = 2.5f;

    private void Awake()
    {
        Instance = this;
    }

    public IEnumerator Show(List<ResultsEntry> entries)
    {
        int count = Mathf.Min(entries.Count, rows.Count);

        foreach (ResultsRow row in rows) row.gameObject.SetActive(false);
        panel.SetActive(true);

        for (int i = 0; i < count; i++)
        {
            rows[i].Setup(entries[i].playerData, entries[i].placement, entries[i].coins);
            rows[i].gameObject.SetActive(true);
            yield return new WaitForSeconds(rowDelay);
        }

        yield return new WaitForSeconds(gainDelay);

        for (int i = 0; i < count; i++) rows[i].ShowGain(entries[i].coins > 0);

        for (float time = 0f; time < gainPopTime; time += Time.deltaTime)
        {
            float scale = 1f + Mathf.Sin(time / gainPopTime * Mathf.PI) * 0.4f;
            for (int i = 0; i < count; i++) rows[i].SetGainScale(scale);
            yield return null;
        }

        for (int i = 0; i < count; i++) rows[i].SetGainScale(1f);

        int[] startCoins = new int[count];
        for (int i = 0; i < count; i++) startCoins[i] = entries[i].playerData.Coins;

        for (float time = 0f; time < countDuration; time += Time.deltaTime)
        {
            float progress = time / countDuration;
            for (int i = 0; i < count; i++)
            {
                rows[i].SetCoins(startCoins[i] + Mathf.RoundToInt(entries[i].coins * progress));
            }
            yield return null;
        }

        for (int i = 0; i < count; i++)
        {
            entries[i].playerData.ChangeCoinAmount(entries[i].coins);
            rows[i].SetCoins(entries[i].playerData.Coins);
        }

        for (int i = count; i < entries.Count; i++)
        {
            entries[i].playerData.ChangeCoinAmount(entries[i].coins);
        }

        yield return new WaitForSeconds(holdTime);

        panel.SetActive(false);
    }
}
