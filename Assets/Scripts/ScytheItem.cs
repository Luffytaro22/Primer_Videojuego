using UnityEngine;

public class ScytheItem : MonoBehaviour
{
    private bool collected;

  private void OnTriggerEnter2D(Collider2D collision)
  {
        if (collected)
        {
            return;
        }

        Player player = collision.GetComponentInParent<Player>();
        if (player == null || !player.CompareTag("Player"))
        {
            return;
        }

        collected = true;
        player.EnableScytheLayers();
        Destroy(gameObject);
  }
}
