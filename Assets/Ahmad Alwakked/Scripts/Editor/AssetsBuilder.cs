// Maakt en vult Data/CardMemoryAssets.asset: één bestand met verwijzingen naar alle plaatjes, het lettertype en de data.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class AssetsBuilder
{
    public static CardMemoryAssets CreateOrUpdate()
    {
        SetupFolders.Ensure(CardMemoryPaths.Data);
        var assets = AssetDatabase.LoadAssetAtPath<CardMemoryAssets>(CardMemoryPaths.AssetsFile);
        if (assets == null)
        {
            assets = ScriptableObject.CreateInstance<CardMemoryAssets>();
            AssetDatabase.CreateAsset(assets, CardMemoryPaths.AssetsFile);
        }

        assets.font = AssetDatabase.LoadAssetAtPath<Font>(CardMemoryPaths.FontFile);
        if (assets.font == null) Debug.LogWarning("Card Memory: lettertype ontbreekt: " + CardMemoryPaths.FontFile);

        assets.backs = LoadSprites(CardMemoryPaths.Cards + "/Backs");
        assets.turn0 = LoadSprites(CardMemoryPaths.Cards + "/Turn0");
        assets.turn1 = LoadSprites(CardMemoryPaths.Cards + "/Turn1");
        assets.characters = LoadCharacters();

        string icons = CardMemoryPaths.Icons;
        assets.heart = Load(icons, "heart"); assets.heartEmpty = Load(icons, "heart_empty");
        assets.runHeart = Load(icons, "runheart"); assets.runHeartGhost = Load(icons, "runheart_ghost");
        assets.star = Load(icons, "star"); assets.starOff = Load(icons, "star_off");
        assets.musicOn = Load(icons, "mus"); assets.musicOff = Load(icons, "mus_off");
        assets.soundOn = Load(icons, "snd"); assets.soundOff = Load(icons, "snd_off");
        assets.settings = Load(icons, "set"); assets.trophy = Load(icons, "tro");
        assets.cupBronze = Load(icons, "cup_bronze"); assets.cupSilver = Load(icons, "cup_silver"); assets.cupGold = Load(icons, "cup_gold");
        assets.badges = BadgeCatalog.All.Select(b => Load(CardMemoryPaths.Badges, "badge_" + b.Id)).ToArray();

        assets.sky = Load(CardMemoryPaths.World, "scene");
        assets.floorTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(CardMemoryPaths.World + "/floor.png");
        assets.worldData = AssetDatabase.LoadAssetAtPath<TextAsset>(CardMemoryPaths.WorldFile);

        assets.menuFrames = LoadSprites(CardMemoryPaths.MenuBackground, "bg_");
        assets.menuFrameSeconds = LoadFrameSeconds(assets.menuFrames.Length);
        assets.menuCard = Load(CardMemoryPaths.MenuArt, "menu_card");

        EditorUtility.SetDirty(assets);
        AssetDatabase.SaveAssets();
        Debug.Log("Card Memory: " + CardMemoryPaths.AssetsFile + " bijgewerkt (" + assets.characters.Count + " figuren, " + assets.menuFrames.Length + " menu-frames).");
        return assets;
    }

    static Sprite Load(string folder, string name)
    {
        string path = folder + "/" + name + ".png";
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (s == null) Debug.LogWarning("Card Memory: plaatje ontbreekt: " + path);
        return s;
    }

    // Alle png's in een map (alleen die map zelf), gesorteerd op naam.
    static Sprite[] LoadSprites(string folder, string prefix = "")
    {
        if (!Directory.Exists(folder)) return new Sprite[0];
        var files = Directory.GetFiles(folder, "*.png").Select(f => f.Replace('\\', '/')).ToList();
        files.Sort(StringComparer.Ordinal);
        return files.Where(f => Path.GetFileName(f).StartsWith(prefix, StringComparison.Ordinal))
                    .Select(f => AssetDatabase.LoadAssetAtPath<Sprite>(f))
                    .Where(s => s != null).ToArray();
    }

    // characters.txt: sleutel|Naam|aantal idle|aantal attack-plaatjes per aanval
    static List<CharacterData> LoadCharacters()
    {
        var list = new List<CharacterData>();
        var text = AssetDatabase.LoadAssetAtPath<TextAsset>(CardMemoryPaths.CharactersFile);
        if (text == null) { Debug.LogWarning("Card Memory: " + CardMemoryPaths.CharactersFile + " ontbreekt"); return list; }
        foreach (var line in text.text.Split('\n'))
        {
            var p = line.Trim().Split('|');
            if (p.Length < 2 || p[0].Length == 0) continue;
            var sprites = LoadSprites(CardMemoryPaths.Characters + "/" + p[0]);
            var data = new CharacterData
            {
                key = p[0],
                displayName = p[1],
                idle = sprites.Where(s => s.name.StartsWith("idle_", StringComparison.Ordinal)).ToArray(),
            };
            var attacks = new List<SpriteList>();
            for (int a = 0; a < 10; a++)
            {
                var frames = sprites.Where(s => Regex.IsMatch(s.name, "^attack" + a + "_")).ToArray();
                if (frames.Length > 0) attacks.Add(new SpriteList { frames = frames });
            }
            data.attacks = attacks.ToArray();
            if (data.idle.Length > 0) list.Add(data);
            else Debug.LogWarning("Card Memory: geen idle-plaatjes voor " + p[0]);
        }
        return list;
    }

    // bg_timing.txt: per frame de tijd in milliseconden
    static float[] LoadFrameSeconds(int frameCount)
    {
        var seconds = new float[frameCount];
        for (int i = 0; i < frameCount; i++) seconds[i] = 0.25f;
        var text = AssetDatabase.LoadAssetAtPath<TextAsset>(CardMemoryPaths.MenuTimingFile);
        if (text == null) return seconds;
        var lines = text.text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < frameCount && i < lines.Length; i++)
            if (float.TryParse(lines[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float ms)) seconds[i] = ms / 1000f;
        return seconds;
    }
}
