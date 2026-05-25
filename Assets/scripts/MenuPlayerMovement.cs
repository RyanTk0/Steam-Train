using UnityEngine;

public class MenuPlayerMovement : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 2f;

    [Header("Referência da câmera")]
    public Transform cameraDoJogador;

    private bool andando = false;
    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (controller == null)
        {
            Debug.LogError("CharacterController não encontrado no jogador do menu!");
        }

        Time.timeScale = 1f;
    }

    void Update()
    {
        if (!andando)
            return;

        if (controller == null)
            return;

        Vector3 direcao;

        if (cameraDoJogador != null)
        {
            direcao = cameraDoJogador.forward;
        }
        else
        {
            direcao = transform.forward;
        }

        // Não deixa subir ou descer olhando para cima/baixo
        direcao.y = 0f;
        direcao.Normalize();

        controller.Move(direcao * velocidade * Time.deltaTime);
    }

    public void StartMoving()
    {
        Debug.Log("MENU: começou a andar");
        andando = true;
    }

    public void StopMoving()
    {
        Debug.Log("MENU: parou de andar");
        andando = false;
    }
}