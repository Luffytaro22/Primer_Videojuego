using UnityEngine;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class MainMenu : MonoBehaviour
{
    private Button startGameButton;

    private void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        startGameButton = uiDocument.rootVisualElement.Q<Button>("start-game_button");

        if (startGameButton == null)
        {
            Debug.LogError("Could not find the start-game_button in the main menu UI.", this);
            return;
        }

        startGameButton.clicked += StartGame;
    }

    private void OnDestroy()
    {
        if (startGameButton != null)
        {
            startGameButton.clicked -= StartGame;
        }
    }

    private void StartGame()
    {
        SceneManager.LoadScene("Level1");
    }
}
