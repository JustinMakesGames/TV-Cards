// Regels per level: hoeveel kaarten, hoeveel kolommen en hoeveel tijd.
using UnityEngine;

public static class LevelRules
{
    static readonly int[] CardCounts = { 4, 6, 8, 12, 16 };

    public const int MaxLives = 5;

    public static int CardCount(int level) { return CardCounts[Mathf.Min(level, CardCounts.Length) - 1]; }

    public static int Columns(int cardCount)
    {
        switch (cardCount)
        {
            case 4: return 2;
            case 6: return 3;
            default: return 4;
        }
    }

    // Seconden die je hebt voor dit aantal kaarten.
    public static float TimeLimit(int cardCount) { return cardCount * 6 + 10; }

    // Vanaf level 3 krijgen de kaarten de gouden achterkant.
    public static int BackIndex(int level) { return level <= 2 ? 0 : 1; }

    // Het rennende hartje wordt moeilijker tot level 6.
    public static int HeartLevel(int level) { return Mathf.Min(level, 6); }

    public static string FormatTime(int seconds) { return (seconds / 60) + ":" + (seconds % 60).ToString("00"); }
}
