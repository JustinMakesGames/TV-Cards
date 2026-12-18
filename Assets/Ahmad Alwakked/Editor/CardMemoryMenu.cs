// Menu "Card Memory" bovenin Unity.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CardMemoryMenu
{
    const string ScenePath = "Assets/CardMemory/CardMemory.unity";
    const string MemoryScene = "Assets/Scenes/Memory.unity";

    const string Root = "Assets/Ahmad Alwakked";

    static string ArtFolder()
    {
        return AssetDatabase.IsValidFolder(Root + "/Resources/CardMemory") ? Root + "/Resources/CardMemory" : "Assets/Resources/CardMemory";
    }

    static void ReimportArt()
    {
        // plaatjes opnieuw inladen als scherpe pixel-sprites (en de grond leesbaar)
        AssetDatabase.ImportAsset(ArtFolder(), ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
    }

    // Zet alles van Card Memory (scripts, editor-scripts, plaatjes, lettertype, data) samen in Assets/Ahmad Alwakked.
    // Verplaatsen gaat via Unity zelf, dus alle koppelingen in de scene blijven werken.
    [MenuItem("Card Memory/Verplaats alles naar map Ahmad Alwakked")]
    public static void MoveAll()
    {
        if (!AssetDatabase.IsValidFolder(Root)) AssetDatabase.CreateFolder("Assets", "Ahmad Alwakked");
        if (!AssetDatabase.IsValidFolder(Root + "/Resources")) AssetDatabase.CreateFolder(Root, "Resources");
        MoveFolder("Assets/Resources/CardMemory", Root + "/Resources/CardMemory");
        MoveFolder("Assets/CardMemory/Scripts", Root + "/Scripts");
        MoveFolder("Assets/CardMemory/Editor", Root + "/Editor");
        if (AssetDatabase.IsValidFolder("Assets/CardMemory") && AssetDatabase.FindAssets("", new[] { "Assets/CardMemory" }).Length == 0)
            AssetDatabase.DeleteAsset("Assets/CardMemory");   // lege map die Card Memory zelf had gemaakt
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("Card Memory: alles staat nu in " + Root);
    }

    static void MoveFolder(string from, string to)
    {
        if (!AssetDatabase.IsValidFolder(from) || AssetDatabase.IsValidFolder(to)) return;
        string err = AssetDatabase.MoveAsset(from, to);
        if (!string.IsNullOrEmpty(err)) Debug.LogError("Card Memory: verplaatsen mislukt (" + from + "): " + err);
    }

    // Zet het hele Card Memory-scherm als echte objecten in de scene Memory, zodat je alles zelf kunt aanpassen.
    [MenuItem("Card Memory/Zet Canvas in scene (bewerkbaar)")]
    public static void BakeCanvas()
    {
        if (EditorApplication.isPlaying) { EditorUtility.DisplayDialog("Card Memory", "Stop eerst Play.", "OK"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(MemoryScene, OpenSceneMode.Single);
        var game = Object.FindFirstObjectByType<MemoryGame>();
        if (game == null) game = new GameObject("Card Memory").AddComponent<MemoryGame>();
        var old = GameObject.Find(MemoryGame.TemplateName);
        if (old != null) Object.DestroyImmediate(old);
        var c = game.BakeForEditing();
        Selection.activeGameObject = c;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Card Memory: Canvas staat nu in de scene. Pas aan wat je wilt en druk op Play.");
    }

    [MenuItem("Card Memory/Zet in scene Memory")]
    public static void AddToMemoryScene()
    {
        ReimportArt();
        if (!System.IO.File.Exists(MemoryScene)) { EditorUtility.DisplayDialog("Card Memory", "Scene niet gevonden: " + MemoryScene, "OK"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(MemoryScene, OpenSceneMode.Single);
        if (Object.FindFirstObjectByType<MemoryGame>() == null)
        {
            new GameObject("Card Memory").AddComponent<MemoryGame>();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        Debug.Log("Card Memory: staat nu in de scene Memory. Druk op Play!");
    }

    [MenuItem("Card Memory/Maak losse scene en open")]
    public static void CreateScene()
    {
        ReimportArt();
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cam.tag = "MainCamera";
        var c = cam.GetComponent<Camera>();
        c.orthographic = true;
        c.clearFlags = CameraClearFlags.SolidColor;
        c.backgroundColor = new Color(0.08f, 0.04f, 0.16f);
        cam.transform.position = new Vector3(0, 0, -10);
        new GameObject("Card Memory").AddComponent<MemoryGame>();
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.Refresh();
        Debug.Log("Card Memory: scene gemaakt in " + ScenePath + ". Druk op Play!");
    }

    [MenuItem("Card Memory/Plaatjes opnieuw inladen")]
    public static void Reimport() { ReimportArt(); Debug.Log("Card Memory: plaatjes opnieuw ingeladen."); }

    // Sluit losse (zwevende) Game-vensters. Zo'n extra venster pakt de muis af en
    // laat de game klein in de hoek tekenen. Het vaste Game-tabblad blijft staan.
    [MenuItem("Card Memory/Sluit extra Game-vensters")]
    public static void CloseExtraGameViews()
    {
        var gvType = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
        if (gvType == null) return;
        var views = Resources.FindObjectsOfTypeAll(gvType);
        int closed = 0; bool keptDocked = false;
        foreach (var o in views) { var w = o as EditorWindow; if (w != null && w.docked && !keptDocked) keptDocked = true; }
        foreach (var o in views)
        {
            var w = o as EditorWindow;
            if (w == null) continue;
            if (!w.docked && keptDocked) { w.Close(); closed++; }
        }
        Debug.Log("Card Memory: " + closed + " extra Game-venster(s) gesloten.");
    }
}
