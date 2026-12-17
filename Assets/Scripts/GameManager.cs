using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;

    [SerializeField] private BoolEvent startEvent;

    [SerializeField] private List<Transform> players;

    [SerializeField] private CameraEvent cameraEvent;
    [SerializeField] private TransformEvent randomMovementCardEvent;
    [SerializeField] private TransformEvent randomAttackCardEvent;

    [Header("Minigames")]
    [SerializeField] private string[] minigameScenes = { "MemoryMinigameScene" };
    [Tooltip("For testing: when filled in, the main game always plays this minigame scene instead of a random one. Leave empty for normal play.")]
    [SerializeField] private string testMinigameScene = "";
    [SerializeField] private int[] coinsPerPlacement = { 10, 5, 2, 0 };
    [SerializeField] private float fadeDuration = SceneFader.DefaultDuration;

    [Header("Turns")]
    [Tooltip("How many turns are played. A turn ends once every player has had a go and the minigame is played.")]
    [Min(1)]
    [SerializeField] private int maxTurns = 10;
    [Tooltip("Name of the DialogueHolder entry that asks if the players want to play again.")]
    [SerializeField] private string playAgainDialogue = "PlayAgain";

    [Header("Collectibles")]
    [Tooltip("Tops up coins and hearts on the board after every minigame. Found automatically if left empty.")]
    [SerializeField] private SpawnRandomCollectiblesOnGrid collectibleSpawner;

    private readonly List<string> _unplayedMinigames = new List<string>();
    private string _lastMinigame;

    private int _currentPlayer = -1;
    private int _currentTurn = 1;
    private bool _gameOver;
    private bool _restarting;
    private string _mainSceneName;

    public int CurrentTurn => _currentTurn;
    public int MaxTurns => maxTurns;

    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }

        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        _mainSceneName = SceneManager.GetActiveScene().name;
        startEvent?.Invoke(true);
    }

    public void SetPlayers(List<Transform> players)
    {
        this.players = players;
        SetAllPlayerPlacements();
        SetRandomCards();
        SetCoinsAndHearts();
        SpawnNewCollectibles();
        StartCoroutine(StartPlayerTurn());
    }

    public List<Transform> ReturnPlayers()
    {
        return players;
    }

    public Transform ReturnCurrentPlayer()
    {
        return players != null && _currentPlayer >= 0 && _currentPlayer < players.Count ? players[_currentPlayer] : null;
    }

    private void SetAllPlayerPlacements()
    {
        for (int i = 0; i < players.Count; i++)
        {
            GameObject[,] grid = GridHandler.Instance.ReturnGrid();
            Vector2Int position = Vector2Int.zero;

            if (players[i].TryGetComponent(out PlayerData playerData))
            {
                SetPlayerPlacement(grid, position, i, playerData);
            }

        }

        


    }

    private void SetCoinsAndHearts()
    {
        foreach (Transform player in players)
        {
            if (player.TryGetComponent(out PlayerData playerData))
            {
                playerData.ChangeCoinAmount(10);
                playerData.ChangeHeartPointsAmount(10);
            }

            PlayerMemoryScoreAmount memoryScore = player.GetComponentInChildren<PlayerMemoryScoreAmount>(true);
            if (memoryScore) memoryScore.ShowMemoryScore(false);
        }
    }

    private void SetRandomCards()
    {
        for (int i = 0; i < players.Count; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                randomMovementCardEvent?.Invoke(players[i]);
            }
        }
    }

    private void SetPlayerPlacement(GameObject[,] grid, Vector2Int position, int player, PlayerData playerData)
    {
        switch (player)
        {
            case 0:
                position = Vector2Int.zero;
                break;
            case 1:
                position = new Vector2Int(grid.GetLength(0) - 1, 0);
                break;
            case 2:
                position = new Vector2Int(0, grid.GetLength(1) - 1);
                break;
            case 3:
                position = new Vector2Int(grid.GetLength(0) - 1, grid.GetLength(1) - 1);
                break;

        }

        playerData.SetPosition(position);

    }

    // Call this to hand the turn to the next player. The coroutine always runs on the GameManager,
    // because the board (tiles, shop UI) gets hidden or replaced during the turn change, and Unity
    // stops coroutines on objects that get disabled or destroyed.
    public void NextTurn()
    {
        StartCoroutine(StartPlayerTurn());
    }

    public IEnumerator StartPlayerTurn()
    {
        if (_gameOver) yield break;

        bool roundFinished = _currentPlayer >= players.Count - 1;
        bool newTurnStarts = _currentPlayer < 0 || roundFinished;

        if (roundFinished)
        {
            if (TurnScreen.Instance) TurnScreen.Instance.Hide();
            if (minigameScenes.Length > 0 || !string.IsNullOrEmpty(testMinigameScene)) yield return PlayMinigame();

            if (_currentTurn >= maxTurns)
            {
                yield return EndGame();
                yield break;
            }

            _currentTurn++;
        }

        if (newTurnStarts && GridHandler.Instance) GridHandler.Instance.RandomizeShopTiles();

        if (_currentPlayer < 0 && TVTransition.Instance) yield return TVTransition.Instance.ZoomIntoTV();

        _currentPlayer = roundFinished ? 0 : _currentPlayer + 1;
        cameraEvent?.Invoke(CameraKind.GridCamera);
        if (TurnScreen.Instance) TurnScreen.Instance.Show(players[_currentPlayer]);

        if (newTurnStarts) yield return AnnounceTurn();

        yield return new WaitForSeconds(2);

        if (players[_currentPlayer].TryGetComponent(out PlayerTurnHandling playerTurnHandling))
        {
            playerTurnHandling.StartPlayerTurn();
        }
    }

    private IEnumerator AnnounceTurn()
    {
        if (TurnAnnouncement.Instance)
        {
            yield return TurnAnnouncement.Instance.Show(_currentTurn, maxTurns);
            yield break;
        }

        string message = _currentTurn >= maxTurns
            ? $"Final turn! Turn {_currentTurn} of {maxTurns}."
            : $"Turn {_currentTurn} of {maxTurns}!";

        yield return DialogueSystem.Instance.HandleSingularDialogue(message);
    }

    private IEnumerator EndGame()
    {
        _gameOver = true;
        cameraEvent?.Invoke(CameraKind.GridCamera);

        yield return new WaitForSeconds(1);
        yield return DialogueSystem.Instance.HandleSingularDialogue("That was the last turn. The game is over!");

        List<PlayerData> ranking = players
            .Select(player => player.GetComponent<PlayerData>())
            .Where(playerData => playerData != null)
            .OrderByDescending(playerData => playerData.HeartPoints)
            .ToList();

        if (ranking.Count > 0)
        {
            int mostHearts = ranking[0].HeartPoints;
            List<string> winners = ranking
                .Where(playerData => playerData.HeartPoints == mostHearts)
                .Select(playerData => playerData.playerName)
                .ToList();

            string message = winners.Count == 1
                ? $"{winners[0]} wins with {mostHearts} hearts!"
                : $"It's a tie! {string.Join(" & ", winners)} win with {mostHearts} hearts!";

            yield return DialogueSystem.Instance.HandleSingularDialogue(message);
        }

        if (DialogueHolder.Instance == null || DialogueHolder.Instance.ReturnDialogueBox(playAgainDialogue) == null)
        {
            Debug.LogWarning($"No dialogue entry named {playAgainDialogue} found on the DialogueHolder, so the play again question can't be shown.");
            yield break;
        }

        yield return DialogueSystem.Instance.HandleDialogue(playAgainDialogue);
    }

    public void PlayAgain()
    {
        if (_restarting) return;
        _restarting = true;

        string sceneName = string.IsNullOrEmpty(_mainSceneName) ? SceneManager.GetActiveScene().name : _mainSceneName;
        SceneFader.RestartGame(sceneName, fadeDuration);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator PlayMinigame()
    {
        string sceneName = string.IsNullOrEmpty(testMinigameScene)
            ? ChooseNextMinigame()
            : testMinigameScene;
        Scene mainScene = SceneManager.GetActiveScene();
        Transform[] mainPlayerHolder = PlayerHolder.ReturnPlayers();

        MinigameSession.Begin(players);

        yield return SceneFader.FadeToBlack(fadeDuration);

        List<GameObject> hiddenObjects = HideMainGame(mainScene);

        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        Scene minigameScene = SceneManager.GetSceneByName(sceneName);
        SceneManager.SetActiveScene(minigameScene);

        yield return SceneFader.FadeFromBlack(fadeDuration);

        yield return new WaitUntil(() => MinigameSession.IsFinished);

        List<MinigameResult> results = MinigameSession.Results;

        yield return SceneFader.FadeToBlack(fadeDuration);

        yield return SceneManager.UnloadSceneAsync(minigameScene);
        SceneManager.SetActiveScene(mainScene);

        foreach (GameObject hiddenObject in hiddenObjects)
        {
            if (hiddenObject) hiddenObject.SetActive(true);
        }

        PlayerHolder.SetPlayers(mainPlayerHolder);
        MinigameSession.End();
        CharacterSelectionApplier.ApplyDevices(players);

        cameraEvent?.Invoke(CameraKind.GridCamera);
        yield return SceneFader.FadeFromBlack(fadeDuration);

        yield return GiveMinigameRewards(results);

        SpawnNewCollectibles();
    }

    private string ChooseNextMinigame()
    {
        if (_unplayedMinigames.Count == 0) _unplayedMinigames.AddRange(minigameScenes);

        List<string> options = _unplayedMinigames.FindAll(scene => scene != _lastMinigame);
        if (options.Count == 0) options = _unplayedMinigames;

        string sceneName = options[Random.Range(0, options.Count)];
        _unplayedMinigames.Remove(sceneName);

        _lastMinigame = sceneName;
        return sceneName;
    }

    private void SpawnNewCollectibles()
    {
        if (collectibleSpawner == null)
        {
            collectibleSpawner = FindFirstObjectByType<SpawnRandomCollectiblesOnGrid>();
        }

        if (collectibleSpawner == null)
        {
            Debug.LogWarning("No SpawnRandomCollectiblesOnGrid found in the scene, so no new collectibles were spawned.");
            return;
        }

        collectibleSpawner.SpawnCollectibles();
    }

    private List<GameObject> HideMainGame(Scene mainScene)
    {
        List<GameObject> rootObjects = new List<GameObject>(mainScene.GetRootGameObjects());
        if (gameObject.scene != mainScene) rootObjects.AddRange(gameObject.scene.GetRootGameObjects());

        List<GameObject> hiddenObjects = new List<GameObject>();
        foreach (GameObject rootObject in rootObjects)
        {
            if (rootObject == transform.root.gameObject || !rootObject.activeSelf) continue;
            if (SceneFader.IsFader(rootObject)) continue;

            rootObject.SetActive(false);
            hiddenObjects.Add(rootObject);
        }

        return hiddenObjects;
    }

    private IEnumerator GiveMinigameRewards(List<MinigameResult> results)
    {
        yield return new WaitForSeconds(1);

        List<ResultsEntry> entries = new List<ResultsEntry>();

        foreach (MinigameResult result in results)
        {
            int coins = result.placement - 1 < coinsPerPlacement.Length ? coinsPerPlacement[result.placement - 1] : 0;

            Transform player = players.Find(p => p.name == result.playerName);
            if (player != null && player.TryGetComponent(out PlayerData playerData))
            {
                entries.Add(new ResultsEntry(playerData, result.placement, coins));
            }
            else
            {
                Debug.LogWarning($"No main game player found named {result.playerName}.");
            }
        }

        if (ResultsScreen.Instance)
        {
            yield return ResultsScreen.Instance.Show(entries);
            yield break;
        }

        Debug.LogWarning("No ResultsScreen found in the scene, so the coins were given without showing the results.");
        foreach (ResultsEntry entry in entries) entry.playerData.ChangeCoinAmount(entry.coins);
    }


}
