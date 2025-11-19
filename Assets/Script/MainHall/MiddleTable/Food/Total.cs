using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class Total : MonoBehaviour
{
    TMP_Text moneyText;

    private void Start()
    {
        moneyText = this.GetComponent<TMP_Text>();
    }
    // Update is called once per frame
    void Update()
    {
        UpdateUI();
    }
    private void UpdateUI()
    {
        if (moneyText != null)
            moneyText.text = $"누적 매출: {MoneyManager.Instance.totalMoney}원";
    }
}
