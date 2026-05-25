using UnityEngine;
using TMPro;

public class DialogoMaquinista : MonoBehaviour
{
    public static bool maquinistaTerminouDialogo = false;
    public static bool missaoRodasLiberada = false;
    public static bool missaoCarvaoLiberada = false;
    public static bool carvaoEntregue = false;
    public static bool praticaConcluida = false;

    [Header("Referências do diálogo")]
    public GameObject dialogueBalloon;
    public TextMeshProUGUI dialogueText;

    [Header("Falas antes de levantar o trem")]
    [TextArea(2, 5)]
    public string[] falasIniciais;

    [Header("Falas depois do trem levantado")]
    [TextArea(2, 5)]
    public string[] falasDepoisDoTremLevantado;

    [Header("Falas depois de pegar todas as rodas")]
    [TextArea(2, 5)]
    public string[] falasDepoisDasRodas;

    [Header("Falas depois de entregar o carvão")]
    [TextArea(2, 5)]
    public string[] falasDepoisDoCarvao;

    [Header("Troca do trem")]
    public GameObject tremLevantado;
    public GameObject tremInteiro;

    [Header("Tela final")]
    public TelaFinalPratica telaFinalPratica;

    private int currentDialogue = 0;
    private int etapaDialogo = -1;

    private bool playerNearby = false;
    private bool dialogueStarted = false;
    private bool tremInteiroJaAtivado = false;

    void Start()
    {
        maquinistaTerminouDialogo = false;
        missaoRodasLiberada = false;
        missaoCarvaoLiberada = false;
        carvaoEntregue = false;
        praticaConcluida = false;
        tremInteiroJaAtivado = false;

        if (dialogueBalloon != null)
        {
            dialogueBalloon.SetActive(false);
        }

        if (tremInteiro != null)
        {
            tremInteiro.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (!maquinistaTerminouDialogo)
            {
                IniciarDialogo(0);
                return;
            }

            if (TrainSwapWithJack.tremFoiLevantado && !missaoRodasLiberada)
            {
                IniciarDialogo(1);
                return;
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

    void IniciarDialogo(int etapa)
    {
        etapaDialogo = etapa;
        currentDialogue = 0;
        dialogueStarted = true;

        string[] falas = PegarFalasDaEtapa();

        if (falas == null || falas.Length == 0)
        {
            Debug.LogWarning("Não há falas cadastradas para esta etapa do maquinista.");
            dialogueStarted = false;
            return;
        }

        if (etapaDialogo == 2 && !tremInteiroJaAtivado)
        {
            TrocarParaTremInteiro();
            tremInteiroJaAtivado = true;
        }

        if (dialogueBalloon != null)
        {
            dialogueBalloon.SetActive(true);
        }

        if (dialogueText != null)
        {
            dialogueText.text = falas[currentDialogue];
        }
    }

    string[] PegarFalasDaEtapa()
    {
        if (etapaDialogo == 0)
        {
            return falasIniciais;
        }

        if (etapaDialogo == 1)
        {
            return falasDepoisDoTremLevantado;
        }

        if (etapaDialogo == 2)
        {
            return falasDepoisDasRodas;
        }

        if (etapaDialogo == 3)
        {
            return falasDepoisDoCarvao;
        }

        return null;
    }

    public void Interact()
    {
        if (!playerNearby)
        {
            return;
        }

        if (!dialogueStarted)
        {
            if (!maquinistaTerminouDialogo)
            {
                IniciarDialogo(0);
                return;
            }

            if (TrainSwapWithJack.tremFoiLevantado && !missaoRodasLiberada)
            {
                IniciarDialogo(1);
                return;
            }

            if (WheelManager.todasRodasPegas && !missaoCarvaoLiberada)
            {
                IniciarDialogo(2);
                return;
            }

            if (carvaoEntregue && !praticaConcluida)
            {
                IniciarDialogo(3);
                return;
            }

            return;
        }

        AvancarFala();
    }

    void AvancarFala()
    {
        string[] falas = PegarFalasDaEtapa();

        if (falas == null || falas.Length == 0)
        {
            return;
        }

        currentDialogue++;

        if (currentDialogue >= falas.Length)
        {
            FinalizarEtapaDialogo();
            return;
        }

        if (dialogueText != null)
        {
            dialogueText.text = falas[currentDialogue];
        }
    }

    void FinalizarEtapaDialogo()
    {
        dialogueStarted = false;

        if (dialogueBalloon != null)
        {
            dialogueBalloon.SetActive(false);
        }

        if (etapaDialogo == 0)
        {
            maquinistaTerminouDialogo = true;
            Debug.Log("Primeiro diálogo concluído. Macaco liberado.");
        }
        else if (etapaDialogo == 1)
        {
            missaoRodasLiberada = true;
            Debug.Log("Missão das rodas liberada.");
        }
        else if (etapaDialogo == 2)
        {
            missaoCarvaoLiberada = true;
            Debug.Log("Trem inteiro ativado e missão do carvão liberada.");
        }
        else if (etapaDialogo == 3)
        {
            praticaConcluida = true;
            Debug.Log("Prática concluída com sucesso.");

            if (telaFinalPratica != null)
            {
                telaFinalPratica.MostrarTelaFinal();
            }
        }

        etapaDialogo = -1;
    }

    public void IniciarDialogoDepoisDoCarvao()
    {
        if (praticaConcluida)
        {
            return;
        }

        carvaoEntregue = true;
        IniciarDialogo(3);
    }

    void TrocarParaTremInteiro()
    {
        if (TelaPretaFade.instance != null)
        {
            TelaPretaFade.instance.ExecutarTelaPreta(() =>
            {
                AtivarTremInteiro();
            });
        }
        else
        {
            AtivarTremInteiro();
        }
    }

    void AtivarTremInteiro()
    {
        if (tremLevantado != null)
        {
            tremLevantado.SetActive(false);
        }

        if (tremInteiro != null)
        {
            tremInteiro.SetActive(true);
        }

        Debug.Log("Trem levantado trocado pelo trem inteiro.");
    }
}