// Bouwt de hele scene Memory als echte objecten: Managers, Camera en Canvas met alle schermen.
// Alles wat de oude versie tijdens het spelen maakte, staat nu hier in de Hierarchy en kun je zelf aanpassen.
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UiFactory;

public static class SceneBuilder
{
    const string Prefix = "[Card Memory]";

    // Geeft false terug als je het opslaan van de huidige scene annuleert.
    public static bool Build(CardMemoryAssets assets)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
        var scene = OpenScene();
        RemoveOldObjects(scene);

        var sprites = UiSprites.Load();
        var ui = new UiFactory(assets.font, sprites);
        var prefabs = PrefabBuilder.BuildAll(assets, sprites, ui);

        var managers = new GameObject(Prefix + " Managers");
        var audio = BuildAudio(managers.transform);
        var context = new BuildContext { Assets = assets, Sprites = sprites, Ui = ui, Prefabs = prefabs, Audio = audio };

        BuildCamera();
        BuildEventSystem(managers.transform);
        var stage = BuildCanvas();

        var game = GameScreenBuilder.Build(context, stage);
        var start = MenuBuilder.BuildStartScreen(context, stage);
        var exit = MenuBuilder.BuildExitScreen(context, stage);
        var menu = MenuBuilder.BuildMainMenu(context, stage, exit);
        var panels = PanelBuilder.Build(context, stage);
        exit.transform.SetAsLastSibling();   // het TV-uit scherm ligt boven alles
        var fade = BuildFade(stage);

        var screens = new GameObject("ScreenFlow").AddComponent<ScreenFlow>();
        screens.transform.SetParent(managers.transform, false);
        SceneWiring.Ref(screens, "mainMenu", menu.gameObject);
        SceneWiring.Ref(screens, "startScreen", start.gameObject);
        SceneWiring.Ref(screens, "gameScreen", game.Root);
        SceneWiring.Ref(screens, "fade", fade);

        var manager = new GameObject("GameManager").AddComponent<MemoryGame>();
        manager.transform.SetParent(managers.transform, false);
        manager.transform.SetAsFirstSibling();
        SceneWiring.Ref(manager, "assets", assets);
        SceneWiring.Ref(manager, "screens", screens);
        SceneWiring.Ref(manager, "audioManager", audio);
        SceneWiring.Ref(manager, "mainMenu", menu);
        SceneWiring.Ref(manager, "startScreen", start);
        SceneWiring.Ref(manager, "hud", game.Hud);
        SceneWiring.Ref(manager, "board", game.Board);
        SceneWiring.Ref(manager, "world", game.World);
        SceneWiring.Ref(manager, "banner", game.Banner);
        SceneWiring.Ref(manager, "toast", panels.Toast);
        SceneWiring.Ref(manager, "settingsPanel", panels.Settings);
        SceneWiring.Ref(manager, "trophyPanel", panels.Trophy);
        SceneWiring.Ref(manager, "winPanel", panels.Win);
        SceneWiring.Ref(manager, "gameOverPanel", panels.GameOver);
        SceneWiring.Ref(manager, "playfield", game.Playfield);

        // het spel start in het hoofdmenu: alleen dat scherm staat aan
        game.Root.SetActive(false);
        start.gameObject.SetActive(false);
        menu.gameObject.SetActive(true);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, CardMemoryPaths.SceneFile);
        AddToBuildSettings();
        Debug.Log("Card Memory: scene " + CardMemoryPaths.SceneFile + " is opnieuw opgebouwd.");
        return true;
    }

    static Scene OpenScene()
    {
        if (System.IO.File.Exists(CardMemoryPaths.SceneFile))
            return EditorSceneManager.OpenScene(CardMemoryPaths.SceneFile, OpenSceneMode.Single);
        SetupFolders.Ensure("Assets/Scenes");
        return EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
    }

    // Haalt wat Card Memory eerder in de scene zette weg. Andere objecten van jou blijven staan.
    static void RemoveOldObjects(Scene scene)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            bool ours = root.name.StartsWith(Prefix) || root.name == "Card Memory" || root.name.StartsWith("Card Memory Canvas");
            if (ours) { Object.DestroyImmediate(root); continue; }
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
        }
        // er mag maar één EventSystem zijn (de onze, met het nieuwe Input System)
        foreach (var es in Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(es.gameObject);
    }

    static AudioManager BuildAudio(Transform managers)
    {
        var go = new GameObject("AudioManager", typeof(AudioSource), typeof(AudioSource));
        go.transform.SetParent(managers, false);
        var sources = go.GetComponents<AudioSource>();
        foreach (var s in sources) s.playOnAwake = false;
        var audio = go.AddComponent<AudioManager>();
        SceneWiring.Ref(audio, "sfxSource", sources[0]);
        SceneWiring.Ref(audio, "musicSource", sources[1]);
        return audio;
    }

    static void BuildEventSystem(Transform managers)
    {
        var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule), typeof(InputModuleSetup), typeof(ClickFallback));
        go.transform.SetParent(managers, false);
    }

    static void BuildCamera()
    {
        var cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject(Prefix + " Main Camera", typeof(Camera), typeof(AudioListener));
            go.tag = "MainCamera";
            go.transform.position = new Vector3(0, 0, -10);
            cam = go.GetComponent<Camera>();
        }
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Palette.Background;
        if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();
    }

    // Canvas van 1920x1080 met daarin het "Stage"-vlak waar alle schermen op staan.
    static RectTransform BuildCanvas()
    {
        var go = new GameObject(Prefix + " Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;   // het hele scherm van 1920x1080 past altijd

        var backdrop = Stretch(go.transform, "Backdrop").gameObject.AddComponent<Image>();
        backdrop.color = Palette.Background;
        backdrop.raycastTarget = false;
        return Centered(go.transform, "Stage", 1920, 1080);
    }

    static CanvasGroup BuildFade(Transform stage)
    {
        var transition = Stretch(stage, "Transition");
        var fade = Stretch(transition, "Fade");
        var image = fade.gameObject.AddComponent<Image>();
        image.color = Color.black;
        var group = fade.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        fade.gameObject.SetActive(false);
        return group;
    }

    static void AddToBuildSettings()
    {
        var scenes = EditorBuildSettings.scenes.ToList();
        int index = scenes.FindIndex(s => s.path == CardMemoryPaths.SceneFile);
        if (index < 0) scenes.Add(new EditorBuildSettingsScene(CardMemoryPaths.SceneFile, true));
        else scenes[index].enabled = true;
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
