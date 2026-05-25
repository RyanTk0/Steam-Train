using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TelaPretaFade : MonoBehaviour
{
    public static TelaPretaFade instance;

    [Header("Tela preta")]
    public CanvasGroup telaPreta;

    [Header("Tempo")]
    public float tempoFadeEntrada = 0.5f;
    public float tempoPreto = 0.5f;
    public float tempoFadeSaida = 0.5f;

    private bool executando = false;

    void Awake()
    {
        instance = this;
        Debug.Log("TelaPretaFade encontrado na cena: " + gameObject.name);
    }

    void Start()
    {
        if (telaPreta != null)
        {
            telaPreta.alpha = 0f;
            telaPreta.interactable = false;
            telaPreta.blocksRaycasts = false;

            Debug.Log("TelaPreta ligada corretamente: " + telaPreta.name);
        }
        else
        {
            Debug.LogError("TelaPreta NÃO foi colocada no campo do TelaPretaFade!");
        }
    }

    public void ExecutarTelaPreta(System.Action acaoNoEscuro)
    {
        Debug.Log("ExecutarTelaPreta chamado.");

        if (!executando)
        {
            StartCoroutine(TelaPretaCoroutine(acaoNoEscuro));
        }
    }

    public void CarregarCenaComFade(string nomeCena)
    {
        Debug.Log("CarregarCenaComFade chamado para: " + nomeCena);

        if (!executando)
        {
            StartCoroutine(CarregarCenaCoroutine(nomeCena));
        }
    }

    IEnumerator TelaPretaCoroutine(System.Action acaoNoEscuro)
    {
        executando = true;

        if (telaPreta == null)
        {
            Debug.LogError("Sem TelaPreta. Executando ação sem fade.");
            acaoNoEscuro?.Invoke();
            executando = false;
            yield break;
        }

        telaPreta.blocksRaycasts = true;

        yield return Fade(0f, 1f, tempoFadeEntrada);

        acaoNoEscuro?.Invoke();

        yield return new WaitForSecondsRealtime(tempoPreto);

        yield return Fade(1f, 0f, tempoFadeSaida);

        telaPreta.blocksRaycasts = false;
        executando = false;
    }

    IEnumerator CarregarCenaCoroutine(string nomeCena)
    {
        executando = true;

        if (telaPreta == null)
        {
            Debug.LogError("Sem TelaPreta. Carregando cena sem fade.");
            SceneManager.LoadScene(nomeCena);
            executando = false;
            yield break;
        }

        telaPreta.blocksRaycasts = true;

        Debug.Log("Iniciando fade para preto.");

        yield return Fade(0f, 1f, tempoFadeEntrada);

        Debug.Log("Tela preta completa. Carregando cena: " + nomeCena);

        yield return new WaitForSecondsRealtime(tempoPreto);

        SceneManager.LoadScene(nomeCena);
    }

    IEnumerator Fade(float inicio, float fim, float duracao)
    {
        float tempo = 0f;

        while (tempo < duracao)
        {
            tempo += Time.unscaledDeltaTime;
            telaPreta.alpha = Mathf.Lerp(inicio, fim, tempo / duracao);
            yield return null;
        }

        telaPreta.alpha = fim;
    }
}