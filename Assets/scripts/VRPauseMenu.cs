using UnityEngine;
using UnityEngine.SceneManagement;

public class VRPauseMenu : MonoBehaviour
{
    [Header("Painel de pausa")]
    public GameObject pauseCanvas;

    [Header("Nome da cena do menu")]
    public string cenaMenu = "menu";

    private bool menuAberto = false;

    void Start()
    {
        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }

        menuAberto = false;
        Time.timeScale = 1f;
    }

    public void AlternarMenu()
    {
        if (menuAberto)
        {
            FecharMenu();
        }
        else
        {
            AbrirMenu();
        }
    }

    public void AbrirMenu()
    {
        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(true);
        }

        menuAberto = true;
        Time.timeScale = 0f;
    }

    public void FecharMenu()
    {
        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }

        menuAberto = false;
        Time.timeScale = 1f;
    }

    public void VoltarAoMenu()
    {
        Debug.Log("Voltando ao menu com fade e resetando progresso...");

        Time.timeScale = 1f;
        menuAberto = false;

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }

        ResetarProgresso();

        if (TelaPretaFade.instance != null)
        {
            TelaPretaFade.instance.CarregarCenaComFade(cenaMenu);
        }
        else
        {
            Debug.LogWarning("TelaPretaFade não encontrado. Carregando menu sem fade.");
            SceneManager.LoadScene(cenaMenu);
        }
    }

    void ResetarProgresso()
    {
        // Reset do maquinista/prática
        DialogoMaquinista.maquinistaTerminouDialogo = false;
        DialogoMaquinista.missaoRodasLiberada = false;
        DialogoMaquinista.missaoCarvaoLiberada = false;
        DialogoMaquinista.carvaoEntregue = false;
        DialogoMaquinista.praticaConcluida = false;

        // Reset do trem
        TrainSwapWithJack.tremFoiLevantado = false;

        // Reset das rodas
        WheelManager.todasRodasPegas = false;

        Debug.Log("Progresso resetado.");
    }
}