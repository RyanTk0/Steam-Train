using UnityEngine;
using UnityEngine.InputSystem;

public class VRPlayerMovement : MonoBehaviour
{
    [Header("Movimento")]
    public float speed = 3f;

    [Header("Simular olhar no Unity")]
    public bool simularOlharNoEditor = true;
    public float sensibilidadeMouse = 0.15f;
    public float limiteOlharCimaBaixo = 80f;

    private Transform vrCamera;
    private CharacterController controller;
    private bool isMoving = false;

    private float rotacaoVertical = 0f;
    private float rotacaoHorizontal = 0f;

    void Start()
    {
        if (Camera.main != null)
        {
            vrCamera = Camera.main.transform;
            Debug.Log("Câmera encontrada: " + vrCamera.name);
        }
        else
        {
            Debug.LogError("Nenhuma câmera com a tag MainCamera encontrada!");
        }

        controller = GetComponent<CharacterController>();

        if (controller == null)
        {
            Debug.LogError("CharacterController não encontrado no Player!");
        }
        else
        {
            Debug.Log("CharacterController encontrado!");
        }

        if (vrCamera != null)
        {
            rotacaoHorizontal = transform.eulerAngles.y;
            rotacaoVertical = vrCamera.localEulerAngles.x;
        }
    }

    void Update()
    {
        SimularOlhar();

        if (isMoving && vrCamera != null && controller != null)
        {
            Vector3 forward = vrCamera.forward;

            // Impede o jogador de voar ou afundar ao olhar para cima/baixo
            forward.y = 0f;
            forward.Normalize();

            controller.Move(forward * speed * Time.deltaTime);
        }
    }

    void SimularOlhar()
    {
#if UNITY_EDITOR
        if (!simularOlharNoEditor || vrCamera == null)
        {
            return;
        }

        if (Mouse.current == null)
        {
            return;
        }

        // Segure o botão direito do mouse para olhar
        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 movimentoMouse = Mouse.current.delta.ReadValue();

            float mouseX = movimentoMouse.x * sensibilidadeMouse;
            float mouseY = movimentoMouse.y * sensibilidadeMouse;

            // Esquerda e direita gira o Player inteiro
            rotacaoHorizontal += mouseX;
            transform.rotation = Quaternion.Euler(0f, rotacaoHorizontal, 0f);

            // Cima e baixo gira somente a câmera
            rotacaoVertical -= mouseY;
            rotacaoVertical = Mathf.Clamp(rotacaoVertical, -limiteOlharCimaBaixo, limiteOlharCimaBaixo);

            vrCamera.localRotation = Quaternion.Euler(rotacaoVertical, 0f, 0f);
        }
#endif
    }

    public void StartMoving()
    {
        isMoving = true;
        Debug.Log("BOTÃO ANDAR PRESSIONADO");
    }

    public void StopMoving()
    {
        isMoving = false;
        Debug.Log("BOTÃO ANDAR SOLTO");
    }
}