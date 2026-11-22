using UnityEngine;

public class LevelTimer : MonoBehaviour
{
    private static float startTime;
    private static float elapsedTime;
    private static bool isRunning;
    private static bool hasStarted;

    private void Start()
    {
        StartTimerIfNeeded();
    }

    public static void Reset()
    {
        startTime = 0f;
        elapsedTime = 0f;
        isRunning = false;
        hasStarted = false;
    }

    private static void StartTimerIfNeeded()
    {
        if (hasStarted)
        {
            return;
        }

        startTime = Time.time;
        elapsedTime = 0f;
        isRunning = true;
        hasStarted = true;
    }

    public float Stop()
    {
        StartTimerIfNeeded();
        if (isRunning)
        {
            elapsedTime = Time.time - startTime;
            isRunning = false;
        }

        return elapsedTime;
    }
}
