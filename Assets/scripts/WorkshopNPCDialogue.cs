using UnityEngine;
using TMPro;

public class WorkshopNPCDialogue : MonoBehaviour
{
    [Header("Referências")]
    public GameObject dialogueBalloon;
    public TextMeshProUGUI dialogueText;

    [Header("Falas iniciais")]
    [TextArea(2, 5)]
    public string[] introDialogues;

    private int currentDialogue = 0;
    private bool playerNearby = false;
    private bool introStarted = false;
    private bool introFinished = false;

    void Start()
    {
        if (dialogueBalloon != null)
            dialogueBalloon.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !introStarted)
        {
            playerNearby = true;
            introStarted = true;
            currentDialogue = 0;

            if (dialogueBalloon != null)
                dialogueBalloon.SetActive(true);

            if (dialogueText != null && introDialogues.Length > 0)
                dialogueText.text = introDialogues[currentDialogue];
        }
        else if (other.CompareTag("Player"))
        {
            playerNearby = true;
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

        if (introDialogues.Length == 0)
            return;

        if (!introFinished)
        {
            currentDialogue++;

            if (currentDialogue >= introDialogues.Length)
            {
                introFinished = true;

                if (dialogueText != null)
                {
                    dialogueText.text = "Agora escolha uma peça na mesa e use o botão Interagir para saber mais.";
                }

                return;
            }

            if (dialogueBalloon != null)
                dialogueBalloon.SetActive(true);

            if (dialogueText != null)
                dialogueText.text = introDialogues[currentDialogue];
        }
    }

    public bool IntroFinished()
    {
        return introFinished;
    }

    public bool IsIntroFinished()
    {
        return introFinished;
    }

    public bool IsPlayerNearby()
    {
        return playerNearby;
    }

    public void SayPartExplanation(string explanation)
    {
        if (dialogueBalloon != null)
            dialogueBalloon.SetActive(true);

        if (dialogueText != null)
            dialogueText.text = explanation;
    }
}