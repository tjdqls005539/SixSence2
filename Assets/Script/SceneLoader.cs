using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // 버튼 클릭 시 MainMenu 씬으로 이동
    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // 씬 전환 전 반드시 게임 재개
        SceneManager.LoadScene("MainMenu"); // 씬 이름 정확히 입력
    }

    // 씬 이름을 외부에서 설정 가능하게 만들 수도 있음
    public void LoadSceneByName(string sceneName)
    {
        Time.timeScale = 1f; // 게임 재개
        SceneManager.LoadScene(sceneName);
    }
}

