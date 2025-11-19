using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float sensitivity = 300f;
    public Transform playerBody;

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Input do mouse
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // Rotação vertical (olhar pra cima/baixo)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f); // limita para não virar o pescoço
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotação horizontal (vira o player)
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
