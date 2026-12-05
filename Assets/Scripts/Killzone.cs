using UnityEngine;

public class Killzone : MonoBehaviour
{
    private GameManager gameManager;

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager == null)
        {
            Debug.LogError("Killzone no encuentra un GameManager para registrar la muerte.", this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ReiniciarSiEsJugador(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ReiniciarSiEsJugador(collision.gameObject);
    }

    private void ReiniciarSiEsJugador(GameObject other)
    {
        if (other.CompareTag("Player"))
        {
            AudioController audioController = other.GetComponentInParent<AudioController>();
            if (audioController == null)
            {
                Debug.LogError("Killzone no encuentra un AudioController para reproducir el sonido de derrota.", other);
            }
            else
            {
                audioController.PlayDefeat();
            }

            gameManager?.HandlePlayerDeath();
        }
    }
}
