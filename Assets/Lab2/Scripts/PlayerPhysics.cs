using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [Header("Look")]
    public float mouseSensitivity = 150f;
    public Transform camTransform;

    [HideInInspector] public bool inputLocked;

    float camPitch = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        if (!camTransform) camTransform = Camera.main ? Camera.main.transform : null;
    }

    void Update()
    {
        if (inputLocked) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        camPitch -= mouseY;
        camPitch = Mathf.Clamp(camPitch, -90f, 90f);
        if (camTransform) camTransform.localRotation = Quaternion.Euler(camPitch, 0f, 0f);

        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y + mouseX, 0f);
    }
}
