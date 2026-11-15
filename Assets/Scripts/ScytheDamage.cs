using UnityEngine;

public class ScytheDamage : MonoBehaviour
{
    public float damage = 10;

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if(collision.CompareTag("Enemy 1"))
        {
            Debug.Log("Enemigo golpeado");
        }
  }
}
