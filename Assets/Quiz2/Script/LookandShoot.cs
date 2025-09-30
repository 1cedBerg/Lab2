using UnityEngine;

public class LookAndShoot : MonoBehaviour
{
    [Header("References")]
    public Camera cam;                           // Assign your child camera here

    [Header("Look Settings")]
    public float mouseSensitivity = 140f;        // Adjust to taste
    public float pitchClamp = 85f;               // Up/down clamp

    [Header("Raycast Settings")]
    public float maxRayDistance = 200f;          // How far you can "shoot"
    public LayerMask hitMask = ~0;               // Default: everything

    float pitch; // camera X rotation

    void Awake()
    {
        if (!cam) cam = Camera.main;
    }

    void Start()
    {
        // Lock and hide cursor for FPS-style look
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Look();
        ShootRayOnClick();
    }

    void Look()
    {
        // Mouse input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Yaw on the Player (left/right)
        transform.Rotate(Vector3.up, mouseX, Space.World);

        // Pitch on the Camera (up/down), clamped
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -pitchClamp, pitchClamp);
        cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void ShootRayOnClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, hitMask, QueryTriggerInteraction.Ignore))
            {
                // Destroy the GameObject the hit collider is attached to
                Destroy(hit.collider.gameObject);
            }
        }
    }
}
