using UnityEngine;

public class ApplyMaterialToChildren : MonoBehaviour
{
    public Material materialDoTrem;

    [ContextMenu("Aplicar Material em Todos os Filhos")]
    public void AplicarMaterial()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer r in renderers)
        {
            Material[] mats = r.sharedMaterials;

            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = materialDoTrem;
            }

            r.sharedMaterials = mats;
        }

        Debug.Log("Material aplicado em todas as partes do trem.");
    }
}