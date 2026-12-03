using UnityEngine;
using UnityEngine.InputSystem;

// Moves Mia (a capsule with a Rigidbody) relative to a fixed camera.
// Stage 1: walking only.
public class MiaController : MonoBehaviour
{
    // The move input (WASD / arrows / left stick). Bind it in the Inspector, like in Robot Repair.
    public InputAction MoveAction;

    // The fixed camera that "up" is measured from. Drag the camera here in the Inspector.
    public Transform cameraTransform;

    // How fast Mia walks, in metres per second.
    public float walkSpeed = 4.0f;

    // The 3D Rigidbody on Mia. (The course used Rigidbody2D; this is the 3D version.)
    Rigidbody rb;

    // The latest input we read: x is left/right, y is up/down. Each is between -1 and 1.
    Vector2 move;

    void Start()
    {
        // Actions do nothing until they are enabled.
        MoveAction.Enable();

        // Find the Rigidbody on this same GameObject and remember it.
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Read the input every frame so we never miss a key press.
        move = MoveAction.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        // NEW: camera-relative vectors. cameraTransform.forward is an arrow pointing where the
        // camera looks. Our camera looks DOWN at the room, so this arrow points into the floor.
        Vector3 cameraForward = cameraTransform.forward;

        // NEW: flattening. Setting y to 0 removes the "downwards" part of the arrow,
        // so it lies flat on the ground and only says "away from the camera".
        cameraForward.y = 0;

        // NEW: Normalize makes the arrow exactly 1 long again. Flattening made it shorter,
        // and a shorter arrow would make Mia walk slower than walkSpeed.
        cameraForward.Normalize();

        // Do the same for the arrow pointing to the right side of the screen.
        Vector3 cameraRight = cameraTransform.right;
        cameraRight.y = 0;
        cameraRight.Normalize();

        // NEW: build the walk direction in the 3D world. Pressing up (move.y) uses the
        // "away from camera" arrow, pressing right (move.x) uses the "screen right" arrow.
        Vector3 moveDirection = cameraForward * move.y + cameraRight * move.x;

        // Direction times speed gives the velocity we want along the ground.
        Vector3 velocity = moveDirection * walkSpeed;

        // NEW: gravity. In 3D, physics pulls Mia down by changing her y velocity for us.
        // We copy the current y velocity back in so that we do not cancel her falling.
        velocity.y = rb.linearVelocity.y;

        // NEW: we set the Rigidbody's velocity instead of using MovePosition like the course did.
        // MovePosition would overwrite Mia's height every step and fight against gravity.
        rb.linearVelocity = velocity;
    }
}
