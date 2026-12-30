using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class PlayerDialogueController : MonoBehaviour
{
    private string initialSpeaker = "Rio";
    private string initialMessage = "Ah! The Moon, as inhospitable as ever.";
    [SerializeField, Min(0f)] private float secondsPerCharacter = 0.04f;

    private VisualElement dialogueContainer;
    private Label nameLabel;
    private Label dialogueLabel;
    private readonly Queue<DialogueLine> dialogueQueue = new Queue<DialogueLine>();
    private Coroutine dialogueCoroutine;
    private bool isPlayingDialogue;
    private bool isWaitingForAdvance;
    private bool advanceRequested;

    private void OnEnable()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        VisualElement root = uiDocument.rootVisualElement;
        dialogueContainer = root.Q<VisualElement>("PlayerDialogueContainer");
        nameLabel = root.Q<Label>("NameLabel");
        dialogueLabel = root.Q<Label>("DialogueLabel");

        if (dialogueContainer == null || nameLabel == null || dialogueLabel == null)
        {
            Debug.LogError("PlayerDialogueController no encuentra BackgroundContainer ni los Labels NameLabel y DialogueLabel.", this);
            return;
        }

        ShowDialogue(initialSpeaker, initialMessage);
        QueueDialogue(initialSpeaker, "It seems some robots have been damaged, so I have to fix them.");
        QueueDialogue(initialSpeaker, "To move, press the keys 'A' and 'D'. To jump, press 'space'.");
        QueueDialogue(initialSpeaker, "These hatches are dispersed throughout the map; they can help me to come back.");
        QueueDialogue(initialSpeaker, "I must be careful not to fall or consume all my oxygen.");
    }

    private void OnDisable()
    {
        StopDialogueSequence();
    }

    private void Update()
    {
        if (isWaitingForAdvance && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            advanceRequested = true;
        }
    }

    public void ShowDialogue(string speaker, string message)
    {
        if (dialogueContainer == null || nameLabel == null || dialogueLabel == null)
        {
            Debug.LogError("PlayerDialogueController no está inicializado y no puede mostrar el diálogo.", this);
            return;
        }

        StopDialogueSequence();
        QueueDialogue(speaker, message);
    }

    public void QueueDialogue(string speaker, string message)
    {
        if (dialogueContainer == null || nameLabel == null || dialogueLabel == null)
        {
            Debug.LogError("PlayerDialogueController no está inicializado y no puede poner el diálogo en cola.", this);
            return;
        }

        dialogueContainer.style.display = DisplayStyle.Flex;
        dialogueQueue.Enqueue(new DialogueLine(speaker, message));
        if (!isPlayingDialogue)
        {
            isPlayingDialogue = true;
            dialogueCoroutine = StartCoroutine(PlayDialogueQueue());
        }
    }

    private IEnumerator PlayDialogueQueue()
    {
        while (dialogueQueue.Count > 0)
        {
            DialogueLine line = dialogueQueue.Dequeue();
            nameLabel.text = line.Speaker;
            dialogueLabel.text = string.Empty;
            yield return StartCoroutine(RevealMessage(dialogueLabel, line.Message, secondsPerCharacter));

            isWaitingForAdvance = true;
            advanceRequested = false;
            yield return new WaitUntil(() => advanceRequested);
            isWaitingForAdvance = false;
        }

        dialogueContainer.style.display = DisplayStyle.None;
        dialogueCoroutine = null;
        isPlayingDialogue = false;
    }

    internal static IEnumerator RevealMessage(Label targetLabel, string message, float secondsPerCharacter)
    {
        float characterDelay = Mathf.Max(0f, secondsPerCharacter);

        for (int visibleCharacters = 1; visibleCharacters <= message.Length; visibleCharacters++)
        {
            targetLabel.text = message.Substring(0, visibleCharacters);

            if (visibleCharacters < message.Length)
            {
                yield return new WaitForSecondsRealtime(characterDelay);
            }
        }
    }

    private void StopDialogueSequence()
    {
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine);
            dialogueCoroutine = null;
        }

        dialogueQueue.Clear();
        isPlayingDialogue = false;
        isWaitingForAdvance = false;
        advanceRequested = false;
    }

    private sealed class DialogueLine
    {
        public string Speaker { get; }
        public string Message { get; }

        public DialogueLine(string speaker, string message)
        {
            Speaker = speaker;
            Message = message;
        }
    }
}
