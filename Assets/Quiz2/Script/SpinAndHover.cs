using UnityEngine;

public class SpinAndHover : MonoBehaviour
{
    [Header("Rotation Settings")]
    public Vector3 rotationAxis = new Vector3(0f, 1f, 0f);
    public float rotationSpeed = 50f;                      

    [Header("Hover Settings")]
    public float hoverAmplitude = 0.25f;   // How far up/down it moves
    public float hoverFrequency = 1f;      // How fast it bobs

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position; // Remember where it starts
    }

    void Update()
    {
        // Spin
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime, Space.Self);

        // Hover (sin wave)
        float newY = startPos.y + Mathf.Sin(Time.time * hoverFrequency) * hoverAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
