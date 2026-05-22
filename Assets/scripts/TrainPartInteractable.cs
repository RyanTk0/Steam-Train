using UnityEngine;

public class TrainPartInteractable : MonoBehaviour
{
    [Header("Informações da peça")]
    public string partName;

    [TextArea(2, 5)]
    public string explanation;

    [Header("Parte correspondente no trem real")]
    public Renderer[] realTrainPartRenderers;

    public static TrainPartInteractable currentPart;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            currentPart = this;
            Debug.Log("Perto da peça: " + partName);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (currentPart == this)
                currentPart = null;

            Debug.Log("Saiu da peça: " + partName);
        }
    }
}