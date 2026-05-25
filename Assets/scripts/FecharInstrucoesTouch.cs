using UnityEngine;
using UnityEngine.InputSystem;

public class FecharInstrucoesTouch : MonoBehaviour
{
    [Header("Tela de instruções")]
    public GameObject telaInstrucoes;

    [Header("Área do X no canto superior esquerdo")]
    [Range(0.05f, 0.4f)]
    public float larguraAreaX = 0.2f;

    [Range(0.05f, 0.4f)]
    public float alturaAreaX = 0.2f;

    void Update()
    {
        // Mouse no Unity
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            VerificarToque(Mouse.current.position.ReadValue());
        }

        // Toque no celular
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.wasPressedThisFrame)
            {
                VerificarToque(touch.position.ReadValue());
            }
        }
    }

    void VerificarToque(Vector2 posicao)
    {
        float x = posicao.x / Screen.width;
        float y = posicao.y / Screen.height;

        // CANTO SUPERIOR ESQUERDO = FECHAR INSTRUÇÕES
        if (x <= larguraAreaX && y >= 1f - alturaAreaX)
        {
            FecharTela();
        }
    }

    public void FecharTela()
    {
        if (telaInstrucoes != null)
        {
            telaInstrucoes.SetActive(false);
            Debug.Log("Tela de instruções fechada.");
        }
    }
}