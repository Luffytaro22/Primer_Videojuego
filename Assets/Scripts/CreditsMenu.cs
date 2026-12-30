using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class CreditsMenu : MonoBehaviour
{
    private Button homeButton;

    private void OnEnable()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            Debug.LogError("CreditsMenu requiere un UIDocument.", this);
            return;
        }

        homeButton = uiDocument.rootVisualElement.Q<Button>("HomeButton");
        if (homeButton == null)
        {
            Debug.LogError("CreditsMenu no encuentra el Button 'HomeButton'.", this);
            return;
        }

        homeButton.clicked += ToMainMenu;
    }

    private void OnDisable()
    {
        if (homeButton != null)
        {
            homeButton.clicked -= ToMainMenu;
        }
    }

    private void ToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
