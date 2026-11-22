using UnityEngine;

public class Robot : MonoBehaviour
{
    private RobotsCounter robotsCounter;
    private bool hasBeenCounted;

    private void Start()
    {
        robotsCounter = FindAnyObjectByType<RobotsCounter>();
        if (robotsCounter == null)
        {
            Debug.LogError("Robot no encuentra un RobotsCounter para registrar su destrucción.", this);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasBeenCounted && CompareTag("Robot") && collision.gameObject.CompareTag("Player"))
        {
            hasBeenCounted = true;
            Destroy(gameObject);
            robotsCounter?.RegisterRobotDestroyed();
        }
    }
}
