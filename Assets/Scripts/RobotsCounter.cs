using System;
using UnityEngine;

public class RobotsCounter : MonoBehaviour
{
    public int Count { get; private set; }

    public event Action<int> CountChanged;

    public void RegisterRobotDestroyed()
    {
        Count++;
        CountChanged?.Invoke(Count);
    }
}
