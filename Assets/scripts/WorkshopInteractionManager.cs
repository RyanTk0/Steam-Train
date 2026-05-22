using UnityEngine;

public class WorkshopInteractionManager : MonoBehaviour
{
    [Header("NPC da oficina")]
    public WorkshopNPCDialogue workshopNPC;

    [Header("Material de destaque")]
    public Material highlightMaterial;

    private Renderer[] highlightedRenderers;
    private Material[][] originalMaterials;

    public void Interact()
    {
        if (workshopNPC == null)
        {
            Debug.LogError("Workshop NPC não foi colocado no Inspector!");
            return;
        }

        if (!workshopNPC.IsIntroFinished())
        {
            workshopNPC.Interact();
            return;
        }

        if (TrainPartInteractable.currentPart == null)
        {
            workshopNPC.SayPartExplanation("Escolha uma peça na mesa e use o botão Interagir para saber mais.");
            return;
        }

        TrainPartInteractable part = TrainPartInteractable.currentPart;

        workshopNPC.SayPartExplanation(part.explanation);
        HighlightPartOnRealTrain(part);
    }

    private void HighlightPartOnRealTrain(TrainPartInteractable part)
    {
        ClearHighlight();

        if (highlightMaterial == null)
        {
            Debug.LogError("Highlight Material não foi colocado no Inspector!");
            return;
        }

        if (part.realTrainPartRenderers == null || part.realTrainPartRenderers.Length == 0)
        {
            Debug.LogWarning("Nenhuma parte real foi ligada para: " + part.partName);
            return;
        }

        highlightedRenderers = part.realTrainPartRenderers;
        originalMaterials = new Material[highlightedRenderers.Length][];

        for (int i = 0; i < highlightedRenderers.Length; i++)
        {
            Renderer rend = highlightedRenderers[i];

            if (rend == null)
                continue;

            originalMaterials[i] = rend.materials;

            Material[] newMaterials = new Material[rend.materials.Length];

            for (int j = 0; j < newMaterials.Length; j++)
            {
                newMaterials[j] = highlightMaterial;
            }

            rend.materials = newMaterials;
        }
    }

    public void ClearHighlight()
    {
        if (highlightedRenderers == null || originalMaterials == null)
            return;

        for (int i = 0; i < highlightedRenderers.Length; i++)
        {
            if (highlightedRenderers[i] != null && originalMaterials[i] != null)
            {
                highlightedRenderers[i].materials = originalMaterials[i];
            }
        }

        highlightedRenderers = null;
        originalMaterials = null;
    }
}