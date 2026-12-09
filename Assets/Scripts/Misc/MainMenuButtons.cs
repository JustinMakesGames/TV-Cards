using UnityEngine;

public class MainMenuButtons : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneFader.LoadScene(sceneName);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
