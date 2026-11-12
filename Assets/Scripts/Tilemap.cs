using UnityEngine;

public class Tilemap : MonoBehaviour
{
  private void OnTriggerEnter2D(Collider2D collision)
  {
    if(collision.CompareTag("Enemy 1 projectile"))
        {
            Destroy(collision.gameObject);
        }
  }
}
