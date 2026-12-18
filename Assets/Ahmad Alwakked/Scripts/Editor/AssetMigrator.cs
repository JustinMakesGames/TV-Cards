// Sorteert de bestanden van de oude indeling (Resources/CardMemory, Extra) naar de nieuwe mappen.
// Verplaatsen gaat met AssetDatabase.MoveAsset, zodat koppelingen en instellingen blijven bestaan.
// Bestaat het bestand op de nieuwe plek al (nieuwe versie), dan wordt het oude verwijderd.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class AssetMigrator
{
    // De bestanden die in de oude versie als losse stukjes script in Scripts/ en Editor/ stonden.
    static readonly string[] LegacyScripts =
    {
        "Scripts/CardView.cs", "Scripts/ClickFallback.cs", "Scripts/EditableMark.cs", "Scripts/HeartClick.cs",
        "Scripts/MemoryGame.cs", "Scripts/MemoryGame.Panels.cs", "Scripts/MemoryGame.World.cs", "Scripts/PixelLayer.cs",
        "Scripts/PixelText.cs", "Scripts/Synth.cs", "Editor/CardMemoryMenu.cs", "Editor/PixelSpriteImporter.cs",
    };

    public static void SortFiles()
    {
        CreateFolders();
        MoveLegacyArt();
        MoveFolderOrContents(CardMemoryPaths.LegacyExtra + "/Logo", CardMemoryPaths.Root + "/Logo");
        MoveFolderOrContents(CardMemoryPaths.LegacyExtra + "/Trailer", CardMemoryPaths.Root + "/Videos");
        MoveFolderOrContents(CardMemoryPaths.LegacyExtra + "/Web", CardMemoryPaths.Root + "/Web");
        DeleteEmptyFolders(CardMemoryPaths.LegacyArt, CardMemoryPaths.LegacyResources, CardMemoryPaths.LegacyExtra + "/Logo",
            CardMemoryPaths.LegacyExtra + "/Trailer", CardMemoryPaths.LegacyExtra + "/Web", CardMemoryPaths.LegacyExtra);
        AssetDatabase.SaveAssets();
    }

    // Ruimt de oude (lege) script-bestanden op. Doe dit als allerlaatste: het zorgt voor een nieuwe compilatie.
    public static void RemoveLegacyScripts()
    {
        foreach (var relative in LegacyScripts)
        {
            string path = CardMemoryPaths.Root + "/" + relative;
            if (!File.Exists(path)) continue;
            string first = File.ReadLines(path).FirstOrDefault() ?? "";
            if (!first.StartsWith("// Verplaatst")) continue;   // alleen onze lege stukjes, nooit jouw eigen code
            AssetDatabase.DeleteAsset(path);
        }
        DeleteEmptyFolders(CardMemoryPaths.LegacyEditor);
    }

    static void CreateFolders()
    {
        string[] folders =
        {
            CardMemoryPaths.Cards + "/Backs", CardMemoryPaths.Cards + "/Turn0", CardMemoryPaths.Cards + "/Turn1",
            CardMemoryPaths.Characters, CardMemoryPaths.Icons, CardMemoryPaths.Badges, CardMemoryPaths.Frames,
            CardMemoryPaths.World, CardMemoryPaths.MenuBackground, CardMemoryPaths.Fonts, CardMemoryPaths.Data,
        };
        foreach (var f in folders) SetupFolders.Ensure(f);
    }

    static void MoveLegacyArt()
    {
        string old = CardMemoryPaths.LegacyArt;
        if (!AssetDatabase.IsValidFolder(old)) return;

        MoveFiles(old + "/backs", CardMemoryPaths.Cards + "/Backs");
        MoveFiles(old + "/turn0", CardMemoryPaths.Cards + "/Turn0");
        MoveFiles(old + "/turn1", CardMemoryPaths.Cards + "/Turn1");

        if (Directory.Exists(old + "/chars"))
            foreach (var dir in Directory.GetDirectories(old + "/chars"))
            {
                string key = Path.GetFileName(dir);
                SetupFolders.Ensure(CardMemoryPaths.Characters + "/" + key);
                MoveFiles(Normalize(dir), CardMemoryPaths.Characters + "/" + key);
            }

        foreach (var file in FilesIn(old + "/ui"))
        {
            string name = Path.GetFileName(file);
            if (name.EndsWith(".ttf")) MoveFile(file, CardMemoryPaths.Fonts);
            else if (name.StartsWith("badge_")) MoveFile(file, CardMemoryPaths.Badges);
            else if (name.EndsWith(".png")) MoveFile(file, CardMemoryPaths.Icons);
        }

        foreach (var file in FilesIn(old + "/world"))
            MoveFile(file, file.EndsWith(".txt") ? CardMemoryPaths.Data : CardMemoryPaths.World);
        foreach (var file in FilesIn(old)) MoveFile(file, CardMemoryPaths.Data);   // characters.txt

        // lege oude submappen opruimen
        foreach (var dir in Directory.GetDirectories(old, "*", SearchOption.AllDirectories).OrderByDescending(d => d.Length))
            DeleteEmptyFolders(Normalize(dir));
    }

    // ---------- hulpjes ----------
    static string Normalize(string path) { return path.Replace('\\', '/'); }

    static string[] FilesIn(string folder)
    {
        if (!Directory.Exists(folder)) return new string[0];
        return Directory.GetFiles(folder).Where(f => !f.EndsWith(".meta")).Select(Normalize).ToArray();
    }

    static void MoveFiles(string fromFolder, string toFolder)
    {
        foreach (var file in FilesIn(fromFolder)) MoveFile(file, toFolder);
    }

    static void MoveFile(string source, string toFolder)
    {
        string target = toFolder + "/" + Path.GetFileName(source);
        if (File.Exists(target)) { AssetDatabase.DeleteAsset(source); return; }   // nieuwe versie bestaat al
        string error = AssetDatabase.MoveAsset(source, target);
        if (!string.IsNullOrEmpty(error)) Debug.LogWarning("Card Memory: verplaatsen mislukt (" + source + "): " + error);
    }

    // Hele map verplaatsen als de doelmap nog niet bestaat, anders bestand voor bestand.
    static void MoveFolderOrContents(string from, string to)
    {
        if (!AssetDatabase.IsValidFolder(from)) return;
        if (!AssetDatabase.IsValidFolder(to))
        {
            SetupFolders.Ensure(Path.GetDirectoryName(to).Replace('\\', '/'));
            string error = AssetDatabase.MoveAsset(from, to);
            if (!string.IsNullOrEmpty(error)) Debug.LogWarning("Card Memory: verplaatsen mislukt (" + from + "): " + error);
            return;
        }
        MoveFiles(from, to);
    }

    static void DeleteEmptyFolders(params string[] folders)
    {
        foreach (var folder in folders)
        {
            if (!AssetDatabase.IsValidFolder(folder)) continue;
            bool empty = !Directory.GetFileSystemEntries(folder).Any(e => !e.EndsWith(".meta"));
            if (empty) AssetDatabase.DeleteAsset(folder);
        }
    }
}
