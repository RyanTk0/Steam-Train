using UnityEngine;

public class EntregaCarvaoMaquinista : MonoBehaviour
{
    private bool jaRecebeu = false;

    public bool PodeReceber(GameObject objeto)
    {
        if (jaRecebeu)
        {
            return false;
        }

        if (!DialogoMaquinista.missaoCarvaoLiberada)
        {
            return false;
        }

        if (objeto == null)
        {
            return false;
        }

        SacoCarvao sacoCarvao = objeto.GetComponentInChildren<SacoCarvao>();

        if (sacoCarvao == null)
        {
            return false;
        }

        return true;
    }

    public void ReceberCarvao(GameObject saco)
    {
        if (!PodeReceber(saco))
        {
            Debug.Log("Ainda não pode entregar o carvão.");
            return;
        }

        jaRecebeu = true;
        DialogoMaquinista.carvaoEntregue = true;

        Rigidbody rb = saco.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        Collider[] colliders = saco.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        saco.tag = "Untagged";

        // O carvão some quando é entregue
        saco.SetActive(false);

        Debug.Log("Saco de carvão entregue ao maquinista.");
    }
}