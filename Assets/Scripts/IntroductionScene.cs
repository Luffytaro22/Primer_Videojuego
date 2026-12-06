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

    private Label introductionLabel;
    private Coroutine introductionCoroutine;
    private bool isWaitingForFinalClick;
    private bool finalTextClicked;

    private void OnEnable()
    {
        introductionLabel = GetComponent<UIDocument>().rootVisualElement.Q<Label>("IntroductionLabel");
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
