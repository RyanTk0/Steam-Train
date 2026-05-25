using UnityEngine;
using UnityEngine.SceneManagement;

public class TrainNextPart : MonoBehaviour
{
    [Header("Nome da próxima cena")]
    public string nextSceneName = "pratica";

    [Header("Pode avançar?")]
    public bool canAdvance = false;

    public void EnableAdvance()
    {
        canAdvance = true;
        Debug.Log("O jogador agora pode clicar no trem para avançar.");
    }

    public void Interact()
    {
        if (!canAdvance)
        {
            Debug.Log("Ainda não pode avançar. Veja todas as peças primeiro.");
            return;
        }

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("Nome da próxima cena não foi colocado no Inspector!");
            return;
        }

        Debug.Log("Tentando ir para a cena: " + nextSceneName);

        if (TelaPretaFade.instance != null)
        {
            TelaPretaFade.instance.CarregarCenaComFade(nextSceneName);
        }
        else
        {
            Debug.LogWarning("TelaPretaFade não encontrado. Carregando sem fade.");
            SceneManager.LoadScene(nextSceneName);
        }
    }
}