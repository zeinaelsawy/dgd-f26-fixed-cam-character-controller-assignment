using UnityEngine;
using UnityEngine.InputSystem;

// Moves Mia (a capsule with a Rigidbody) relative to a fixed camera.
// Stage 1: walking. Stage 2: jumping (short on tap, long on hold). Stage 3: dashing.
// Stage 4: grabbing objects that have the Grabbable script, to push and pull them.
// Stage 5: cutting between fixed cameras without the controls flipping mid-step.
public class MiaController : MonoBehaviour
{
    // The move input (WASD / arrows / left stick). Bind it in the Inspector, like in Robot Repair.
    public InputAction MoveAction;

    // The jump button (for example Space). Bind it in the Inspector.
    public InputAction JumpAction;

    // The dash button (for example Left Shift). Bind it in the Inspector.
    public InputAction DashAction;

    // The grab button (for example E). Hold it next to a Grabbable object. Bind it in the Inspector.
    public InputAction GrabAction;

    // The fixed camera that "up" is measured from. Drag the starting camera here in the Inspector.
    // After a camera cut this keeps pointing at the OLD camera until the move keys are released.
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

    // How fast Mia moves during a dash, in metres per second.
    public float dashSpeed = 12.0f;

    // How long one dash lasts, in seconds. Dash distance is roughly dashSpeed x dashDuration.
    public float dashDuration = 0.2f;

    // How long Mia must wait after starting a dash before she can dash again, in seconds.
    public float dashCooldown = 1.0f;

    // The 3D Rigidbody on Mia. (The course used Rigidbody2D; this is the 3D version.)
    Rigidbody rb;

    // The latest input we read: x is left/right, y is up/down. Each is between -1 and 1.
    Vector2 move;

    // True while Mia is standing on something.
    bool isGrounded;

    // Notes that Update leaves for FixedUpdate: "please start a jump" and "please cut the jump".
    bool jumpRequested;
    bool jumpCutRequested;

    // Another note for FixedUpdate: "please start a dash".
    bool dashRequested;

    // Counts down while Mia is dashing. Above 0 means "dashing right now".
    float dashTimer;

    // Counts down after a dash starts. Above 0 means "not allowed to dash yet".
    float dashCooldownTimer;

    // The direction of the current dash. It is locked in when the dash starts.
    Vector3 dashDirection;

    // The Grabbable object Mia is standing next to right now. null means "none".
    Grabbable nearbyGrabbable;

    // The Rigidbody of that same object, so we can move it.
    Rigidbody nearbyBody;

    // True while Mia is holding on to the nearby object.
    bool isGrabbing;

    // The camera that is drawing the picture right now. After a cut this is the NEW camera,
    // while cameraTransform (used for movement) can still be the old one for a moment.
    Transform viewCameraTransform;

    void Start()
    {
        // Actions do nothing until they are enabled.
        MoveAction.Enable();
        JumpAction.Enable();
        DashAction.Enable();
        GrabAction.Enable();

        // Find the Rigidbody on this same GameObject and remember it.
        rb = GetComponent<Rigidbody>();

        // At the start, the camera we steer by is also the camera showing the picture.
        viewCameraTransform = cameraTransform;
    }

    void Update()
    {
        // Read the input every frame so we never miss a key press.
        move = MoveAction.ReadValue<Vector2>();

        // NEW: delayed camera switch. Only when no move key is held do we start steering by
        // the camera that is on screen. So after a cut, the key Mia was already holding keeps
        // meaning the same direction, and she cannot turn around and walk back by accident.
        if (move == Vector2.zero)
        {
            cameraTransform = viewCameraTransform;
        }

        // NEW: IsPressed is true on every frame while the button is held down.
        // Mia is grabbing if the button is held, there is a grabbable object next to her,
        // she is on the ground, and she is not in the middle of a dash.
        isGrabbing = GrabAction.IsPressed() && nearbyGrabbable != null && isGrounded && dashTimer <= 0;

        // NEW: WasPressedThisFrame is true only on the single frame the button goes down.
        // We only allow a jump to start while Mia is on the ground and not holding an object.
        if (JumpAction.WasPressedThisFrame() && isGrounded && !isGrabbing)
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

        // Count the dash timer down, the same way the course counted down invincibility.
        if (dashTimer > 0)
        {
            dashTimer = dashTimer - Time.deltaTime;
        }

        // Count the cooldown timer down in the same way.
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer = dashCooldownTimer - Time.deltaTime;
        }

