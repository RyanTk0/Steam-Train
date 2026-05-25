using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class HUDTouchMobile : MonoBehaviour
{
    [Header("ANDAR - segurar botão esquerdo")]
    public UnityEvent aoComecarAndar;
    public UnityEvent aoPararAndar;

    [Header("INTERAGIR - toque botão direito")]
    public UnityEvent aoClicarInteragir;

    [Header("PAUSE - toque engrenagem")]
    public UnityEvent aoClicarPause;

    [Header("Tamanho das áreas")]
    [Range(0.1f, 0.7f)]
    public float larguraAreaBotao = 0.45f;

    [Range(0.1f, 0.7f)]
    public float alturaAreaBotao = 0.45f;

    [Range(0.05f, 0.4f)]
    public float tamanhoAreaEngrenagem = 0.25f;

    private bool andando = false;

    void Update()
    {
        // TESTE NO UNITY COM MOUSE
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                VerificarInicioToque(Mouse.current.position.ReadValue());
            }

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                PararAndarSeNecessario();
            }
        }

        // TOQUE REAL NO CELULAR / APK
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.wasPressedThisFrame)
            {
                Vector2 posicao = touch.position.ReadValue();
                VerificarInicioToque(posicao);
            }

            if (touch.press.wasReleasedThisFrame)
            {
                PararAndarSeNecessario();
            }
        }
    }

    void VerificarInicioToque(Vector2 posicao)
    {
        float x = posicao.x / Screen.width;
        float y = posicao.y / Screen.height;

        Debug.Log("TOQUE APK | X: " + x + " | Y: " + y);

        // CANTO INFERIOR ESQUERDO = ANDAR
        if (x <= larguraAreaBotao && y <= alturaAreaBotao)
        {
            Debug.Log("COMEÇOU A ANDAR");

            andando = true;
            aoComecarAndar.Invoke();
            return;
        }

        // CANTO INFERIOR DIREITO = INTERAGIR
        if (x >= 1f - larguraAreaBotao && y <= alturaAreaBotao)
        {
            Debug.Log("CLICOU EM INTERAGIR");

            aoClicarInteragir.Invoke();
            return;
        }

        // CANTO SUPERIOR DIREITO = PAUSE
        if (x >= 1f - tamanhoAreaEngrenagem && y >= 1f - tamanhoAreaEngrenagem)
        {
            Debug.Log("CLICOU EM PAUSE");

            aoClicarPause.Invoke();
            return;
        }
    }

    void PararAndarSeNecessario()
    {
        if (andando)
        {
            Debug.Log("PAROU DE ANDAR");

            andando = false;
            aoPararAndar.Invoke();
        }
    }
}