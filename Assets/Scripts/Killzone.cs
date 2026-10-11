using UnityEngine;
using UnityEngine.SceneManagement;

public class Killzone : MonoBehaviour
{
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
            SceneManager.LoadScene("Scene1");
        }
    }
}
