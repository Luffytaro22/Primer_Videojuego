using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class MainMenu : MonoBehaviour
{
    private Button startGameButton;
    private Button optionsButton;
    private Button creditsButton;
    private Button exitButton;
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

    }



    private void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        VisualElement root = uiDocument.rootVisualElement;
        startGameButton = root.Q<Button>("start-game_button");
        optionsButton = root.Q<Button>("options_button");
        creditsButton = root.Q<Button>("credits_button");
        exitButton = root.Q<Button>("exit_button");
        root.schedule.Execute(BeginLogoAnimations).ExecuteLater(100);

        if (startGameButton == null)
        {
            Debug.LogError("Could not find the start-game_button in the main menu UI.", this);
        }
        else
        {
            startGameButton.clicked += StartGame;
        }

        if (optionsButton == null)
        {
            Debug.LogError("Could not find the options_button in the main menu UI.", this);
        }
        else
        {
            optionsButton.clicked += OptionsScene;
        }

        if (creditsButton == null)
        {
            Debug.LogError("Could not find the credits_button in the main menu UI.", this);
        }
        else
        {
            creditsButton.clicked += CreditsScene;
        }

        if (exitButton == null)
        {
            Debug.LogError("Could not find the exit_button in the main menu UI.", this);
        }
        else
        {
            exitButton.clicked += ExitGame;
        }
    }

    private void BeginLogoAnimations()
    {
        float containerHeight = logoHitoText.parent.resolvedStyle.height;

        logoKanji.style.opacity = 0;
        logoOrbita.style.opacity = 0;
        logoOrbita.style.scale = new Scale(new Vector2(1.2f, 1.2f));
        logoMoon.style.opacity = 0;
        logoSpaceText.style.top = new Length(-containerHeight * 0.3f, LengthUnit.Pixel);
        logoAstronaut.style.top = new Length(containerHeight * 1.1f, LengthUnit.Pixel);
        logoHitoText.style.top = new Length(containerHeight * 1.1f, LengthUnit.Pixel);

        logoKanji.RemoveFromClassList("logo--hide");
        logoOrbita.RemoveFromClassList("logo--hide");
        logoHitoText.RemoveFromClassList("logo_hito_text--hide");
        logoSpaceText.RemoveFromClassList("logo_space_text--hide");
        logoAstronaut.RemoveFromClassList("logo_astronaut--hide");
        logoMoon.RemoveFromClassList("logo--hide");

        StartCoroutine(AnimateOpacity(logoKanji, 0f, 0.5f));
        StartCoroutine(AnimateOrbita());
        StartCoroutine(AnimateTop(logoSpaceText, 0.3f, 2f, 341f, true));
        StartCoroutine(AnimateTop(logoHitoText, 0.6f, 2f, 523f, true));
        StartCoroutine(AnimateAstronaut());
        StartCoroutine(AnimateOpacity(logoMoon, 2.4f, 0.5f));
    }

    private IEnumerator AnimateAstronaut()
    {
        const float restingTop = 454f;
        yield return AnimateTop(logoAstronaut, 1.2f, 1f, restingTop, false);

        const float amplitude = 10f;
        const float period = 3f;
        float elapsed = 0f;

        while (true)
        {
            elapsed += Time.unscaledDeltaTime;
            float offset = (1f - Mathf.Cos(elapsed * 2f * Mathf.PI / period)) * 0.5f * amplitude;
            logoAstronaut.style.top = new Length(restingTop + offset, LengthUnit.Pixel);
            yield return null;
        }
    }

    private IEnumerator AnimateOpacity(VisualElement element, float delay, float duration)
    {
        yield return new WaitForSecondsRealtime(delay);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed = Mathf.Min(elapsed + Time.unscaledDeltaTime, duration);
            element.style.opacity = elapsed / duration;
            yield return null;
        }
    }

    private IEnumerator AnimateOrbita()
    {
        yield return new WaitForSecondsRealtime(0.3f);

        float elapsed = 0f;
        while (elapsed < 0.5f)
        {
            elapsed = Mathf.Min(elapsed + Time.unscaledDeltaTime, 0.5f);
            float progress = Mathf.SmoothStep(0f, 1f, elapsed / 0.5f);
            logoOrbita.style.opacity = progress;
            logoOrbita.style.scale = new Scale(Vector2.Lerp(new Vector2(1.2f, 1.2f), Vector2.one, progress));
            yield return null;
        }
    }

    private IEnumerator AnimateTop(VisualElement element, float delay, float duration, float target, bool easeOut)
    {
        yield return new WaitForSecondsRealtime(delay);

        float start = element.resolvedStyle.top;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed = Mathf.Min(elapsed + Time.unscaledDeltaTime, duration);
            float progress = elapsed / duration;
            if (easeOut)
            {
                progress = 1f - (1f - progress) * (1f - progress);
            }

            element.style.top = new Length(Mathf.Lerp(start, target, progress), LengthUnit.Pixel);
            yield return null;
        }
    }



    private void OnDestroy()
    {
        if (startGameButton != null)
        {
            startGameButton.clicked -= StartGame;
        }

        if (optionsButton != null)
        {
            optionsButton.clicked -= OptionsScene;
        }

        if (creditsButton != null)
        {
            creditsButton.clicked -= CreditsScene;
        }

        if (exitButton != null)
        {
            exitButton.clicked -= ExitGame;
        }
    }

    private void StartGame()
    {
        GameManager.ResetRunStats();
        SceneManager.LoadScene("Level1");
    }

    private void OptionsScene()
    {
        SceneManager.LoadScene("Options");
    }

    private void CreditsScene()
    {
        SceneManager.LoadScene("Credits");
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
