using UnityEngine;
using UnityEngine.InputSystem;

// Moves Mia (a capsule with a Rigidbody) relative to a fixed camera.
// Stage 1: walking. Stage 2: jumping (short on tap, long on hold).
public class MiaController : MonoBehaviour
{
    // The move input (WASD / arrows / left stick). Bind it in the Inspector, like in Robot Repair.
    public InputAction MoveAction;

    // The jump button (for example Space). Bind it in the Inspector.
    public InputAction JumpAction;

    // The fixed camera that "up" is measured from. Drag the camera here in the Inspector.
    public Transform cameraTransform;

    // How fast Mia walks, in metres per second.
    public float walkSpeed = 4.0f;

    // How fast Mia moves upwards at the very start of a jump, in metres per second.
    public float jumpSpeed = 5.0f;

    // When the jump button is released early, the upward speed is multiplied by this.
    // 0.5 keeps half of it. 1 means "no cut". 0 means "stop rising immediately".
    public float jumpCutMultiplier = 0.5f;

    // How far below Mia's centre we look for ground. The capsule's centre is 1 metre
    // above its feet, so this must be a little more than 1.
    public float groundCheckDistance = 1.1f;

    // The 3D Rigidbody on Mia. (The course used Rigidbody2D; this is the 3D version.)
    Rigidbody rb;

    // The latest input we read: x is left/right, y is up/down. Each is between -1 and 1.
    Vector2 move;

    // True while Mia is standing on something.
    bool isGrounded;

    // Notes that Update leaves for FixedUpdate: "please start a jump" and "please cut the jump".
    bool jumpRequested;
    bool jumpCutRequested;

    void Start()
    {
        // Actions do nothing until they are enabled.
        MoveAction.Enable();
        JumpAction.Enable();

        // Find the Rigidbody on this same GameObject and remember it.
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Read the input every frame so we never miss a key press.
        move = MoveAction.ReadValue<Vector2>();

        // NEW: WasPressedThisFrame is true only on the single frame the button goes down.
        // We only allow a jump to start while Mia is on the ground.
        if (JumpAction.WasPressedThisFrame() && isGrounded)
        {
            // Leave a note for FixedUpdate, because only FixedUpdate should touch the Rigidbody.
            jumpRequested = true;
        }

        // NEW: WasReleasedThisFrame is true only on the single frame the button is let go.
        if (JumpAction.WasReleasedThisFrame())
        {
            // Leave a note for FixedUpdate to cut the jump short.
            jumpCutRequested = true;
        }
    }

    void FixedUpdate()
    {
        // NEW: ground check. A raycast is an invisible line. We shoot one straight down from
        // Mia's centre. If it hits something within groundCheckDistance, she is on the ground.
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);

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

        // If Update asked for a jump...
        if (jumpRequested)
        {
            // NEW: jumping. We replace the up/down speed with a fixed upward speed.
            // Gravity then slows her down, stops her at the top, and pulls her back.
            velocity.y = jumpSpeed;

            // Tear up the note so the jump only happens once.
            jumpRequested = false;

            // Forget any old "cut" note, so it cannot cut this brand new jump.
            jumpCutRequested = false;
        }

        // If Update said the jump button was released...
        if (jumpCutRequested)
        {
            // NEW: variable jump height. If Mia is still moving up (y speed above 0), we shrink
            // that upward speed. She reaches the top sooner, so a tap gives a lower jump.
            if (velocity.y > 0)
            {
                velocity.y = velocity.y * jumpCutMultiplier;
            }

            // Tear up the note so the cut only happens once.
            jumpCutRequested = false;
        }

        // NEW: we set the Rigidbody's velocity instead of using MovePosition like the course did.
        // MovePosition would overwrite Mia's height every step and fight against gravity.
        rb.linearVelocity = velocity;
    }
}
