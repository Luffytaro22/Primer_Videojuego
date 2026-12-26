using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class OptionsScene : MonoBehaviour
{
    private VisualElement goBackButton;
    void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            Debug.LogError("OptionsScene requiere un UIDocument.", this);
            return;
        }

        goBackButton = uiDocument.rootVisualElement.Q<VisualElement>("options-close");

        if (goBackButton == null)
        {
            Debug.LogError("OptionsScene requiere un VisualElement llamado 'options-close'.", this);
        }
        else
        {
            goBackButton.RegisterCallback<ClickEvent>(ToMainMenu);
        }
    }

    private void OnDestroy()
    {
        if (goBackButton != null)
        {
            goBackButton.UnregisterCallback<ClickEvent>(ToMainMenu);
        }
    }

    private void ToMainMenu(ClickEvent evt)
    {
        SceneManager.LoadScene("MainMenu");
    }
    
}
