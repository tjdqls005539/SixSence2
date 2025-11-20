using UnityEngine;
using TMPro;

public class LoadListUI : MonoBehaviour
{
    public TMP_Text[] loadSlotLabels; // 로드 패널 슬롯 텍스트 1~6 연결

    public void RefreshUI()
    {
        for (int i = 0; i < loadSlotLabels.Length; i++)
        {
            int slotIndex = i + 1;

            if (PlayerPrefs.HasKey("SaveSlot" + slotIndex))
            {
                string time = PlayerPrefs.GetString("SaveSlotTime" + slotIndex);
                loadSlotLabels[i].text = "슬롯 " + slotIndex + "\n저장시간: " + time;
            }
            else
            {
                loadSlotLabels[i].text = "슬롯 " + slotIndex + "\n(빈 슬롯)";
            }
        }
    }

    void OnEnable()
    {
        RefreshUI();
    }
}

