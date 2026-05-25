using UnityEngine;
using System.Collections;

public class TrainLiftPoint : MonoBehaviour
{
    [Header("Trem que será levantado")]
    public Transform trem;

    [Header("Ponto onde o macaco ficará")]
    public Transform pontoDoMacaco;

    [Header("Configuração da subida")]
    public float alturaLevantamento = 1.2f;
    public float tempoLevantamento = 2f;

    private bool jaLevantou = false;

    public void ColocarMacaco(GameObject macaco)
    {
        if (jaLevantou)
        {
            return;
        }

        if (macaco == null)
        {
            return;
        }

        if (trem == null)
        {
            Debug.LogError("O trem não foi colocado no campo Trem.");
            return;
        }

        if (pontoDoMacaco == null)
        {
            Debug.LogError("O ponto do macaco não foi colocado.");
            return;
        }

        // Coloca o macaco no ponto correto
        macaco.transform.SetParent(pontoDoMacaco);
        macaco.transform.localPosition = Vector3.zero;
        macaco.transform.localRotation = Quaternion.identity;

        Rigidbody rb = macaco.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        Collider[] colliders = macaco.GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        jaLevantou = true;

        StartCoroutine(LevantarTrem());
    }

    IEnumerator LevantarTrem()
    {
        Vector3 posicaoInicial = trem.position;
        Vector3 posicaoFinal = posicaoInicial + new Vector3(0f, alturaLevantamento, 0f);

        float tempo = 0f;

        while (tempo < tempoLevantamento)
        {
            tempo += Time.deltaTime;

            float t = tempo / tempoLevantamento;
            trem.position = Vector3.Lerp(posicaoInicial, posicaoFinal, t);

            yield return null;
        }

        trem.position = posicaoFinal;

        Debug.Log("Trem levantado com sucesso.");
    }
}