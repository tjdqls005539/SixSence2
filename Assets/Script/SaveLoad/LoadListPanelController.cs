using UnityEngine;

public class LoadPanelController : MonoBehaviour
{
    public GameObject LoadListPanel; // Inspector에서 연결

    // LoadPanel 활성화
    public void ShowLoadPanel()
    {
        if (LoadListPanel != null)
            LoadListPanel.SetActive(true);
    }

    // LoadPanel 비활성화
    public void HideLoadPanel()
    {
        if (LoadListPanel != null)
            LoadListPanel.SetActive(false);
    }
}


