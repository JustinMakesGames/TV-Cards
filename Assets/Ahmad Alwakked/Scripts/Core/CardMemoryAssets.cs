// Eén data-bestand (Data/CardMemoryAssets.asset) met verwijzingen naar alle plaatjes, het lettertype en de data.
// De editor-tool "Card Memory > Bestanden sorteren" vult dit bestand automatisch.
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardMemoryAssets", menuName = "Card Memory/Assets")]
public class CardMemoryAssets : ScriptableObject
{
    [Header("Lettertype")]
    public Font font;

    [Header("Kaarten")]
    public Sprite[] backs;     // achterkanten (0 = paars, 1 = goud)
    public Sprite[] turn0;     // omdraai-animatie voor achterkant 0
    public Sprite[] turn1;     // omdraai-animatie voor achterkant 1
    public List<CharacterData> characters = new List<CharacterData>();

    [Header("Pictogrammen")]
    public Sprite heart;
    public Sprite heartEmpty;
    public Sprite runHeart;
    public Sprite runHeartGhost;
    public Sprite star;
    public Sprite starOff;
    public Sprite musicOn;
    public Sprite musicOff;
    public Sprite soundOn;
    public Sprite soundOff;
    public Sprite settings;
    public Sprite trophy;
    public Sprite cupBronze;
    public Sprite cupSilver;
    public Sprite cupGold;

    [Header("Badges (zelfde volgorde als BadgeCatalog.All)")]
    public Sprite[] badges;

    [Header("Wereld")]
    public Sprite sky;
    public Texture2D floorTexture;   // moet 'Read/Write' aan hebben
    public TextAsset worldData;

    [Header("Hoofdmenu")]
    public Sprite[] menuFrames;           // frames van de bewegende achtergrond
    public float[] menuFrameSeconds;      // hoe lang elk frame blijft staan
    public Sprite menuCard;

    public Sprite[] TurnFrames(int backIndex) { return backIndex == 0 ? turn0 : turn1; }

    public Sprite Back(int backIndex, bool hover)
    {
        int i = hover ? 1 - backIndex : backIndex;
        return backs[Mathf.Clamp(i, 0, backs.Length - 1)];
    }

    public Sprite BadgeSprite(string id)
    {
        for (int i = 0; i < BadgeCatalog.All.Length && i < badges.Length; i++)
            if (BadgeCatalog.All[i].Id == id) return badges[i];
        return null;
    }

    public Sprite Cup(int index)
    {
        switch (index)
        {
            case 0: return cupBronze;
            case 1: return cupSilver;
            default: return cupGold;
        }
    }
}
