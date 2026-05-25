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

    [Header("Fala final")]
    [TextArea(2, 5)]
    public string readyQuestion = "Muito bem! Agora você já conhece todas as peças principais da locomotiva. Está pronto para ajudar o maquinista?";

    private int currentDialogue = 0;
    private bool playerNearby = false;
    private bool introStarted = false;
    private bool introFinished = false;
    private bool askedReadyQuestion = false;

    void Start()
    {
        if (dialogueBalloon != null)
            dialogueBalloon.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (!introStarted)
            {
                introStarted = true;
                currentDialogue = 0;

                MostrarFalaAtual();

                // Se tiver só uma fala, já considera a intro finalizada
                if (introDialogues != null && introDialogues.Length == 1)
                {
                    introFinished = true;
                }
            }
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

        if (introDialogues == null || introDialogues.Length == 0)
            return;

        if (introFinished)
            return;

        currentDialogue++;

        if (currentDialogue < introDialogues.Length)
        {
            MostrarFalaAtual();

            // Assim que mostra a última fala, já libera a interação com as peças
            if (currentDialogue == introDialogues.Length - 1)
            {
                introFinished = true;
            }
        }
        else
        {
            introFinished = true;
            currentDialogue = introDialogues.Length - 1;
        }
    }

    private void MostrarFalaAtual()
    {
        if (introDialogues == null || introDialogues.Length == 0)
            return;

        if (currentDialogue < 0 || currentDialogue >= introDialogues.Length)
            return;

        if (dialogueBalloon != null)
            dialogueBalloon.SetActive(true);

        if (dialogueText != null)
            dialogueText.text = introDialogues[currentDialogue];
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

    public void AskIfReadyToHelpMachinist()
    {
        if (askedReadyQuestion)
            return;

        askedReadyQuestion = true;

        if (dialogueBalloon != null)
            dialogueBalloon.SetActive(true);

        if (dialogueText != null)
            dialogueText.text = readyQuestion;
    }
}