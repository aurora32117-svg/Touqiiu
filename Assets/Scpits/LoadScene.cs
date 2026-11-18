using UnityEngine;
using UnityEngine.SceneManagement; // 1. 引入场景管理命名空间

public class SceneLoader : MonoBehaviour
{
    // 通过方法名直接跳转（按场景名称）
    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // 通过方法名直接跳转（按 Build Settings 里的索引编号）
    public void LoadSceneByIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}