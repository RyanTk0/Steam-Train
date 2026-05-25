using UnityEngine;

public class RodaColetavel : MonoBehaviour
{
    private bool jaPegou = false;

    public void Coletar()
    {
        if (jaPegou)
        {
            return;
        }

        if (!DialogoMaquinista.missaoRodasLiberada)
        {
            Debug.Log("A missão das rodas ainda não foi liberada.");
            return;
        }

        jaPegou = true;

        if (WheelManager.instance != null)
        {
            WheelManager.instance.PegarRoda();
        }

        gameObject.SetActive(false);
    }
}