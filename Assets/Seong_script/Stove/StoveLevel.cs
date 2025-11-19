using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StoveLevel : MonoBehaviour
{
    TextMeshProUGUI levelText;

    private int currentDisplayedLevel = -1;

    void Start()
    {
        if (levelText == null)
        {
            levelText = GetComponent<TextMeshProUGUI>();
        }
    }

    void Update()
    {
        if (StoveManager.Instance != null)
        {
            int stoveLevel = StoveManager.Instance._data._level;

            if (stoveLevel != currentDisplayedLevel)
            {
                levelText.text = "Lv : " + stoveLevel.ToString();
                currentDisplayedLevel = stoveLevel;
            }
        }
    }
}