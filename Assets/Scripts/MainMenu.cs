using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class MainMenu : MonoBehaviour
{
    private Button startGameButton;
    private VisualElement logoKanji;
    private VisualElement logoOrbita;
    private VisualElement logoMoon;
    private VisualElement logoHitoText;
    private VisualElement logoSpaceText;
    private VisualElement logoAstronaut;

    private void OnEnable()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        //Obtener los visual elements
        logoKanji = uiDocument.rootVisualElement.Q<VisualElement>("logo_kanji");
        logoOrbita = uiDocument.rootVisualElement.Q<VisualElement>("logo_orbita");
        logoMoon = uiDocument.rootVisualElement.Q<VisualElement>("logo_moon");
        logoHitoText = uiDocument.rootVisualElement.Q<VisualElement>("logo_hito_text");
        logoSpaceText = uiDocument.rootVisualElement.Q<VisualElement>("logo_space_text");
        logoAstronaut = uiDocument.rootVisualElement.Q<VisualElement>("logo_astronaut");

        //remover sus clases --hide
        /* logoKanji.RemoveFromClassList("logo--hide");
        logoOrbita.RemoveFromClassList("logo--hide"); */
        logoHitoText.RemoveFromClassList("logo_hito_text--hide");
        logoSpaceText.RemoveFromClassList("logo_space_text--hide");
        /* logoAstronaut.RemoveFromClassList("logo_astronaut--hide");
        logoMoon.RemoveFromClassList("logo--hide"); */
    }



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
