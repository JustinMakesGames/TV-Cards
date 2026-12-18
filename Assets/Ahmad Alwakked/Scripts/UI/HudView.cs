// De bovenbalk en de linkerkolom: level, tijd, levens, score, collectie en badges.
// Dit script toont alleen; MemoryGame bepaalt wat er getoond wordt.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HudView : MonoBehaviour
{
    [SerializeField] CardMemoryAssets assets;

    [Header("Bovenbalk")]
    [SerializeField] Text levelText;
    [SerializeField] Text timeText;
    [SerializeField] Text pairsText;
    [SerializeField] Text comboText;
    [SerializeField] Text scoreText;
    [SerializeField] Image[] hearts;
    [SerializeField] Button musicButton;
    [SerializeField] Button soundButton;
    [SerializeField] Button trophyButton;
    [SerializeField] Button settingsButton;
    [SerializeField] Image musicIcon;
    [SerializeField] Image soundIcon;

    [Header("Linkerkolom")]
    [SerializeField] Text collectionText;
    [SerializeField] Image[] collectionImages;
    [SerializeField] Text badgeText;
    [SerializeField] Image[] badgeImages;
    [SerializeField] Button badgeStripButton;

    public event Action MusicClicked, SoundClicked, TrophiesClicked, SettingsClicked;

    void Awake()
    {
        ClickFallback.Listen(musicButton, () => MusicClicked?.Invoke());
        ClickFallback.Listen(soundButton, () => SoundClicked?.Invoke());
        ClickFallback.Listen(trophyButton, () => TrophiesClicked?.Invoke());
        ClickFallback.Listen(settingsButton, () => SettingsClicked?.Invoke());
        ClickFallback.Listen(badgeStripButton, () => TrophiesClicked?.Invoke());
    }

    public void SetStats(int level, int secondsLeft, bool timeIsLow, int pairsFound, int pairsTotal, int combo, int score)
    {
        levelText.text = level.ToString();
        timeText.text = LevelRules.FormatTime(secondsLeft);
        timeText.color = timeIsLow ? Palette.Red : Color.white;
        pairsText.text = pairsFound + "/" + pairsTotal;
        comboText.text = "x" + Mathf.Max(1, combo);
        scoreText.text = score.ToString();
    }

    public void SetLives(int lives)
    {
        for (int i = 0; i < hearts.Length; i++) hearts[i].sprite = i < lives ? assets.heart : assets.heartEmpty;
    }

    // Het hartje op de plek van het n-de leven (voor de vliegende hartjes).
    public RectTransform HeartSlot(int index) { return hearts[Mathf.Clamp(index, 0, hearts.Length - 1)].rectTransform; }

    public void PopHeart(int index) { StartCoroutine(UiAnimations.Pop(HeartSlot(index))); }

    public void SetAudioIcons(bool musicOn, bool soundOn)
    {
        musicIcon.sprite = musicOn ? assets.musicOn : assets.musicOff;
        musicIcon.color = musicOn ? Color.white : new Color(1, 1, 1, .5f);
        soundIcon.sprite = soundOn ? assets.soundOn : assets.soundOff;
        soundIcon.color = soundOn ? Color.white : new Color(1, 1, 1, .5f);
    }

    // Gevonden figuren zijn gekleurd, de rest is donker.
    public void SetCollection(IList<CharacterData> characters, ProgressStore progress)
    {
        for (int i = 0; i < collectionImages.Length; i++)
        {
            bool exists = i < characters.Count;
            collectionImages[i].gameObject.SetActive(exists);
            if (!exists) continue;
            collectionImages[i].sprite = characters[i].idle[0];
            collectionImages[i].color = progress.HasCharacter(characters[i].key) ? Color.white : Palette.Unfound;
        }
        collectionText.text = progress.CharacterCount + "/" + characters.Count;
    }

    public void SetBadges(ProgressStore progress)
    {
        for (int i = 0; i < badgeImages.Length && i < BadgeCatalog.All.Length; i++)
        {
            string id = BadgeCatalog.All[i].Id;
            badgeImages[i].sprite = assets.BadgeSprite(id);
            badgeImages[i].color = progress.HasBadge(id) ? Color.white : Palette.Locked;
        }
        badgeText.text = progress.BadgeCount + "/" + BadgeCatalog.All.Length;
    }
}
