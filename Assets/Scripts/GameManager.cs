using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    private const float PauseOverlayFadeDuration = 0.2f;
    private const float PauseOverlayPulsePeriod = 1.4f;
    private const float PauseOverlayMinimumOpacity = 0.65f;

    public static float Level1CompletionTime { get; private set; }
    public static int PlayerDeaths { get; private set; }
    public static bool IsPaused { get; private set; }

    private PlayerHealth playerHealth;
    private Player player;
    private RobotsCounter robotsCounter;
    private LevelTimer levelTimer;
    private VisualElement pauseContainer;
    private Coroutine pauseOverlayAnimation;
    private float pauseOverlayOpacity;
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

        UIDocument uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            Debug.LogError("GameManager requiere un UIDocument para mostrar la pausa.", this);
        }
        else
        {
            pauseContainer = uiDocument.rootVisualElement.Q<VisualElement>("PausedContainer");
            if (pauseContainer == null)
            {
                Debug.LogError("GameManager no encuentra el elemento 'PausedContainer'.", this);
            }
            else
            {
                pauseContainer.style.visibility = Visibility.Hidden;
                pauseContainer.style.opacity = 0f;
            }
        }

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

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.pKey.wasPressedThisFrame)
        {
            SetPaused(!IsPaused);
        }
    }

    private void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;

        if (pauseContainer != null)
        {
            if (pauseOverlayAnimation != null)
            {
                StopCoroutine(pauseOverlayAnimation);
            }

            pauseOverlayAnimation = paused
                ? StartCoroutine(AnimatePauseOverlay())
                : StartCoroutine(FadeOutPauseOverlay());
        }
    }

    private IEnumerator AnimatePauseOverlay()
    {
        pauseContainer.style.visibility = Visibility.Visible;

        float startingOpacity = pauseOverlayOpacity;
        float elapsed = 0f;
        while (elapsed < PauseOverlayFadeDuration)
        {
            elapsed = Mathf.Min(elapsed + Time.unscaledDeltaTime, PauseOverlayFadeDuration);
            SetPauseOverlayOpacity(Mathf.Lerp(startingOpacity, 1f, elapsed / PauseOverlayFadeDuration));
            yield return null;
        }

        float pulseElapsed = 0f;
        while (IsPaused)
        {
            pulseElapsed += Time.unscaledDeltaTime;
            float pulse = (Mathf.Sin(pulseElapsed * 2f * Mathf.PI / PauseOverlayPulsePeriod) + 1f) * 0.5f;
            SetPauseOverlayOpacity(Mathf.Lerp(PauseOverlayMinimumOpacity, 1f, pulse));
            yield return null;
        }
    }

    private IEnumerator FadeOutPauseOverlay()
    {
        float startingOpacity = pauseOverlayOpacity;
        float elapsed = 0f;
        while (elapsed < PauseOverlayFadeDuration)
        {
            elapsed = Mathf.Min(elapsed + Time.unscaledDeltaTime, PauseOverlayFadeDuration);
            SetPauseOverlayOpacity(Mathf.Lerp(startingOpacity, 0f, elapsed / PauseOverlayFadeDuration));
            yield return null;
        }

        SetPauseOverlayOpacity(0f);
        pauseContainer.style.visibility = Visibility.Hidden;
        pauseOverlayAnimation = null;
    }

    private void SetPauseOverlayOpacity(float opacity)
    {
        pauseOverlayOpacity = opacity;
        pauseContainer.style.opacity = opacity;
    }

    private void OnDestroy()
    {
        if (IsPaused)
        {
            IsPaused = false;
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }

        if (pauseOverlayAnimation != null)
        {
            StopCoroutine(pauseOverlayAnimation);
            pauseOverlayAnimation = null;
        }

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

    public void SetCheckpoint(Transform checkpointPlayer)
    {
        if (checkpointPlayer == null)
        {
            Debug.LogError("GameManager no puede guardar el checkpoint porque falta el Transform del jugador.", this);
            return;
        }

        playerSpawnPosition = checkpointPlayer.position;
        playerSpawnRotation = checkpointPlayer.rotation;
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
