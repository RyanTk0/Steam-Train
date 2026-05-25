using UnityEngine;

public class TrainSwapWithJack : MonoBehaviour
{
    public static bool tremFoiLevantado = false;

    [Header("Trem")]
    public GameObject tremNaoLevantado;
    public GameObject tremLevantado;

    [Header("Ponto onde o macaco ficará")]
    public Transform pontoDoMacaco;

    private bool jaTrocou = false;

    void Start()
    {
        tremFoiLevantado = false;

        if (tremNaoLevantado != null)
        {
            tremNaoLevantado.SetActive(true);
        }

        if (tremLevantado != null)
        {
            tremLevantado.SetActive(false);
        }
    }

    public void TrocarTrem(GameObject macaco)
    {
        if (jaTrocou)
        {
            return;
        }

        if (macaco == null)
        {
            return;
        }

        jaTrocou = true;
        tremFoiLevantado = true;

        macaco.tag = "Untagged";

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

        if (pontoDoMacaco != null)
        {
            macaco.transform.SetParent(pontoDoMacaco);
            macaco.transform.localPosition = Vector3.zero;
            macaco.transform.localRotation = Quaternion.identity;
        }

        if (TelaPretaFade.instance != null)
        {
            TelaPretaFade.instance.ExecutarTelaPreta(() =>
            {
                TrocarParaTremLevantado();
            });
        }
        else
        {
            TrocarParaTremLevantado();
        }
    }

    void TrocarParaTremLevantado()
    {
        if (tremNaoLevantado != null)
        {
            tremNaoLevantado.SetActive(false);
        }

        if (tremLevantado != null)
        {
            tremLevantado.SetActive(true);
        }

        Debug.Log("Trem levantado. Agora o jogador pode voltar ao maquinista.");
    }
}