// Bewaart de voortgang van de speler (gevonden figuren, badges, beste score) in PlayerPrefs.
using System;
using System.Collections.Generic;
using UnityEngine;

public class ProgressStore
{
    const string CharactersKey = "pxmem_got";
    const string BadgesKey = "pxmem_badges";
    const string BestKey = "pxmem_best";

    readonly HashSet<string> characters = new HashSet<string>();
    readonly HashSet<string> badges = new HashSet<string>();

    public int BestScore { get; private set; }
    public int CharacterCount { get { return characters.Count; } }
    public int BadgeCount { get { return badges.Count; } }

    // validKeys: alleen figuren die echt in het spel zitten tellen mee.
    public ProgressStore(ICollection<string> validKeys)
    {
        foreach (var k in Split(PlayerPrefs.GetString(CharactersKey, "")))
            if (validKeys.Contains(k)) characters.Add(k);
        foreach (var k in Split(PlayerPrefs.GetString(BadgesKey, ""))) badges.Add(k);
        BestScore = PlayerPrefs.GetInt(BestKey, 0);
    }

    static string[] Split(string text) { return text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries); }

    public bool HasCharacter(string key) { return characters.Contains(key); }
    public bool HasBadge(string id) { return badges.Contains(id); }

    // true als de figuur nieuw was
    public bool AddCharacter(string key)
    {
        if (!characters.Add(key)) return false;
        PlayerPrefs.SetString(CharactersKey, string.Join(",", characters));
        PlayerPrefs.Save();
        return true;
    }

    // true als de badge nieuw was
    public bool AddBadge(string id)
    {
        if (!badges.Add(id)) return false;
        PlayerPrefs.SetString(BadgesKey, string.Join(",", badges));
        PlayerPrefs.Save();
        return true;
    }

    public void SubmitScore(int score)
    {
        if (score <= BestScore) return;
        BestScore = score;
        PlayerPrefs.SetInt(BestKey, score);
        PlayerPrefs.Save();
    }

    public void ResetAll()
    {
        characters.Clear();
        badges.Clear();
        BestScore = 0;
        PlayerPrefs.DeleteKey(CharactersKey);
        PlayerPrefs.DeleteKey(BadgesKey);
        PlayerPrefs.DeleteKey(BestKey);
        PlayerPrefs.Save();
    }
}
