using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class IntroductionScene : MonoBehaviour
{
    [SerializeField] private string[] introductionTexts;
    [SerializeField, Min(0f)] private float secondsPerCharacter = 0.04f;
    [SerializeField, Min(0f)] private float textDisplayDuration = 3f;
    [SerializeField, Min(0f)] private float secondsBetweenTexts = 1f;

    private VisualElement introductionLayer3;
    private VisualElement introductionLayer1;
    private Label introductionLabel;
    private Coroutine introductionCoroutine;
    private Coroutine layerAnimationCoroutine;
    private bool isWaitingForFinalClick;
    private bool finalTextClicked;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        introductionLayer3 = root.Q<VisualElement>("IntroductionLayer3");
        introductionLayer1 = root.Q<VisualElement>("IntroductionLayer1");
        introductionLabel = root.Q<Label>("IntroductionLabel");

        if (introductionLayer3 == null)
        {
            Debug.LogError("IntroductionScene no encuentra el layer IntroductionLayer3.", this);
        }

        if (introductionLayer1 == null)
        {
            Debug.LogError("IntroductionScene no encuentra el layer IntroductionLayer1.", this);
        }

        if (introductionLayer3 != null || introductionLayer1 != null)
        {
            layerAnimationCoroutine = StartCoroutine(AnimateBackgroundLayers());
        }

        if (introductionLabel == null)
        {
            Debug.LogError("IntroductionScene no encuentra el Label IntroductionLabel.", this);
            return;
        }

        introductionLabel.RegisterCallback<ClickEvent>(OnIntroductionLabelClicked);
        introductionLabel.text = string.Empty;
        if (introductionTexts == null || introductionTexts.Length == 0)
        {
            return;
        }

        introductionCoroutine = StartCoroutine(PlayIntroduction());
    }

    private void OnDisable()
    {
        if (layerAnimationCoroutine != null)
        {
            StopCoroutine(layerAnimationCoroutine);
            layerAnimationCoroutine = null;
        }

        if (introductionLabel != null)
        {
            introductionLabel.UnregisterCallback<ClickEvent>(OnIntroductionLabelClicked);
        }

        if (introductionCoroutine != null)
        {
            StopCoroutine(introductionCoroutine);
            introductionCoroutine = null;
        }

        isWaitingForFinalClick = false;
        finalTextClicked = false;
    }

    private IEnumerator AnimateBackgroundLayers()
    {
        const float layer3Period = 14f;
        const float layer1Period = 9f;
        float elapsed = 0f;

        if (introductionLayer3 != null)
        {
            introductionLayer3.style.scale = new Scale(new Vector2(1.03f, 1.03f));
        }

        if (introductionLayer1 != null)
        {
            introductionLayer1.style.scale = new Scale(new Vector2(1.03f, 1.03f));
        }

        while (true)
        {
            elapsed += Time.unscaledDeltaTime;

            if (introductionLayer3 != null)
            {
                float offset = 4f * Mathf.Sin(elapsed * Mathf.PI * 2f / layer3Period);
                introductionLayer3.style.top = new Length(offset, LengthUnit.Pixel);
            }

            if (introductionLayer1 != null)
            {
                float offset = 8f * Mathf.Sin(elapsed * Mathf.PI * 2f / layer1Period);
                introductionLayer1.style.top = new Length(offset, LengthUnit.Pixel);
            }

            yield return null;
        }
    }

    private IEnumerator PlayIntroduction()
    {
        for (int i = 0; i < introductionTexts.Length; i++)
        {
            yield return StartCoroutine(PlayerDialogueController.RevealMessage(
                introductionLabel,
                introductionTexts[i],
                secondsPerCharacter));

            if (i == introductionTexts.Length - 1)
            {
                finalTextClicked = false;
                isWaitingForFinalClick = true;
                yield return new WaitUntil(() => finalTextClicked);
                isWaitingForFinalClick = false;
                SceneManager.LoadScene("Level1");
                yield break;
            }

            yield return new WaitForSecondsRealtime(Mathf.Max(0f, textDisplayDuration));

            introductionLabel.text = string.Empty;
            yield return new WaitForSecondsRealtime(Mathf.Max(0f, secondsBetweenTexts));
        }

        introductionCoroutine = null;
    }

    private void OnIntroductionLabelClicked(ClickEvent clickEvent)
    {
        if (isWaitingForFinalClick)
        {
            finalTextClicked = true;
        }
    }
}
