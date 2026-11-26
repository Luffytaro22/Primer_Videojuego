using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static float Level1CompletionTime { get; private set; }
    public static int PlayerDeaths { get; private set; }

    private PlayerHealth playerHealth;
    private Player player;
    private RobotsCounter robotsCounter;
    private LevelTimer levelTimer;
    private Vector3 playerSpawnPosition;
    private Quaternion playerSpawnRotation;
    private bool isTransitioning;

    public static void ResetRunStats()
    {
        Level1CompletionTime = 0f;
        PlayerDeaths = 0;
        LevelTimer.Reset();
    }

    private void Start()
    {
        Level1CompletionTime = 0f;

        playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("GameManager no encuentra un PlayerHealth para gestionar el fin de partida.", this);
        }
        else
        {
            playerHealth.Died += OnPlayerDied;
            player = playerHealth.GetComponent<Player>();
            if (player == null)
            {
                Debug.LogError("GameManager no encuentra un Player en el objeto de PlayerHealth.", this);
            }
            else
            {
                playerSpawnPosition = player.transform.position;
                playerSpawnRotation = player.transform.rotation;
            }
        }

        robotsCounter = FindAnyObjectByType<RobotsCounter>();
        if (robotsCounter == null)
        {
            Debug.LogError("GameManager no encuentra un RobotsCounter.", this);
        }
        else
        {
            robotsCounter.AllRobotsCollected += OnAllRobotsCollected;
            Robot[] robots = FindObjectsByType<Robot>();
            if (robots.Length == 0)
            {
                Debug.LogError("GameManager no encuentra robots para completar el nivel.", this);
            }
            else
            {
                robotsCounter.SetTargetCount(robots.Length);
            }
        }

        levelTimer = FindAnyObjectByType<LevelTimer>();
        if (levelTimer == null)
        {
            Debug.LogError("GameManager no encuentra un LevelTimer.", this);
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.Died -= OnPlayerDied;
        }

        if (robotsCounter != null)
        {
            robotsCounter.AllRobotsCollected -= OnAllRobotsCollected;
        }
    }

    private void OnPlayerDied()
    {
        HandlePlayerDeath();
    }

    public void HandlePlayerDeath()
    {
        if (isTransitioning)
        {
            return;
        }

        isTransitioning = true;
        PlayerDeaths++;
        if (player == null || playerHealth == null)
        {
            Debug.LogError("GameManager no puede respawnear al jugador porque falta Player o PlayerHealth.", this);
            isTransitioning = false;
            return;
        }

        player.Respawn(playerSpawnPosition, playerSpawnRotation);
        playerHealth.RestoreFullHealth();
        isTransitioning = false;
    }

    private void OnAllRobotsCollected()
    {
        if (isTransitioning)
        {
            return;
        }

        isTransitioning = true;
        if (levelTimer == null)
        {
            Level1CompletionTime = 0f;
        }
        else
        {
            Level1CompletionTime = levelTimer.Stop();
        }

        SceneManager.LoadScene("VictoryMenu");
    }
}
