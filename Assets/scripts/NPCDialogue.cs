using UnityEngine;
using TMPro;

public class NPCDialogue : MonoBehaviour
{
    [Header("Referências")]
    public GameObject dialogueBalloon;
    public TextMeshProUGUI dialogueText;

    [Header("Falas do NPC")]
    [TextArea(2, 5)]
    public string[] dialogues;

    private int currentDialogue = 0;
    private bool playerNearby = false;
    private bool firstDialogueShown = false;

    void Start()
    {
        if (dialogueBalloon != null)
            dialogueBalloon.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !firstDialogueShown)
        {
            playerNearby = true;
            firstDialogueShown = true;
            currentDialogue = 0;

            dialogueBalloon.SetActive(true);
            dialogueText.text = dialogues[currentDialogue];
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    public void Interact()
    {
        if (!playerNearby)
            return;

        if (dialogues.Length == 0)
            return;

        currentDialogue++;

        if (currentDialogue >= dialogues.Length)
        {
            dialogueText.text = "Vire à esquerda e entre na oficina. Meu amigo estará lá dentro para te explicar como funciona o trem.";
            return;
        }

        dialogueBalloon.SetActive(true);
        dialogueText.text = dialogues[currentDialogue];
    }
}