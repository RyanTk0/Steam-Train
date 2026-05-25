using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WorkshopInteractionManager : MonoBehaviour
{
    [Header("NPC da oficina")]
    public WorkshopNPCDialogue workshopNPC;

    [Header("Modelo do trem real")]
    public GameObject realTrainModelRoot;

    [Header("Próxima cena")]
    public string nextSceneName;

    [Header("Todas as peças principais que o jogador precisa ver")]
    public GameObject[] requiredParts;

    [Header("Material de destaque")]
    public Material highlightMaterial;

    private Renderer[] highlightedRenderers;
    private Material[][] originalMaterials;

    private HashSet<GameObject> viewedParts = new HashSet<GameObject>();

    private bool allPartsViewed = false;
    private bool alreadyShowedFinalMessage = false;

    public void Interact()
    {
        if (workshopNPC == null)
        {
            Debug.LogError("Workshop NPC não foi colocado no Inspector!");
            return;
        }

        // Primeiro termina o diálogo inicial do NPC
        if (!workshopNPC.IsIntroFinished())
        {
            workshopNPC.Interact();
            return;
        }

        // Depois que todas as peças foram vistas, se o jogador estiver perto do trem, troca de cena
        if (allPartsViewed && TrainAdvanceTrigger.playerNearTrain)
        {
            GoToNextScene();
            return;
        }

        // Depois que todas as peças foram vistas, mas o jogador ainda não está perto do trem
        if (allPartsViewed && !TrainAdvanceTrigger.playerNearTrain)
        {
            workshopNPC.SayPartExplanation(
                "Vá até o trem e clique em Interact para avançar para a próxima parte."
            );
            return;
        }

        // Se nenhuma peça estiver selecionada
        if (TrainPartInteractable.currentPart == null)
        {
            workshopNPC.SayPartExplanation("Escolha uma peça na mesa e use o botão Interagir para saber mais.");
            return;
        }

        TrainPartInteractable part = TrainPartInteractable.currentPart;

        // Destaca no trem real
        HighlightRealTrainPart(part);

        GameObject mainPart = FindMainRequiredPart(part.gameObject);
        bool jaEstavaVista = mainPart != null && viewedParts.Contains(mainPart);

        // Marca como vista
        MarkPartAsViewed(part.gameObject);

        // Mostra a explicação da peça
        workshopNPC.SayPartExplanation(part.explanation);

        // Só depois verifica se terminou todas
        if (!jaEstavaVista)
        {
            CheckIfAllPartsWereViewed();
        }
    }

    private void GoToNextScene()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("Nome da próxima cena não foi colocado no Inspector!");
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }

    private void MarkPartAsViewed(GameObject interactedObject)
    {
        GameObject mainPart = FindMainRequiredPart(interactedObject);

        if (mainPart == null)
        {
            Debug.LogWarning("A peça interagida não está dentro da lista Required Parts: " + interactedObject.name);
            return;
        }

        if (!viewedParts.Contains(mainPart))
        {
            viewedParts.Add(mainPart);

            Debug.Log("Peça vista: " + mainPart.name);
            Debug.Log("Total visto: " + viewedParts.Count + "/" + requiredParts.Length);

            Debug.Log("Lista de peças já vistas:");
            foreach (GameObject viewedPart in viewedParts)
            {
                if (viewedPart != null)
                    Debug.Log("- " + viewedPart.name);
            }
        }
    }

    private GameObject FindMainRequiredPart(GameObject interactedObject)
    {
        if (interactedObject == null)
            return null;

        if (requiredParts == null)
            return null;

        for (int i = 0; i < requiredParts.Length; i++)
        {
            GameObject required = requiredParts[i];

            if (required == null)
                continue;

            if (interactedObject == required)
                return required;

            if (interactedObject.transform.IsChildOf(required.transform))
                return required;

            if (required.transform.IsChildOf(interactedObject.transform))
                return required;
        }

        return null;
    }

    private bool CheckIfAllPartsWereViewed()
    {
        if (allPartsViewed)
            return true;

        if (requiredParts == null || requiredParts.Length == 0)
        {
            Debug.LogWarning("Nenhuma peça obrigatória foi colocada no Inspector.");
            return false;
        }

        for (int i = 0; i < requiredParts.Length; i++)
        {
            if (requiredParts[i] == null)
            {
                Debug.LogWarning("Existe uma peça vazia na lista Required Parts no elemento: " + i);
                return false;
            }

            if (!viewedParts.Contains(requiredParts[i]))
            {
                Debug.Log("Ainda falta ver a peça: " + requiredParts[i].name);
                return false;
            }
        }

        allPartsViewed = true;

        if (!alreadyShowedFinalMessage)
        {
            alreadyShowedFinalMessage = true;

            Debug.Log("Todas as peças foram vistas. Mostrando fala final do NPC.");

            workshopNPC.AskIfReadyToHelpMachinist();
        }

        Debug.Log("Todas as peças foram vistas. Agora o jogador pode ir até o trem e clicar em Interact.");

        return true;
    }

    private void HighlightRealTrainPart(TrainPartInteractable part)
    {
        ClearHighlight();

        if (highlightMaterial == null)
        {
            Debug.LogError("Highlight Material não foi colocado no Inspector!");
            return;
        }

        if (part == null)
        {
            Debug.LogError("A peça atual está nula.");
            return;
        }

        if (realTrainModelRoot == null)
        {
            Debug.LogError("O campo Modelo do trem real não foi colocado no Inspector!");
            return;
        }

        List<Renderer> finalRenderers = new List<Renderer>();

        // Primeiro tenta usar os Renderers colocados manualmente no Inspector
        if (part.realTrainPartRenderers != null && part.realTrainPartRenderers.Length > 0)
        {
            for (int i = 0; i < part.realTrainPartRenderers.Length; i++)
            {
                Renderer rend = part.realTrainPartRenderers[i];

                if (rend == null)
                    continue;

                if (rend.transform.IsChildOf(realTrainModelRoot.transform))
                {
                    if (!finalRenderers.Contains(rend))
                    {
                        finalRenderers.Add(rend);
                    }
                }
                else
                {
                    Debug.LogWarning("Esse Renderer NÃO está dentro do modelo do trem real e foi ignorado: " + rend.gameObject.name);
                }
            }
        }

        // Se não tiver nada manual, tenta procurar pelo nome automaticamente
        if (finalRenderers.Count == 0)
        {
            Debug.LogWarning("Nenhum Renderer válido foi encontrado no trem real para: " + part.partName);
            Debug.LogWarning("Tentando encontrar automaticamente dentro do modelo do trem real...");

            Renderer[] renderersFromPart = part.GetComponentsInChildren<Renderer>();
            Renderer[] renderersFromTrain = realTrainModelRoot.GetComponentsInChildren<Renderer>();

            foreach (Renderer partRenderer in renderersFromPart)
            {
                if (partRenderer == null)
                    continue;

                string partRendererName = CleanName(partRenderer.gameObject.name);

                foreach (Renderer trainRenderer in renderersFromTrain)
                {
                    if (trainRenderer == null)
                        continue;

                    string trainRendererName = CleanName(trainRenderer.gameObject.name);

                    if (partRendererName == trainRendererName)
                    {
                        if (!finalRenderers.Contains(trainRenderer))
                        {
                            finalRenderers.Add(trainRenderer);
                            Debug.Log("Encontrado automaticamente no trem real: " + trainRenderer.gameObject.name);
                        }
                    }
                }
            }
        }

        if (finalRenderers.Count == 0)
        {
            Debug.LogError("Não foi possível destacar nenhuma parte do trem real para: " + part.partName);
            return;
        }

        highlightedRenderers = finalRenderers.ToArray();
        originalMaterials = new Material[highlightedRenderers.Length][];

        Debug.Log("Destacando no modelo do trem real: " + part.partName);
        Debug.Log("Quantidade de partes destacadas: " + highlightedRenderers.Length);

        for (int i = 0; i < highlightedRenderers.Length; i++)
        {
            Renderer rend = highlightedRenderers[i];

            if (rend == null)
                continue;

            Debug.Log("Brilhando no trem real: " + rend.gameObject.name);

            originalMaterials[i] = rend.materials;

            Material[] newMaterials = new Material[rend.materials.Length];

            for (int j = 0; j < newMaterials.Length; j++)
            {
                newMaterials[j] = highlightMaterial;
            }

            rend.materials = newMaterials;
        }
    }

    private string CleanName(string objectName)
    {
        if (string.IsNullOrEmpty(objectName))
            return "";

        string clean = objectName.ToLower();

        clean = clean.Replace("(clone)", "");
        clean = clean.Replace("(1)", "");
        clean = clean.Replace("(2)", "");
        clean = clean.Replace("(3)", "");
        clean = clean.Replace(" ", "");
        clean = clean.Replace("_", "");
        clean = clean.Replace("-", "");

        return clean.Trim();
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