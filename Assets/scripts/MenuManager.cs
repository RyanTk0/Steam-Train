using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Cena teórica")]
    public string cenaTeorica = "train";

    [Header("Painel de instruções")]
    public GameObject painelInstrucoes;

    void Start()
    {
        if (painelInstrucoes != null)
        {
            painelInstrucoes.SetActive(false);
        }
    }

    public void StartGame()
    {
        if (TelaPretaFade.instance != null)
        {
            TelaPretaFade.instance.CarregarCenaComFade(cenaTeorica);
        }
        else
        {
            SceneManager.LoadScene(cenaTeorica);
        }
    }

    public void AbrirInstrucoes()
    {
        if (painelInstrucoes != null)
        {
            painelInstrucoes.SetActive(true);
        }
    }

    public void FecharInstrucoes()
    {
        if (painelInstrucoes != null)
        {
            painelInstrucoes.SetActive(false);
        }
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}