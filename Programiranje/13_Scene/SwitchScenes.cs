using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchScenes : MonoBehaviour
{
    

    public void SceneChanging(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
    public void SceneChanging(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
