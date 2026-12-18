// De automatische inrichting van Card Memory in Unity.
// Na het importeren van de scripts draait dit één keer vanzelf:
//   1. bestanden sorteren   2. plaatjes goed importeren   3. Data/CardMemoryAssets.asset maken   4. scene Memory opbouwen.
// Daarna kun je alles ook zelf starten via het menu "Card Memory".
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class CardMemorySetup
{
    static string DoneKey { get { return "CardMemory.Setup.v2." + Application.dataPath; } }

    static CardMemorySetup()
    {
        EditorApplication.delayCall += AutoRun;
    }

    static void AutoRun()
    {
        if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
        bool done = EditorPrefs.GetBool(DoneKey, false)
            && File.Exists(CardMemoryPaths.AssetsFile)
            && !AssetDatabase.IsValidFolder(CardMemoryPaths.LegacyArt);
        if (!done) RunAll();
    }

    // ---------- menu ----------
    [MenuItem("Card Memory/Alles inrichten (sorteren + scene bouwen)")]
    public static void RunAll()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Card Memory: stop eerst Play.");
            return;
        }
        Debug.Log("Card Memory: inrichten gestart...");
        bool sorted = Step("bestanden sorteren", AssetMigrator.SortFiles);
        Step("plaatjes importeren", ReimportArt);
        CardMemoryAssets assets = null;
        Step("assets-bestand maken", () => { assets = AssetsBuilder.CreateOrUpdate(); });
        bool built = false;
        if (assets != null) Step("scene bouwen", () => { built = SceneBuilder.Build(assets); });
        if (built) EditorPrefs.SetBool(DoneKey, true);
        if (sorted && built) Step("oude scripts opruimen", AssetMigrator.RemoveLegacyScripts);
        Debug.Log(built ? "Card Memory: klaar! Open de scene Memory en druk op Play." : "Card Memory: niet alles is gelukt, lees de meldingen hierboven.");
    }

    [MenuItem("Card Memory/Bestanden sorteren")]
    public static void SortFilesMenu()
    {
        Step("bestanden sorteren", AssetMigrator.SortFiles);
        Step("plaatjes importeren", ReimportArt);
        Step("assets-bestand maken", () => AssetsBuilder.CreateOrUpdate());
    }

    [MenuItem("Card Memory/Scene opnieuw opbouwen")]
    public static void RebuildSceneMenu()
    {
        Step("assets-bestand maken", () => AssetsBuilder.CreateOrUpdate());
        var assets = AssetDatabase.LoadAssetAtPath<CardMemoryAssets>(CardMemoryPaths.AssetsFile);
        if (assets != null) Step("scene bouwen", () => { SceneBuilder.Build(assets); });
    }

    [MenuItem("Card Memory/Open Memory scene")]
    public static void OpenMemoryScene()
    {
        if (!File.Exists(CardMemoryPaths.SceneFile))
        {
            EditorUtility.DisplayDialog("Card Memory", "Scene niet gevonden: " + CardMemoryPaths.SceneFile + "\nKies eerst 'Scene opnieuw opbouwen'.", "OK");
            return;
        }
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(CardMemoryPaths.SceneFile, OpenSceneMode.Single);
    }

    // ---------- hulpjes ----------
    static void ReimportArt()
    {
        AssetDatabase.Refresh();
        AssetDatabase.ImportAsset(CardMemoryPaths.Art, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        AssetDatabase.ImportAsset(CardMemoryPaths.Fonts, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
    }

    // Voert één stap uit; een fout in één stap stopt de rest niet.
    static bool Step(string name, Action action)
    {
        try
        {
            action();
            Debug.Log("Card Memory: " + name + " - klaar");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError("Card Memory: " + name + " mislukt: " + e);
            return false;
        }
    }
}
