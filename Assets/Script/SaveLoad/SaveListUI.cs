using UnityEngine;
using TMPro;

public class SaveListUI : MonoBehaviour
{
    public TMP_Text[] slotLabels; // 슬롯 내부의 텍스트 UI 1~6 연결

    public void RefreshUI()
    {
        for (int i = 0; i < slotLabels.Length; i++)
        {
            int slotIndex = i + 1; // UI에서는 1~6 표시

            if (PlayerPrefs.HasKey("SaveSlot" + slotIndex))
            {
                string time = PlayerPrefs.GetString("SaveSlotTime" + slotIndex);
                slotLabels[i].text = "슬롯 " + slotIndex + "\n저장시간: " + time;
            }
            else
            {
                slotLabels[i].text = "슬롯 " + slotIndex + "\n(빈 슬롯)";
            }
        }
    }

    void OnEnable()
    {
        RefreshUI(); // 패널 열 때 자동 업데이트
    }
}




