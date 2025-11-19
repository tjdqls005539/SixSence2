using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct StoveData
{
    public int _level;
    public float _burnTime;
    public float _foodTime;
}
public class StoveManager : MonoBehaviour
{
    public static StoveManager Instance;
    public StoveData _data;
    private List<Stove> allStovesInScene;
    
    public int _maxLev = 3;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (_data._level == 0)
        {
            _data._level = 1;
            _data._burnTime = 0f;
            _data._foodTime = 0f;
        }

        FindAndRegisterAllStoves();
    }

    private void FindAndRegisterAllStoves()
    {
        allStovesInScene = new List<Stove>(FindObjectsOfType<Stove>());
    }

    public void UpgradeAllStoves()
    {
        if (_data._level >= _maxLev)
        {
            Debug.Log("최대 레벨입니다.");
            return;
        }

        if (MoneyManager.Instance.totalMoney < 500)
        {
            Debug.Log("돈이 부족합니다.");
            return;
        }

        MoneyManager.Instance.totalMoney -= 500;

        _data._level += 1;
        _data._burnTime += 2; 
        _data._foodTime += 2;

        //foreach (Stove stove in allStovesInScene)
        //{
        //    stove.UpgradeStove();
        //}
    }
    public Stove GetReferenceStove()
    {
        if (allStovesInScene != null && allStovesInScene.Count > 0)
        {
            return allStovesInScene[0];
        }
        return null;
    }
}