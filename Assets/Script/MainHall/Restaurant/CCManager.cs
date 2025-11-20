using UnityEngine;
using System.Collections.Generic;

public class CCManager : MonoBehaviour
{
    public static CCManager Instance;
    public List<CC> chairs;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public CC GetAvailableChair()
    {
        List<CC> availableChairs = new List<CC>();

        foreach (CC chair in chairs)
        {
            if (!chair.isReserved && !chair.isOccupied && !chair.hasDish)
            {
                availableChairs.Add(chair);
            }
        }

        if (availableChairs.Count > 0)
        {
            int randomIndex = Random.Range(0, availableChairs.Count);
            return availableChairs[randomIndex];
        }

        return null;
    }
}