        // Start a dash only if: the button was just pressed, the cooldown has finished,
        // a move key is held (a dash needs a direction), and Mia is not holding an object.
        if (DashAction.WasPressedThisFrame() && dashCooldownTimer <= 0 && move != Vector2.zero && !isGrabbing)
        {
            // Leave a note for FixedUpdate to lock in the dash direction.
            dashRequested = true;

            // Start both timers.
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;
        }
    }

    void FixedUpdate()
    {
        // NEW: ground check. A raycast is an invisible line. We shoot one straight down from
        // Mia's centre. If it hits something within groundCheckDistance, she is on the ground.
        // The 4th value means "check the normal set of layers". The 5th value tells the line to
        // pass through trigger boxes (camera zones, grab zones), because those are not ground.
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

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

        // While Mia is holding an object...
        if (isGrabbing)
        {
            // ...she moves at that object's slower speed instead of her walk speed.
            velocity = moveDirection * nearbyGrabbable.moveSpeed;

            // NEW: isKinematic. A kinematic Rigidbody is "locked": physics cannot move it.
            // Desks start locked, so here we unlock the one Mia is holding.
            nearbyBody.isKinematic = false;

            // NEW: push and pull. We give the object the same ground velocity as Mia, so it
            // moves exactly with her: towards it is a push, away from it is a pull.
            Vector3 objectVelocity = velocity;

            // Keep the object's own up/down speed so gravity still works on it.
            objectVelocity.y = nearbyBody.linearVelocity.y;

            // Move the object.
            nearbyBody.linearVelocity = objectVelocity;
        }
        // Otherwise, if Mia is next to an object but NOT holding it...
        else if (nearbyBody != null)
        {
            // ...lock it again, so it stops dead and cannot be shoved by walking into it.
            nearbyBody.isKinematic = true;
        }

        // If Update asked for a dash...
        if (dashRequested)
        {
            // NEW: lock in the direction Mia is moving right now. ".normalized" gives a copy
            // of the arrow that is exactly 1 long, so every dash has the same speed.
            dashDirection = moveDirection.normalized;

            // Tear up the note so the direction is only locked in once.
            dashRequested = false;
        }

        // While the dash timer is running, ignore walking and move fast in the locked direction.
        if (dashTimer > 0)
        {
            velocity = dashDirection * dashSpeed;
        }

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

    // CameraZone calls this when Mia walks into a zone. It is public so another script can
    // call it, like ChangeHealth in the course.
    public void ChangeCamera(Transform newCamera)
    {
        // NEW: SetActive(false) switches a whole GameObject off. A camera that is off draws nothing.
        viewCameraTransform.gameObject.SetActive(false);

        // Switch the new camera's GameObject on, so it draws the picture. This is the "cut".
        newCamera.gameObject.SetActive(true);

        // Remember which camera is on screen. Notice we do NOT change cameraTransform here:
        // Update does that later, once the move keys are released.
        viewCameraTransform = newCamera;
    }

    // Unity calls this when Mia enters a trigger collider (the 3D version of OnTriggerEnter2D).
    void OnTriggerEnter(Collider other)
    {
        // Ask the thing we touched whether it has the Grabbable script, like the course
        // asked "is this the player?" with GetComponent.
        Grabbable grabbable = other.GetComponent<Grabbable>();

        // If it does, remember it and its Rigidbody.
        if (grabbable != null)
        {
            nearbyGrabbable = grabbable;
            nearbyBody = other.GetComponent<Rigidbody>();
        }
    }

    // NEW: OnTriggerExit is the opposite of OnTriggerEnter. Unity calls it when Mia leaves a trigger.
    void OnTriggerExit(Collider other)
    {
        // Ask the thing we left whether it has the Grabbable script.
        Grabbable grabbable = other.GetComponent<Grabbable>();

        // If it does, and it is the object we remembered, forget it.
        // This also makes Mia let go, because isGrabbing needs a nearby object.
        if (grabbable != null && grabbable == nearbyGrabbable)
        {
            // Lock the object before we forget it, in case Mia was still holding it.
            nearbyBody.isKinematic = true;

            nearbyGrabbable = null;
            nearbyBody = null;
        }
    }
}
