using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class PacmanGameManager : MonoBehaviour, IMinigameStart
{
    public static PacmanGameManager Instance { get; private set; }

    [Tooltip("The pacmans. Their names must match the main game players (RedPlayer, BluePlayer, ...).")]
    [SerializeField] private List<PacmanPlayer> players = new List<PacmanPlayer>();
    [SerializeField] private PacmanMaze maze;

    [Header("Rules")]
    [SerializeField] private float gameDuration = 90f;
    [SerializeField] private int dotsStolenPerTouch = 10;
    [SerializeField] private float touchDistance = 0.75f;
    [SerializeField] private float newDotsDelay = 0.5f;

    [Header("UI")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private float lowTime = 10f;
    [SerializeField] private Color timerColor = Color.white;
    [SerializeField] private Color lowTimeColor = new Color(1f, 0.35f, 0.35f);
    [SerializeField] private GameObject winnerBanner;
    [SerializeField] private TMP_Text winnerText;
    [SerializeField] private float resultsShowTime = 3f;

    public bool IsPlaying { get; private set; }
    public IReadOnlyList<PacmanPlayer> Players => players;

    private float _timeLeft;
    private bool _spawningDots;

    private void Awake()
    {
        Instance = this;
        _timeLeft = gameDuration;
        winnerBanner.SetActive(false);
        UpdateTimer();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void StartMinigame()
    {
        _timeLeft = gameDuration;
        IsPlaying = true;
    }

    private void Update()
    {
        if (!IsPlaying) return;

        _timeLeft = Mathf.Max(0f, _timeLeft - Time.deltaTime);
        UpdateTimer();

        CheckTouches();
        if (maze.DotsLeft == 0 && !_spawningDots) StartCoroutine(SpawnNewDots());
        if (_timeLeft <= 0f) StartCoroutine(EndGame());
    }

    private void CheckTouches()
    {
        foreach (PacmanPlayer hunter in players)
        {
            if (!hunter.IsPowered) continue;

            foreach (PacmanPlayer victim in players)
            {
                if (victim == hunter || !victim.CanBeCaught) continue;
                if (Vector2.Distance(hunter.transform.position, victim.transform.position) > touchDistance) continue;

                hunter.StealFrom(victim, dotsStolenPerTouch);
            }
        }
    }

    private IEnumerator SpawnNewDots()
    {
        _spawningDots = true;
        yield return new WaitForSeconds(newDotsDelay);

        maze.SpawnDots(players.Where(player => !player.IsDead).Select(player => player.NearestCell));
        _spawningDots = false;
    }

    private void UpdateTimer()
    {
        int seconds = Mathf.CeilToInt(_timeLeft);
        timerText.text = $"{seconds / 60}:{seconds % 60:00}";
        timerText.color = _timeLeft <= lowTime ? lowTimeColor : timerColor;
    }

    private IEnumerator EndGame()
    {
        IsPlaying = false;

        int bestScore = players.Max(player => player.Score);
        List<string> winners = players.Where(player => player.Score == bestScore).Select(player => DisplayName(player.name)).ToList();

        winnerText.text = winners.Count == 1 ? $"{winners[0]} wins!" : $"{string.Join(" & ", winners)} tie!";
        winnerBanner.SetActive(true);

        yield return new WaitForSeconds(resultsShowTime);

        MinigameSession.Finish(MinigameSession.RankByScore(players.ToDictionary(player => player.name, player => player.Score)));
    }

    private static string DisplayName(string playerName)
    {
        return playerName.EndsWith("Player") ? playerName.Substring(0, playerName.Length - "Player".Length) : playerName;
    }
}
