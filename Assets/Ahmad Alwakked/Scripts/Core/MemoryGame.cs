// Card Memory - gemaakt door Ahmad Alwakked
// De spelregels: levels, kaarten omdraaien, punten, levens, tijd, badges, winnen en verliezen.
// De schermen zelf staan als objecten in de scene Memory; dit script laat ze alleen zien en werkt ze bij.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MemoryGame : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] CardMemoryAssets assets;

    [Header("Schermen en onderdelen (zie Hierarchy)")]
    [SerializeField] ScreenFlow screens;
    [SerializeField] AudioManager audioManager;
    [SerializeField] MainMenuController mainMenu;
    [SerializeField] StartScreen startScreen;
    [SerializeField] HudView hud;
    [SerializeField] BoardController board;
    [SerializeField] WorldController world;
    [SerializeField] BannerView banner;
    [SerializeField] ToastView toast;
    [SerializeField] SettingsPanel settingsPanel;
    [SerializeField] TrophyPanel trophyPanel;
    [SerializeField] WinPanel winPanel;
    [SerializeField] GameOverPanel gameOverPanel;
    [SerializeField] RectTransform playfield;   // schudt als je verliest

    ProgressStore progress;

    // ---------- spel-status ----------
    int level = 1, score, lives = LevelRules.MaxLives, combo, errors, pairsLeft, cardCount;
    float timeUsed;
    bool running, locked, dead;
    int lastTick = -1;
    readonly List<CardView> openCards = new List<CardView>();
    List<CharacterData> levelCharacters = new List<CharacterData>();
    Coroutine checkRoutine;

    // ---------- panelen (pauzeren het spel) ----------
    int openPanels;
    bool wasRunningBeforePanel;

    bool AnyModalOpen { get { return settingsPanel.IsOpen || trophyPanel.IsOpen || winPanel.IsOpen || gameOverPanel.IsOpen; } }
    int SecondsLeft { get { return Mathf.Max(0, Mathf.CeilToInt(LevelRules.TimeLimit(cardCount) - timeUsed)); } }

    // ================= OPSTARTEN =================
    void Awake()
    {
        PixelFont.KeepCrisp(assets.font);
        progress = new ProgressStore(assets.characters.Select(c => c.key).ToList());

        mainMenu.PlayRequested += ShowStartScreen;
        mainMenu.SettingsRequested += OpenSettings;
        startScreen.PlayClicked += BeginGame;

        hud.MusicClicked += audioManager.ToggleMusic;
        hud.SoundClicked += audioManager.ToggleSound;
        hud.TrophiesClicked += OpenTrophies;
        hud.SettingsClicked += OpenSettings;
        audioManager.SettingsChanged += RefreshAudioIcons;

        board.CardClicked += OnCardClicked;
        world.BadgeEarned += Award;
        world.LifeGained += OnLifeGained;

        settingsPanel.RestartRequested += StartLevel;
        settingsPanel.MainMenuRequested += GoToMainMenu;
        settingsPanel.ResetRequested += ResetProgress;
        foreach (ModalPanel panel in new ModalPanel[] { settingsPanel, trophyPanel })
        {
            panel.Opened += OnPanelOpened;
            panel.Closed += OnPanelClosed;
        }
        winPanel.NextLevelClicked += NextLevel;
        gameOverPanel.PlayAgainClicked += PlayAgain;
    }

    void Start()
    {
        hud.SetCollection(assets.characters, progress);
        hud.SetBadges(progress);
        RefreshAudioIcons();
        if (MainMenuController.SkipMenuOnLoad)
        {
            // het menu laadde deze scene via PLAY: ga meteen naar het startscherm
            MainMenuController.SkipMenuOnLoad = false;
            ShowStartScreen();
        }
        else ShowMainMenu();
    }

    // ================= SCHERMEN =================
    void ShowMainMenu()
    {
        audioManager.StopMusic();
        mainMenu.SetBestScore(progress.BestScore);
        screens.Show(GameScreen.MainMenu);
    }

    void ShowStartScreen()
    {
        screens.Show(GameScreen.Start);
        startScreen.Show(RandomCharacters(5));
    }

    // PLAY op het startscherm: fade naar het spel en begin bij level 1.
    void BeginGame()
    {
        audioManager.StartMusic();
        audioManager.PlaySfx(Sfx.Start);
        screens.Transition(GameScreen.Game, NewGame);
    }

    void GoToMainMenu()
    {
        StopRound();
        screens.Transition(GameScreen.MainMenu, ShowMainMenu);
    }

    void NewGame()
    {
        level = 1; score = 0; lives = LevelRules.MaxLives;
        StartLevel();
    }

    void PlayAgain()
    {
        NewGame();
        audioManager.StartMusic();
    }

    void NextLevel()
    {
        level++;
        StartLevel();
        audioManager.StartMusic();
    }

    // ================= LEVEL =================
    List<CharacterData> RandomCharacters(int count)
    {
        return assets.characters.OrderBy(_ => Random.value).Take(count).ToList();
    }

    void StopRound()
    {
        if (checkRoutine != null) StopCoroutine(checkRoutine);
        checkRoutine = null;
        running = false;
        locked = true;
    }

    void StartLevel()
    {
        StopRound();
        world.ClearRunner();
        cardCount = LevelRules.CardCount(level);
        combo = 0; errors = 0; timeUsed = 0; running = false; locked = false; dead = false; lastTick = -1;
        pairsLeft = cardCount / 2;
        openCards.Clear();

        levelCharacters = RandomCharacters(cardCount / 2);
        var deck = levelCharacters.Concat(levelCharacters).OrderBy(_ => Random.value).ToList();
        board.Build(deck, LevelRules.BackIndex(level));
        RefreshHud();
        banner.Show("LEVEL " + level, 13, Color.white);
    }

    void Update()
    {
        if (screens.Current != GameScreen.Game) return;
        world.Tick(Mathf.Min(.05f, Time.deltaTime), running && !dead, level, lives);
        if (!running || dead) return;
        timeUsed += Time.deltaTime;
        int left = SecondsLeft;
        if (left != lastTick)
        {
            lastTick = left;
            if (left <= 10 && left > 0) audioManager.PlaySfx(left <= 5 ? Sfx.TickFast : Sfx.Tick);
            RefreshHud();
        }
        if (left <= 0) { locked = true; GameOver(true); }
    }

    // ================= KLIKKEN =================
    void OnCardClicked(CardView card)
    {
        if (locked || dead || card.FaceUp || card.Matched || card.Busy || AnyModalOpen) return;
        running = true;
        card.FlipUp();
        audioManager.PlaySfx(Sfx.Flip);
        openCards.Add(card);
        if (openCards.Count < 2) return;
        locked = true;
        checkRoutine = StartCoroutine(CheckPair(openCards[0], openCards[1]));
    }

    IEnumerator CheckPair(CardView a, CardView b)
    {
        yield return new WaitForSeconds(0.4f);
        if (a.Data == b.Data) OnMatch(a, b);
        else yield return OnMismatch(a, b);
    }

    void OnMatch(CardView a, CardView b)
    {
        combo++;
        score += 100 * Mathf.Min(combo, 5);
        a.Matched = b.Matched = true;
        audioManager.PlaySfx(Sfx.Match);
        var attack = a.Data.RandomAttack();
        a.PlayAttack(attack);
        b.PlayAttack(attack);
        Award("pair");
        if (combo >= 3) Award("c3");
        if (combo >= 5) Award("c5");
        if (score >= 3000) Award("score");
        if (progress.AddCharacter(a.Data.key))
        {
            hud.SetCollection(assets.characters, progress);
            if (progress.CharacterCount >= 8) Award("col8");
            if (progress.CharacterCount >= assets.characters.Count) Award("col16");
        }
        pairsLeft--;
        openCards.Clear();
        locked = false;
        RefreshHud();
        if (combo >= 2) banner.Show("COMBO x" + combo + "!", 9, Palette.Gold);
        if (pairsLeft == 0) Win();
    }

    IEnumerator OnMismatch(CardView a, CardView b)
    {
        errors++; lives--; combo = 0; score = Mathf.Max(0, score - 10);
        audioManager.PlaySfx(Sfx.Miss);
        RefreshHud();
        a.Shake(); b.Shake();
        yield return new WaitForSeconds(0.45f);
        a.FlipDown(); b.FlipDown();
        yield return new WaitForSeconds(0.3f);
        openCards.Clear();
        locked = false;
        if (lives <= 0) GameOver(false);
    }

    // ================= WIN / VERLIES =================
    void Win()
    {
        running = false;
        audioManager.StopMusic();
        audioManager.PlayJingle(Sfx.Victory);
        int left = SecondsLeft, bonus = left * 5, scoreBefore = score;
        score += bonus;
        RefreshHud();
        if (errors == 0) Award("perf");
        if (left >= LevelRules.TimeLimit(cardCount) * .6f) Award("fast");
        if (lives == 1) Award("close");
        if (score >= 3000) Award("score");
        if (level + 1 >= 3) Award("l3");
        if (level + 1 >= 5) Award("l5");
        progress.SubmitScore(score);
        winPanel.Show(new WinResult
        {
            Level = level, Stars = errors == 0 ? 3 : errors <= 2 ? 2 : 1, SecondsLeft = left, Mistakes = errors,
            TimeBonus = bonus, ScoreBefore = scoreBefore, ScoreAfter = score, Found = levelCharacters,
        });
    }

    void GameOver(bool timeUp)
    {
        if (dead) return;
        dead = true; running = false; locked = true;
        audioManager.StopMusic();
        audioManager.PlayJingle(Sfx.Sad);
        progress.SubmitScore(score);
        StartCoroutine(UiAnimations.Shake(playfield, .45f));
        gameOverPanel.Show(timeUp, level, score);
    }

    // ================= PANELEN =================
    void OpenSettings()
    {
        if (AnyModalOpen) return;
        settingsPanel.Open(screens.Current == GameScreen.Game);
    }

    void OpenTrophies()
    {
        if (AnyModalOpen) return;
        trophyPanel.Open(progress);
    }

    // Terwijl een paneel open is, staat het spel stil.
    void OnPanelOpened()
    {
        if (openPanels == 0) wasRunningBeforePanel = running;
        openPanels++;
        running = false;
        mainMenu.InputEnabled = false;
    }

    void OnPanelClosed()
    {
        openPanels--;
        if (openPanels > 0) return;
        if (wasRunningBeforePanel && !dead && !winPanel.IsOpen) running = true;
        wasRunningBeforePanel = false;
        mainMenu.InputEnabled = true;
    }

    void ResetProgress()
    {
        progress.ResetAll();
        hud.SetCollection(assets.characters, progress);
        hud.SetBadges(progress);
        mainMenu.SetBestScore(0);
    }

    // ================= BADGES =================
    void Award(string id)
    {
        var info = BadgeCatalog.Find(id);
        if (info == null || !progress.AddBadge(id)) return;
        int count = progress.BadgeCount;
        toast.Enqueue(assets.BadgeSprite(id), "BADGE UNLOCKED!", info.Title, info.Description);
        for (int i = 0; i < BadgeCatalog.CupNeeded.Length; i++)
        {
            int needed = BadgeCatalog.CupNeeded[i];
            if (count - 1 < needed && count >= needed)
                toast.Enqueue(assets.Cup(i), "TROPHY!", BadgeCatalog.CupNames[i] + " Trophy", "You earned " + needed + " badges");
        }
        hud.SetBadges(progress);
    }

    // ================= HUD =================
    void OnLifeGained()
    {
        if (lives >= LevelRules.MaxLives) return;
        lives++;
        RefreshHud();
        hud.PopHeart(lives - 1);
    }

    void RefreshHud()
    {
        int left = SecondsLeft;
        hud.SetStats(level, left, left <= 10 && running, cardCount / 2 - pairsLeft, cardCount / 2, combo, score);
        hud.SetLives(lives);
    }

    void RefreshAudioIcons() { hud.SetAudioIcons(audioManager.MusicOn, audioManager.SoundOn); }
}
