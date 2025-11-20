using UnityEngine;
using System;

public class SaveLoadManager : MonoBehaviour
{
    public GameObject SaveListPanel;       // 세이브 패널
    public GameObject LoadListPanel;       // 로드 패널
    public SaveListUI saveListUI;          // 세이브 슬롯 UI
    public LoadListUI loadListUI;          // 로드 슬롯 UI

    void Awake()
    {
        if (SaveListPanel != null) SaveListPanel.SetActive(false);
        if (LoadListPanel != null) LoadListPanel.SetActive(false);
    }

    // 슬롯 저장
    public void SaveData(int slotIndex)
    {
        string data = MoneyManager.Instance.totalMoney.ToString();
        PlayerPrefs.SetString("SaveSlot" + (slotIndex + 1), data);

        string saveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        PlayerPrefs.SetString("SaveSlotTime" + (slotIndex + 1), saveTime);

        PlayerPrefs.Save();
        Debug.Log("슬롯 " + (slotIndex + 1) + " 저장 완료: " + saveTime);

        if (saveListUI != null)
            saveListUI.RefreshUI();

        if (loadListUI != null)
            loadListUI.RefreshUI(); // 저장 즉시 로드리스트 갱신
    }

    // 슬롯 불러오기
    public void LoadData(int slotIndex)
    {
        int slotNum = slotIndex + 1;
        if (PlayerPrefs.HasKey("SaveSlot" + slotNum))
        {
            string data = PlayerPrefs.GetString("SaveSlot" + slotNum);
            string time = PlayerPrefs.GetString("SaveSlotTime" + slotNum);

            Debug.Log("슬롯 " + slotNum + " 불러오기 완료: 데이터=" + data + " / 시간=" + time);
            // 실제 게임 데이터 적용 코드는 여기 추가
        }
        else
        {
            Debug.Log("슬롯 " + slotNum + "에는 저장된 데이터가 없습니다.");
        }
    }

    // LoadListPanel 활성화
    public void ShowLoadListPanel()
    {
        if (LoadListPanel != null)
        {
            LoadListPanel.SetActive(true);
            if (loadListUI != null)
                loadListUI.RefreshUI();
        }
    }

    // LoadListPanel 비활성화
    public void HideLoadListPanel()
    {
        if (LoadListPanel != null)
            LoadListPanel.SetActive(false);
    }
}