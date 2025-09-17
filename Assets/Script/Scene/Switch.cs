using UnityEngine;
using UnityEngine.SceneManagement;

public class Switch : MonoBehaviour
{
    // 載入指定場景
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene("classroom");
    }

    // 重新載入當前場景
}
