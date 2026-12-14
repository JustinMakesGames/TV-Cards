using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class TankGameManager : MonoBehaviour, IMinigameStart
{
    public static TankGameManager Instance { get; private set; }

    [Tooltip("The tanks. Their names must match the main game players (RedPlayer, BluePlayer, ...).")]
    [SerializeField] private List<Transform> players = new List<Transform>();
    [SerializeField] private GameObject winnerBanner;
    [SerializeField] private TMP_Text winnerText;
    [SerializeField] private float resultsShowTime = 3f;

    public bool IsPlaying { get; private set; }

    private readonly List<Transform> _eliminatedOrder = new List<Transform>();

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void StartMinigame()
    {
        _eliminatedOrder.Clear();
        IsPlaying = true;
        Debug.Log($"Tank minigame started with {players.Count} tanks.");
    }

    public void EliminatePlayer(Transform tank)
    {
        if (!IsPlaying || !players.Contains(tank) || _eliminatedOrder.Contains(tank)) return;

        _eliminatedOrder.Add(tank);
        Debug.Log($"{tank.name} is out!");

        if (_eliminatedOrder.Count >= players.Count - 1) EndGame();
    }

    private void EndGame()
    {
        IsPlaying = false;

        List<Transform> ranking = players.Where(p => !_eliminatedOrder.Contains(p)).ToList();
        for (int i = _eliminatedOrder.Count - 1; i >= 0; i--) ranking.Add(_eliminatedOrder[i]);

        if (winnerText != null && ranking.Count > 0)
        {
            winnerText.text = $"{DisplayName(GetPlayerName(ranking[0]))} wins!";
            if (winnerBanner != null) winnerBanner.SetActive(true);
        }

        List<MinigameResult> results = new List<MinigameResult>();
        for (int i = 0; i < ranking.Count; i++) results.Add(new MinigameResult(GetPlayerName(ranking[i]), i + 1));

        StartCoroutine(FinishAfterResults(results));
    }

    private IEnumerator FinishAfterResults(List<MinigameResult> results)
    {
        yield return new WaitForSeconds(resultsShowTime);
        MinigameSession.Finish(results);
    }

    private static string DisplayName(string playerName)
    {
        return playerName.EndsWith("Player") ? playerName.Substring(0, playerName.Length - "Player".Length) : playerName;
    }

    private static string GetPlayerName(Transform tank)
    {
        return tank.TryGetComponent(out TankPlayer tankPlayer) ? tankPlayer.PlayerName : tank.name;
    }

    [ContextMenu("Test: Eliminate Random Tank")]
    private void EliminateRandomTank()
    {
        List<Transform> alive = players.Where(p => !_eliminatedOrder.Contains(p)).ToList();
        if (alive.Count > 0) EliminatePlayer(alive[Random.Range(0, alive.Count)]);
    }
}
