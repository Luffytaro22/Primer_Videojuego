using System;
using UnityEngine;

public class RobotsCounter : MonoBehaviour
{
    public int Count { get; private set; }

    public event Action<int> CountChanged;
    public event Action AllRobotsCollected;

    private int targetCount;
    private bool isInitialized;

    public void SetTargetCount(int totalRobots)
    {
        targetCount = Mathf.Max(0, totalRobots);
        isInitialized = true;
    }

    public void RegisterRobotCollected()
    {
        if (!isInitialized)
        {
            Debug.LogError("RobotsCounter debe inicializar el total de robots antes de registrar recolecciones.", this);
            return;
        }

        if (Count >= targetCount)
        {
            return;
        }

        Count++;
        CountChanged?.Invoke(Count);

        if (Count == targetCount)
        {
            AllRobotsCollected?.Invoke();
        }
    }
}
