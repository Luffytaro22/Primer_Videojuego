using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class OptionsScene : MonoBehaviour
{
    private UnityEngine.UIElements.Button goBackButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        goBackButton = uiDocument.rootVisualElement.Q<UnityEngine.UIElements.Button>("options-close");

        goBackButton.clicked += ToMainMenu;
    }

    
    private void ToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    
}
