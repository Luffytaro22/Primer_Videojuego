using UnityEngine;

public class Robot : MonoBehaviour
{
    private GameManager gameManager;

  private void Start()
  {
    gameManager = FindAnyObjectByType<GameManager>();
  }

  private void OnCollisionEnter2D(Collision2D collision)
    {
        if (CompareTag("Robot") && collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            gameManager.updateCounter();
        }
    }
}
