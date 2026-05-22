using UnityEngine;
using UnityEngine.InputSystem;

public class VRTestCameraMove : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rotateSpeed = 100f;

    void Update()
    {
#if UNITY_EDITOR
        if (Keyboard.current == null)
            return;

        float horizontal = 0f;
        float vertical = 0f;

        // A e D
        if (Keyboard.current.aKey.isPressed)
            horizontal = -1f;

        if (Keyboard.current.dKey.isPressed)
            horizontal = 1f;

        // W e S
        if (Keyboard.current.wKey.isPressed)
            vertical = 1f;

        if (Keyboard.current.sKey.isPressed)
            vertical = -1f;

        Vector3 move = transform.forward * vertical + transform.right * horizontal;
        transform.position += move * moveSpeed * Time.deltaTime;

        // Q e E para girar
        if (Keyboard.current.qKey.isPressed)
        {
            transform.Rotate(Vector3.up, -rotateSpeed * Time.deltaTime);
        }

        if (Keyboard.current.eKey.isPressed)
        {
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
        }

        // Espaço sobe
        if (Keyboard.current.spaceKey.isPressed)
        {
            transform.position += Vector3.up * moveSpeed * Time.deltaTime;
        }

        // Ctrl esquerdo desce
        if (Keyboard.current.leftCtrlKey.isPressed)
        {
            transform.position += Vector3.down * moveSpeed * Time.deltaTime;
        }
#endif
    }
}