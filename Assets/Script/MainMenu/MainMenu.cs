using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("카메라 오브젝트")]
    public GameObject mainCamera; 
    public GameObject optionCamera;
    public void OnStartButton()
    {
        SceneManager.LoadScene("GameScene");
    }
    public void OnContinueButton()
    {
        if (PlayerPrefs.HasKey("SavedScene"))
        {
            string sceneName = PlayerPrefs.GetString("SavedScene");
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.Log("저장된 게임이 없습니다!");
        }
    }
    public void OnSettingsButton()
    {
        mainCamera.SetActive(false);
        optionCamera.SetActive(true);
    }
    public void OnBackButton()
    {
        optionCamera.SetActive(false);
        mainCamera.SetActive(true);
    }
    public void OnExitButton()
    {
        Debug.Log("게임 종료");
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // 에디터에서만 종료 기능 작동
        #endif
    }
}

