using UnityEngine;
using TMPro;
using System.Collections;

public class WheelManager : MonoBehaviour
{
    public static WheelManager instance;

    [Header("Configuração")]
    public int totalRodas = 6;
    private int rodasPegas = 0;

    [Header("Aviso no HUD")]
    public CanvasGroup avisoCanvasGroup;
    public TextMeshProUGUI textoAviso;

    [Header("Tempo do aviso")]
    public float tempoVisivel = 1f;
    public float tempoFade = 1f;

    public static bool todasRodasPegas = false;

    private Coroutine rotinaAviso;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        rodasPegas = 0;
        todasRodasPegas = false;

        if (avisoCanvasGroup != null)
        {
            avisoCanvasGroup.alpha = 0f;
            avisoCanvasGroup.interactable = false;
            avisoCanvasGroup.blocksRaycasts = false;
        }
    }

    public void PegarRoda()
    {
        if (!DialogoMaquinista.missaoRodasLiberada)
        {
            MostrarAviso("Fale com o maquinista antes de procurar as rodas.");
            return;
        }

        if (todasRodasPegas)
        {
            return;
        }

        rodasPegas++;

        if (rodasPegas >= totalRodas)
        {
            rodasPegas = totalRodas;
            todasRodasPegas = true;

            MostrarAviso("Você pegou todas as rodas! Vá até o maquinista.");
        }
        else
        {
            MostrarAviso(rodasPegas + "/" + totalRodas + " rodas encontradas.");
        }

        Debug.Log("Rodas pegas: " + rodasPegas + "/" + totalRodas);
    }

    void MostrarAviso(string mensagem)
    {
        if (textoAviso != null)
        {
            textoAviso.text = mensagem;
        }

        if (rotinaAviso != null)
        {
            StopCoroutine(rotinaAviso);
        }

        rotinaAviso = StartCoroutine(AvisoFade());
    }

    IEnumerator AvisoFade()
    {
        if (avisoCanvasGroup == null)
        {
            yield break;
        }

        avisoCanvasGroup.alpha = 1f;

        yield return new WaitForSeconds(tempoVisivel);

        float tempo = 0f;

        while (tempo < tempoFade)
        {
            tempo += Time.deltaTime;

            avisoCanvasGroup.alpha = Mathf.Lerp(1f, 0f, tempo / tempoFade);

            yield return null;
        }

        avisoCanvasGroup.alpha = 0f;
    }
}