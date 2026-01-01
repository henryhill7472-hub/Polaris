using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class RealPlayerMovement : MonoBehaviour
{
    public float walkSpeed = 6f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private Vector3 velocity;

    // Makes walking feel real (no sliding)
    private Vector3 currentVelocity;
    public float acceleration = 20f;
    public float deceleration = 30f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 input = (transform.right * x + transform.forward * z).normalized;

        Vector3 targetVelocity = input * walkSpeed;

        // Smooth start + smooth stop
        if (input.magnitude > 0.1f)
        {
            // accelerating
            currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, acceleration * Time.deltaTime);
        }
        else
        {
            // decelerating instantly (no sliding)
            currentVelocity = Vector3.Lerp(currentVelocity, Vector3.zero, deceleration * Time.deltaTime);
        }

        // Apply movement
        controller.Move(currentVelocity * Time.deltaTime);

        // gravity
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
