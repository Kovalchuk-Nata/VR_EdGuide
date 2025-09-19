using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 2f;
    public float smoothTime = 0.05f; // чим більше, тим плавніше

    private CharacterController controller;
    private Transform playerCamera;
    private float xRotation = 0f;

    private float currentMouseX, currentMouseY;
    private float mouseXVelocity, mouseYVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerCamera = GetComponentInChildren<Camera>().transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // -------- Рух --------
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * speed * Time.deltaTime);

        // -------- Мишка з плавністю --------
        float targetMouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float targetMouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Плавна інтерполяція руху мишки
        currentMouseX = Mathf.SmoothDamp(currentMouseX, targetMouseX, ref mouseXVelocity, smoothTime);
        currentMouseY = Mathf.SmoothDamp(currentMouseY, targetMouseY, ref mouseYVelocity, smoothTime);

        // Поворот камери по вертикалі (вгору-вниз)
        xRotation -= currentMouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Поворот гравця по горизонталі (ліво-право)
        transform.Rotate(Vector3.up * currentMouseX);
    }
}
