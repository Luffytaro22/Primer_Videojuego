using UnityEngine;

public class ScytheDamage : MonoBehaviour
{
    public float damage = 10;
    private Enemy1 enemy1;

  private void Start()
  {
    enemy1 = FindAnyObjectByType<Enemy1>();
  }
  private void OnTriggerEnter2D(Collider2D collision)
  {
    if(collision.CompareTag("Enemy 1"))
        {
            enemy1.ReduceHealth(damage);
            enemy1.GetAnimator().SetTrigger("isHit");
        }
  }
}
