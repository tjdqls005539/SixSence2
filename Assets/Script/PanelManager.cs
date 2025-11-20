using UnityEngine;

public class PanelManager : MonoBehaviour
{
    [Header("패널 목록 (OpeningPanel 포함)")]
    public GameObject[] panels;

    [Header("시작 시 활성화할 패널")]
    public GameObject openingPanel;

    void Start()
    {
        DisableAllPanels();
        EnableOpeningPanel();
    }

    private void DisableAllPanels()
    {
        foreach (GameObject panel in panels)
        {
            if (panel != null)
                panel.SetActive(false);
        }
    }

    private void EnableOpeningPanel()
    {
        if (openingPanel != null)
            openingPanel.SetActive(true);
    }
}
