// Maakt mappen aan (ook als de map erboven nog niet bestaat).
using System.IO;
using UnityEditor;

public static class SetupFolders
{
    public static void Ensure(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string name = Path.GetFileName(path);
        Ensure(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}
