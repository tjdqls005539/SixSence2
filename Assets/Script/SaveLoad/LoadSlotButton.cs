using UnityEngine;

public class LoadSlotButton : MonoBehaviour
{
    public int slotIndex;                 // 0~5 슬롯 번호
    public SaveLoadManager saveLoadManager;

    public void OnClickLoad()
    {
        if (saveLoadManager != null)
            saveLoadManager.LoadData(slotIndex);
    }
}


