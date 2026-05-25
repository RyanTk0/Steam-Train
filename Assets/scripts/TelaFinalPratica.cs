using UnityEngine;
using UnityEngine.SceneManagement;

public class TelaFinalPratica : MonoBehaviour
{
    [Header("Painel final")]
    public GameObject painelFinal;

    [Header("Nomes das cenas")]
    public string cenaMenu = "menu";
    public string cenaTeorico = "train";
    public string cenaPratico = "pratica";

    void Start()
    {
        if (painelFinal != null)
        {
            painelFinal.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    public void MostrarTelaFinal()
    {
        if (painelFinal != null)
        {
            painelFinal.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void VoltarMenu()
    {
        CarregarCenaComFade(cenaMenu);
    }

    public void VoltarTeorico()
    {
        CarregarCenaComFade(cenaTeorico);
    }

    public void VoltarPratica()
    {
        CarregarCenaComFade(cenaPratico);
    }

    void CarregarCenaComFade(string nomeCena)
    {
        Time.timeScale = 1f;

        if (string.IsNullOrEmpty(nomeCena))
        {
            Debug.LogError("Nome da cena não foi preenchido no Inspector.");
            return;
        }

        if (TelaPretaFade.instance != null)
        {
            TelaPretaFade.instance.CarregarCenaComFade(nomeCena);
        }
        else
        {
            SceneManager.LoadScene(nomeCena);
        }
    }
}