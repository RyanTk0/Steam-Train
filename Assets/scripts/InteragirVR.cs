using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class InteragirVR : MonoBehaviour
{
    public GraphicRaycaster raycaster;
    public EventSystem eventSystem;

    public void Interagir()
    {
        if (raycaster == null)
        {
            Debug.LogError("GraphicRaycaster não foi colocado no script!");
            return;
        }

        if (eventSystem == null)
        {
            eventSystem = EventSystem.current;
        }

        PointerEventData pointerData = new PointerEventData(eventSystem);

        // Pega o centro da tela, onde está a mira branca
        pointerData.position = new Vector2(Screen.width / 2f, Screen.height / 2f);

        List<RaycastResult> resultados = new List<RaycastResult>();
        raycaster.Raycast(pointerData, resultados);

        if (resultados.Count == 0)
        {
            Debug.Log("Não acertou nenhuma UI.");
            return;
        }

        foreach (RaycastResult resultado in resultados)
        {
            Debug.Log("UI atingida: " + resultado.gameObject.name);

            Button botao = resultado.gameObject.GetComponent<Button>();

            if (botao == null)
            {
                botao = resultado.gameObject.GetComponentInParent<Button>();
            }

            if (botao != null)
            {
                Debug.Log("Executando botão: " + botao.gameObject.name);
                botao.onClick.Invoke();
                return;
            }
        }

        Debug.Log("Acertou UI, mas não era botão.");
    }
}