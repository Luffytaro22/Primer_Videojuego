using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class VictoryMenu : MonoBehaviour
{
    private UIDocument uiDocument;
    private Label deathsLabel;
    private Label timeLabel;
    private Button buttonMainMenu;

    private void Start()
    {
        uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            Debug.LogError("VictoryMenu requiere un UIDocument.", this);
            return;
        }

        deathsLabel = uiDocument.rootVisualElement.Q<Label>("deathStats");
        timeLabel = uiDocument.rootVisualElement.Q<Label>("timeStats");
        buttonMainMenu = uiDocument.rootVisualElement.Q<Button>("buttonMainMenu");
        if (deathsLabel == null)
        {
            Debug.LogError("VictoryMenu no encuentra el Label deathStats.", this);
        }

        if (timeLabel == null)
        {
            Debug.LogError("VictoryMenu no encuentra el Label timeStats.", this);
        }

        DisplayDeaths();
        DisplayTime();
        buttonMainMenu.clicked += MainMenuUI;
    }

    private void DisplayDeaths()
    {
        if (deathsLabel != null)
        {
            deathsLabel.text = $"Deaths: {GameManager.PlayerDeaths}";
        }
    }

    private void DisplayTime()
    {
        if (timeLabel == null)
        {
            return;
        }

        int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(GameManager.Level1CompletionTime));
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timeLabel.text = $"Time: {minutes:00}:{seconds:00}";
    }

    private void MainMenuUI()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
