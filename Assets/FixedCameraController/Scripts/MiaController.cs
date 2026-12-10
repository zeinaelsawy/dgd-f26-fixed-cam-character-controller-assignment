using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MiaController : MonoBehaviour
{
    //Input Variables
    public InputAction MoveAction, JumpAction, DashAction, GrabAction;
    public Vector2 move { get; set; } //The latest input for moving

    //Camera Variables
    public Transform cameraTransform; //The camera Mia steers by

    //Movement Variables
    public float walkSpeed = 4.0f, jumpSpeed = 5.0f, jumpCutMultiplier = 0.5f, groundCheckDistance = 1.1f;
    public float dashSpeed = 12.0f, dashDuration = 0.2f, dashCooldown = 1.0f;
    public Rigidbody rb { get; set; }
    public bool isGrounded { get; set; }
    public float dashTimer { get; set; } //Count down for dashing
    public float dashCooldownTimer { get; set; } //Count down after a dash

    //Grab Variables
    public Grabbable nearbyGrabbable { get; set; } //The grabbable object next to Mia (NULL means no)
    public Rigidbody nearbyBody { get; set; }

    //State Variables
    public MiaState idle, walk, jump, fall, dash;
    public MiaGrabState grab;
    public string stateName; //Shows the current state in the Inspector
    MiaState current;

    void Start()
    {
        idle = new MiaIdleState(this); walk = new MiaWalkState(this); jump = new MiaJumpState(this);
        fall = new MiaFallState(this); dash = new MiaDashState(this); grab = new MiaGrabState(this);
        idle.Setup(); //Switches on the inputs and finds the Rigidbody and camera
        ChangeState(idle);
    }

    void Update() { current.Tick(); Transitions(); }
    void FixedUpdate() { current.FixedTick(); }

    //Every rule for moving from one state to another lives here
    void Transitions()
    {
        bool moving = move != Vector2.zero;
        bool canGrab = GrabAction.IsPressed() && nearbyGrabbable != null && nearbyBody != null && isGrounded;
        bool canDash = DashAction.WasPressedThisFrame() && dashCooldownTimer <= 0 && moving;

        if (current == dash)
        {
            if (dashTimer <= 0) ChangeState(isGrounded ? idle : fall); //Dash finished
        }
        else if (current == grab)
        {
            if (!canGrab) ChangeState(idle); //Let go, lost the object or left the ground
        }
        else if (canDash) ChangeState(dash); //Works on the ground and in the air
        else if (current == jump)
        {
            if (rb.linearVelocity.y <= 0) ChangeState(fall); //Reached the top
        }
        else if (current == fall)
        {
            if (isGrounded) ChangeState(idle); //Landed
        }
        else if (!isGrounded) ChangeState(fall); //Walked off an edge
        else if (JumpAction.WasPressedThisFrame()) ChangeState(jump);
        else if (canGrab) ChangeState(grab);
        else if (moving && current == idle) ChangeState(walk);
        else if (!moving && current == walk) ChangeState(idle);
    }

    void ChangeState(MiaState next)
    {
        if (current != null) current.Exit();
        current = next;
        stateName = next.GetType().Name;
        current.Enter();
    }

    //Unity only sends these to a script on Mia, so they are passed straight on
    void OnTriggerEnter(Collider other) { grab.TriggerEnter(other); }
    void OnTriggerExit(Collider other) { grab.TriggerExit(other); }
}