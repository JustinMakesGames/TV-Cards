// Alle mappen en bestanden van Card Memory op één plek (editor-scripts).
public static class CardMemoryPaths
{
    public const string Root = "Assets/Ahmad Alwakked";
    public const string Art = Root + "/Art";
    public const string Cards = Art + "/Cards";
    public const string Characters = Art + "/Characters";
    public const string UiArt = Art + "/UI";
    public const string Icons = UiArt + "/Icons";
    public const string Badges = UiArt + "/Badges";
    public const string Frames = UiArt + "/Frames";
    public const string World = Art + "/World";
    public const string MenuArt = Art + "/MainMenu";
    public const string MenuBackground = MenuArt + "/Background";
    public const string Fonts = Root + "/Fonts";
    public const string Data = Root + "/Data";
    public const string Prefabs = Root + "/Prefabs";
    public const string Scripts = Root + "/Scripts";

    public const string FontFile = Fonts + "/CardMemoryPixel.ttf";
    public const string AssetsFile = Data + "/CardMemoryAssets.asset";
    public const string CharactersFile = Data + "/characters.txt";
    public const string WorldFile = Data + "/world.txt";
    public const string MenuTimingFile = MenuBackground + "/bg_timing.txt";

    public const string SceneFile = "Assets/Scenes/Memory.unity";

    // oude indeling (voor de migratie)
    public const string LegacyResources = Root + "/Resources";
    public const string LegacyArt = LegacyResources + "/CardMemory";
    public const string LegacyExtra = Root + "/Extra";
    public const string LegacyEditor = Root + "/Editor";
}
