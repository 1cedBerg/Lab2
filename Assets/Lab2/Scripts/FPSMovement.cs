using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FPSMovement : MonoBehaviour
{
    public CharacterController cc;
    public float moveSpeed = 4.0f;
    public float jumpSpeed = 5.0f;
    public float gravity = -9.81f;

    [HideInInspector] public bool inputLocked;

    float verticalVelocity;

    void Awake()
    {
        if (!cc) cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector3 velocity = Vector3.zero;

        if (!inputLocked)
        {
            // Horizontal
            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
            Vector3 move = (transform.right * input.x + transform.forward * input.y) * moveSpeed;
            velocity.x = move.x;
            velocity.z = move.z;

            // Jump
            if (cc.isGrounded)
            {
                if (verticalVelocity < 0f) verticalVelocity = -2f; // grounded stick
                if (Input.GetKeyDown(KeyCode.Space))
                    verticalVelocity = jumpSpeed;
            }
        }

        // Gravity
        verticalVelocity += gravity * Time.deltaTime;
        velocity.y = verticalVelocity;

        // Move character
        cc.Move(velocity * Time.deltaTime);

        // Reset vertical when grounded
        if (cc.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
    }
}
