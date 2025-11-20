using UnityEngine;

public class InGameOptionController : MonoBehaviour
{
    public GameObject OptionPanelInGame; // Inspector에서 연결
    private bool isPaused = false;       // 현재 일시정지 상태

    void Start()
    {
        if (OptionPanelInGame != null)
            OptionPanelInGame.SetActive(false); // 시작 시 비활성화
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused)
                ShowOptionPanel();
            else
                HideOptionPanel();
        }
    }

    public void ShowOptionPanel()
    {
        if (OptionPanelInGame != null)
        {
            OptionPanelInGame.SetActive(true);
            Time.timeScale = 0f;  // 게임 일시정지
            isPaused = true;
        }
    }

    public void HideOptionPanel()
    {
        if (OptionPanelInGame != null)
        {
            OptionPanelInGame.SetActive(false);
            Time.timeScale = 1f;  // 게임 재개
            isPaused = false;
        }
    }

    // OptionPanel 안에 "계속하기" 버튼용
    public void OnClickResume()
    {
        HideOptionPanel();
    }

    // OptionPanel 안에 "게임 종료" 버튼용
    public void OnClickQuit()
    {
        Time.timeScale = 1f; // 종료 전 반드시 timeScale 복구
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu"); // 예시
    }
}

