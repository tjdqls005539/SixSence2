using UnityEngine;

public class SaveSlotButton : MonoBehaviour
{
    public int slotIndex;                 // 0~5 슬롯 번호
    public SaveLoadManager saveLoadManager;

    public void OnClickSlot()
    {
        if (saveLoadManager != null)
            saveLoadManager.SaveData(slotIndex);
    }
}



