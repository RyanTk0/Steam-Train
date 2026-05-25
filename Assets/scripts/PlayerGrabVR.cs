using UnityEngine;

public class PlayerGrabVR : MonoBehaviour
{
    [Header("Ponto onde o item fica na mão")]
    public Transform handPoint;

    [Header("Câmera usada para mirar")]
    public Camera playerCamera;

    [Header("Distância para interagir")]
    public float distanciaInteracao = 6f;

    private GameObject objetoPerto;
    private GameObject objetoNaMao;

    private RodaColetavel rodaPerto;
    private EntregaCarvaoMaquinista entregaCarvaoPerto;

    public void Interact()
    {
        // 1. Tenta coletar roda por proximidade
        if (rodaPerto != null)
        {
            rodaPerto.Coletar();
            rodaPerto = null;
            return;
        }

        // 2. Tenta coletar roda olhando para ela
        if (TentarColetarRodaPorMira())
        {
            return;
        }

        // 3. Bloqueia itens antes do primeiro diálogo
        if (!DialogoMaquinista.maquinistaTerminouDialogo)
        {
            Debug.Log("Você precisa falar com o maquinista antes de usar os itens.");
            return;
        }

        // 4. Se tem item na mão, tenta entregar carvão ou usar no trem
        if (objetoNaMao != null)
        {
            if (TentarEntregarCarvao())
            {
                objetoNaMao = null;
                objetoPerto = null;
                return;
            }

            if (TentarUsarNoTrem())
            {
                objetoNaMao = null;
                objetoPerto = null;
                return;
            }

            Debug.Log("Você está com um item na mão, mas não está olhando para um ponto de interação válido.");
            return;
        }

        // 5. Se não tem nada na mão, tenta pegar item
        PegarObjeto();
    }

    bool TentarEntregarCarvao()
    {
        if (objetoNaMao == null)
        {
            return false;
        }

        SacoCarvao sacoCarvao = objetoNaMao.GetComponentInChildren<SacoCarvao>();

        if (sacoCarvao == null)
        {
            return false;
        }

        if (!DialogoMaquinista.missaoCarvaoLiberada)
        {
            Debug.Log("O maquinista ainda não pediu o carvão.");
            return true;
        }

        if (entregaCarvaoPerto != null && entregaCarvaoPerto.PodeReceber(objetoNaMao))
        {
            entregaCarvaoPerto.ReceberCarvao(objetoNaMao);
            return true;
        }

        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (playerCamera == null)
        {
            Debug.LogWarning("Câmera do jogador não encontrada.");
            return false;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distanciaInteracao))
        {
            EntregaCarvaoMaquinista entrega = hit.collider.GetComponentInParent<EntregaCarvaoMaquinista>();

            if (entrega != null && entrega.PodeReceber(objetoNaMao))
            {
                entrega.ReceberCarvao(objetoNaMao);
                return true;
            }
        }

        Debug.Log("Você está com o carvão, mas não está perto ou olhando para o maquinista.");
        return false;
    }

    bool TentarColetarRodaPorMira()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (playerCamera == null)
        {
            return false;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distanciaInteracao))
        {
            RodaColetavel roda = hit.collider.GetComponentInParent<RodaColetavel>();

            if (roda != null)
            {
                roda.Coletar();
                return true;
            }
        }

        return false;
    }

    bool TentarUsarNoTrem()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (playerCamera == null)
        {
            Debug.LogWarning("Câmera do jogador não encontrada.");
            return false;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distanciaInteracao))
        {
            TrainSwapWithJack trem = hit.collider.GetComponentInParent<TrainSwapWithJack>();

            if (trem != null)
            {
                trem.TrocarTrem(objetoNaMao);
                return true;
            }

            Debug.Log("Raycast acertou: " + hit.collider.name + ", mas não tem TrainSwapWithJack.");
        }

        return false;
    }

    void PegarObjeto()
    {
        if (objetoPerto == null)
        {
            Debug.Log("Nenhum objeto pegável por perto.");
            return;
        }

        // Verifica se o objeto perto é o saco de carvão
        SacoCarvao sacoCarvaoPerto = objetoPerto.GetComponentInChildren<SacoCarvao>();

        // Se for carvão, só deixa pegar depois que o maquinista pedir
        if (sacoCarvaoPerto != null && !DialogoMaquinista.missaoCarvaoLiberada)
        {
            Debug.Log("Você ainda precisa falar com o maquinista antes de pegar o carvão.");
            return;
        }

        objetoNaMao = objetoPerto;
        objetoPerto = null;

        Rigidbody rb = objetoNaMao.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        Collider[] colliders = objetoNaMao.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        objetoNaMao.transform.SetParent(handPoint);

        SacoCarvao sacoCarvao = objetoNaMao.GetComponentInChildren<SacoCarvao>();

        if (sacoCarvao != null)
        {
            objetoNaMao.transform.localPosition = sacoCarvao.posicaoNaMao;
            objetoNaMao.transform.localRotation = Quaternion.Euler(sacoCarvao.rotacaoNaMao);
            objetoNaMao.transform.localScale = sacoCarvao.escalaNaMao;
        }
        else
        {
            objetoNaMao.transform.localPosition = Vector3.zero;
            objetoNaMao.transform.localRotation = Quaternion.identity;
        }

        Debug.Log("Pegou: " + objetoNaMao.name);
    }

    private void OnTriggerEnter(Collider other)
    {
        RodaColetavel roda = other.GetComponentInParent<RodaColetavel>();

        if (roda != null)
        {
            rodaPerto = roda;
            Debug.Log("Roda perto: " + roda.name);
            return;
        }

        EntregaCarvaoMaquinista entrega = other.GetComponentInParent<EntregaCarvaoMaquinista>();

        if (entrega != null)
        {
            entregaCarvaoPerto = entrega;
            Debug.Log("Perto do ponto de entrega do carvão.");
            return;
        }

        Transform alvo = other.transform;

        while (alvo != null)
        {
            if (alvo.CompareTag("Pegavel"))
            {
                objetoPerto = alvo.gameObject;
                Debug.Log("Objeto perto: " + objetoPerto.name);
                return;
            }

            alvo = alvo.parent;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        RodaColetavel roda = other.GetComponentInParent<RodaColetavel>();

        if (roda != null && rodaPerto == roda)
        {
            rodaPerto = null;
            Debug.Log("Saiu de perto da roda: " + roda.name);
            return;
        }

        EntregaCarvaoMaquinista entrega = other.GetComponentInParent<EntregaCarvaoMaquinista>();

        if (entrega != null && entregaCarvaoPerto == entrega)
        {
            entregaCarvaoPerto = null;
            Debug.Log("Saiu do ponto de entrega do carvão.");
            return;
        }

        Transform alvo = other.transform;

        while (alvo != null)
        {
            if (alvo.CompareTag("Pegavel"))
            {
                if (objetoPerto == alvo.gameObject)
                {
                    objetoPerto = null;
                    Debug.Log("Saiu de perto: " + alvo.name);
                }

                return;
            }

            alvo = alvo.parent;
        }
    }
}