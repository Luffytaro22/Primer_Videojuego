using UnityEngine;

public class ScytheDamage : MonoBehaviour
{
    public float damage = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy 1"))
        {
            return;
        }

        Enemy1 enemy = collision.GetComponentInParent<Enemy1>();
        if (enemy == null)
        {
            Debug.LogError("ScytheDamage encontró un objeto con tag Enemy 1 sin componente Enemy1.", collision);
            return;
        }

        enemy.ReduceHealth(damage);
    }
}
