using System.Collections;
using UnityEngine;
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

    private void OnEnable()
    {
        introductionLabel = GetComponent<UIDocument>().rootVisualElement.Q<Label>("IntroductionLabel");
        if (introductionLabel == null)
        {
            Debug.LogError("IntroductionScene no encuentra el Label IntroductionLabel.", this);
            return;
        }

        introductionLabel.text = string.Empty;
        if (introductionTexts == null || introductionTexts.Length == 0)
        {
            return;
        }

        introductionCoroutine = StartCoroutine(PlayIntroduction());
    }

    private void OnDisable()
    {
        if (introductionCoroutine != null)
        {
            StopCoroutine(introductionCoroutine);
            introductionCoroutine = null;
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
            yield return new WaitForSecondsRealtime(Mathf.Max(0f, textDisplayDuration));

            introductionLabel.text = string.Empty;
            if (i < introductionTexts.Length - 1)
            {
                yield return new WaitForSecondsRealtime(Mathf.Max(0f, secondsBetweenTexts));
            }
        }

        introductionCoroutine = null;
    }
}
