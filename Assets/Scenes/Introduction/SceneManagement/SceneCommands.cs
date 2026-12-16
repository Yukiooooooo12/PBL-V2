using UnityEngine.SceneManagement;
using Yarn.Unity;

public class SceneCommands : UnityEngine.MonoBehaviour
{
    [YarnCommand("load_scene")]
    public static void loadScene(string sceneName) => SceneManager.LoadScene(sceneName);
}