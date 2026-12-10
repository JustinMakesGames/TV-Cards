using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MinigameManager : MonoBehaviour
{
    [Header("Testing this minigame on its own")]
    [Tooltip("When you press Play directly in this scene, restart the minigame after it finishes.")]
    [SerializeField] private bool restartWhenTestFinished = true;
    [SerializeField] private float restartDelay = 3f;

    [Header("Explanation Screen")]
    [SerializeField] private MinigameExplanationScreen explanationScreen;

    [Header("Countdown")]
    [SerializeField] private MinigameCountdown countdown;

    private void OnEnable() => MinigameSession.Finished += OnMinigameFinished;
    private void OnDisable() => MinigameSession.Finished -= OnMinigameFinished;

    private void Start()
    {
        if (MinigameSession.IsStandalone)
            Debug.Log($"[{gameObject.scene.name}] Started on its own (test mode). Players use the Player/CPU settings from this scene.");

        PlayerOrCPUChecker[] minigamePlayers = FindObjectsByType<PlayerOrCPUChecker>(FindObjectsSortMode.None)
            .Where(checker => checker.gameObject.scene == gameObject.scene)
            .ToArray();

        MinigameSession.ApplyMainGamePlayerSettings(minigamePlayers.Select(checker => checker.transform));
        CharacterSelectionApplier.Apply(minigamePlayers.Select(checker => checker.transform));

        IMinigameStart minigame = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .Where(behaviour => behaviour.gameObject.scene == gameObject.scene)
            .OfType<IMinigameStart>()
            .FirstOrDefault();

        if (minigame == null)
        {
            Debug.LogWarning($"[{gameObject.scene.name}] No script with IMinigameStart was found in this scene, so the minigame can't start.");
            return;
        }

        System.Action begin = () => BeginWithCountdown(minigame);

        if (explanationScreen == null)
        {
            begin();
            return;
        }

        explanationScreen.Show(begin);
    }

    private void BeginWithCountdown(IMinigameStart minigame)
    {
        if (countdown == null)
        {
            minigame.StartMinigame();
            return;
        }

        countdown.Play(minigame.StartMinigame);
    }

    private void OnMinigameFinished(List<MinigameResult> results)
    {
        if (!MinigameSession.IsStandalone || !restartWhenTestFinished) return;

        StartCoroutine(RestartTest());
    }

    private IEnumerator RestartTest()
    {
        Debug.Log($"[{gameObject.scene.name}] Test finished, restarting in {restartDelay} seconds.");
        yield return new WaitForSeconds(restartDelay);

        MinigameSession.End();
        Scene scene = gameObject.scene;
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(scene.buildIndex);
#endif
    }
}
