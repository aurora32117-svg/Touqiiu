
using UnityEngine;

public class ExitGame : MonoBehaviour
{
    // 退出游戏
    public void QuitGame()
    {
        Debug.Log("退出游戏！");

        // 退出游戏程序
        Application.Quit();

#if UNITY_EDITOR
        // 如果是在 Unity 编辑器中运行，则停止播放
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
