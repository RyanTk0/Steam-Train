using UnityEngine;

public class TrainAdvanceTrigger : MonoBehaviour
{
    public static bool playerNearTrain = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearTrain = true;
            Debug.Log("Jogador está perto do trem. Pode usar Interact para avançar, se já viu todas as peças.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearTrain = false;
            Debug.Log("Jogador saiu de perto do trem.");
        }
    }
}