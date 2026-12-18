// Het trofeeën-scherm: drie bekers en de lijst met alle badges.
using UnityEngine;
using UnityEngine.UI;

public class TrophyPanel : ModalPanel
{
    [SerializeField] CardMemoryAssets assets;
    [SerializeField] AudioManager audioManager;
    [SerializeField] Button closeButton;

    [Header("Bekers (3)")]
    [SerializeField] Image[] cupImages;
    [SerializeField] Text[] cupNames;
    [SerializeField] Text[] cupStatus;

    [Header("Badges (14)")]
    [SerializeField] Image[] badgeImages;
    [SerializeField] Text[] badgeTitles;
    [SerializeField] Text[] badgeDescriptions;

    void Awake() { ClickFallback.Listen(closeButton, Close); }

    public void Open(ProgressStore progress)
    {
        OpenPanel();
        audioManager.PlaySfx(Sfx.Flip);
        Refresh(progress);
    }

    void Refresh(ProgressStore progress)
    {
        for (int i = 0; i < cupImages.Length; i++)
        {
            int needed = BadgeCatalog.CupNeeded[i];
            bool has = progress.BadgeCount >= needed;
            cupImages[i].sprite = assets.Cup(i);
            cupImages[i].color = has ? Color.white : Palette.Locked;
            cupNames[i].text = BadgeCatalog.CupNames[i].ToUpper();
            cupNames[i].color = has ? Palette.Gold : Palette.Lilac;
            cupStatus[i].text = has ? "Unlocked!" : Mathf.Min(progress.BadgeCount, needed) + " / " + needed + " badges";
            cupStatus[i].color = has ? Palette.Green : Palette.Lilac;
        }
        for (int i = 0; i < badgeImages.Length && i < BadgeCatalog.All.Length; i++)
        {
            var info = BadgeCatalog.All[i];
            bool has = progress.HasBadge(info.Id);
            badgeImages[i].sprite = assets.BadgeSprite(info.Id);
            badgeImages[i].color = has ? Color.white : Palette.Locked;
            badgeTitles[i].text = info.Title;
            badgeTitles[i].color = has ? Palette.Gold : Palette.Lilac;
            badgeDescriptions[i].text = info.Description;
            badgeDescriptions[i].color = has ? Color.white : Palette.Lilac;
        }
    }
}
