using UnityEngine;

public class ScytheItem : MonoBehaviour
{
    private bool collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected)
        {
            return;
        }

        Player player = collision.GetComponentInParent<Player>();
        if (player == null || !player.CompareTag("Player"))
        {
            return;
        }

        collected = true;
        ShowFirstEncounterDialogue();
        player.EnableScytheLayers();
        Destroy(gameObject);
    }

    private void ShowFirstEncounterDialogue()
    {
        PlayerDialogueController dialogueController = FindAnyObjectByType<PlayerDialogueController>();
        if (dialogueController == null)
        {
            Debug.LogError("ScytheItem no encuentra un PlayerDialogueController para el diálogo del primer encuentro.", this);
            return;
        }

        dialogueController.QueueDialogue("Rio", "A scythe? What's this doing here?");
        dialogueController.QueueDialogue("Rio", "Never mind, this will help me eradicate those monsters.");
        dialogueController.QueueDialogue("Rio", "Press 'E' to attack.");
        dialogueController.QueueDialogue("Rio", "I need to eliminate all the monsters to pass.");
    }
}
