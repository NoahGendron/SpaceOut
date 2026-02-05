using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Loads a scene by name
    public void LoadScene(string sceneName)
    {
        // Make sure the scene is added to Build Settings
        SceneManager.LoadScene(sceneName);
    }

    // Loads a scene by build index
    public void LoadSceneByIndex(int index)
    {
        SceneManager.LoadScene(index);
    }

    // Quit the game
    public void QuitGame()
    {
        // Works in standalone build
        Application.Quit();

        // Helps during testing in the Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
