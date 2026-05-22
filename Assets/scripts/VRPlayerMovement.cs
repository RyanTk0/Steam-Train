using UnityEngine;

public class VRPlayerMovement : MonoBehaviour
{
    public float speed = 3f;

    private Transform vrCamera;
    private CharacterController controller;
    private bool isMoving = false;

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
    }

    void Update()
    {
        if (isMoving && vrCamera != null && controller != null)
        {
            Vector3 forward = vrCamera.forward;
            forward.y = 0f;
            forward.Normalize();

            controller.Move(forward * speed * Time.deltaTime);
        }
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