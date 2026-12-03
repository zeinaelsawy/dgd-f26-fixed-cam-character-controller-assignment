using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MiaController : MonoBehaviour
{

    //Input Variables
    public InputAction MoveAction; //WASD or arrows
    public InputAction JumpAction; //Space
    public InputAction DashAction; //Left Shift
    public InputAction GrabAction; //E
    Vector2 move; //The latest input for moving 


    //Camera Variables
    public Transform cameraTransform; //The camera Mia steers by
    Transform viewCameraTransform; //The camera that is on screen right now


    //Walk Variables
    public float walkSpeed = 4.0f; //How fast Mia walks
    Rigidbody rb; 


    //Jump Variables
    public float jumpSpeed = 5.0f; //Upward speed of jump
    public float jumpCutMultiplier = 0.5f; //Upward speed multiplied for long jump
    public float groundCheckDistance = 1.1f; //How far below Mia's centre we look for ground (in order to jump)
    bool isGrounded; //On the ground
    bool jumpRequested; //Update to FixedUpdate - start jump
    bool jumpCutRequested; //Update to FixedUpdate - cut jump short


    //Dash Variables
    public float dashSpeed = 12.0f; //How fast Mia moves when dashing
    public float dashDuration = 0.2f; //How long one dash lasts
    public float dashCooldown = 1.0f; //Dash cool down
    bool dashRequested; //Update to FixedUpdate - start dash
    float dashTimer; //Count down for dashing
    float dashCooldownTimer; //Count down after a dash 
    Vector3 dashDirection; //The direction of dash


    //Grab Variables
    Grabbable nearbyGrabbable; //The grabbable object next to Mia (NULL means no)
    Rigidbody nearbyBody;
    bool isGrabbing; //True while Mia is holding object


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoveAction.Enable();
        JumpAction.Enable();
        DashAction.Enable();
        GrabAction.Enable();

        rb = GetComponent<Rigidbody>(); //Rigidbody component in unity
        viewCameraTransform = cameraTransform; //The direction of the character and position of the camera are in sync
    }

    // Update is called once per frame
    void Update()
    {
        move = MoveAction.ReadValue<Vector2>();

        if (move == Vector2.zero) //When no move key is pressed
        {
            cameraTransform = viewCameraTransform; //Measure the controls from the camera on screen
        }

        isGrabbing = GrabAction.IsPressed() && nearbyGrabbable != null && isGrounded && dashTimer <= 0; //Grabbing condition

        if (JumpAction.WasPressedThisFrame() && isGrounded && !isGrabbing) //Jumping condition
        {
            jumpRequested = true; //Sends to FixedUpdate for jump physics
        }

        if (JumpAction.WasReleasedThisFrame()) //Letting go of jump button
        {
            jumpCutRequested = true; //Sends to FixedUpdate for jump physics
        }

        if (dashTimer > 0) //Dash
        {
            dashTimer = dashTimer - Time.deltaTime; //Count down
        }

        if (dashCooldownTimer > 0) //Cooldown running
        {
            dashCooldownTimer = dashCooldownTimer - Time.deltaTime; //Count down
        }

        if (DashAction.WasPressedThisFrame() && dashCooldownTimer <= 0 && move != Vector2.zero && !isGrabbing) //Dash conditions
        {
            dashRequested = true; //Sends to FixedUpdate for dash physics
            dashTimer = dashDuration; //Starts timer
            dashCooldownTimer = dashCooldown; //Starts cooldown timer
        }
    }

    // FixedUpdate is called once per physics step
    void FixedUpdate()
    {
        //Shoots an invisible line down from Mia's center to check if on the ground
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        Vector3 cameraForward = cameraTransform.forward; 
        cameraForward.y = 0;
        cameraForward.Normalize();

        /*
         * The camera is looking down at the room. I take the direction it's facing, lay it flat 
         * on the floor, and that becomes 'forward' for Mia. I do the same for 'right'. 
         * So W or UP always walks her away from the camera and D or RIGHT always walks her to the 
         * right of the screen, wherever the camera is.
         */

        Vector3 cameraRight = cameraTransform.right; 
        cameraRight.y = 0; 
        cameraRight.Normalize(); 

        Vector3 moveDirection = cameraForward * move.y + cameraRight * move.x; //Walk direction that is relative to the camera
        Vector3 velocity = moveDirection * walkSpeed; //Direction x speed = velocity

        if (isGrabbing) //Holding an object
        {
            velocity = moveDirection * nearbyGrabbable.moveSpeed; //Mias speed is the same as the object speed
            nearbyBody.isKinematic = false; //Unlocks object (static unless actively grabbing)

            Vector3 objectVelocity = velocity; //Equal velocity for push and pull
            objectVelocity.y = nearbyBody.linearVelocity.y; //Ensures gravity works on object
            nearbyBody.linearVelocity = objectVelocity; //Moves object
        }
        else if (nearbyBody != null) //Next to an object but not holding it
        {
            nearbyBody.isKinematic = true; //Locks object so it cannot be shoved
        }

        if (dashRequested)
        {
            dashDirection = moveDirection.normalized; //Locks current direction
            dashRequested = false; //Turns flag off
        }

        if (dashTimer > 0) 
        {
            velocity = dashDirection * dashSpeed; 
        }

        velocity.y = rb.linearVelocity.y; //Ensures Mia's gravity still works

        if (jumpRequested)
        {
            velocity.y = jumpSpeed; //Launches Mia
            jumpRequested = false; //Turns flag off (no double jump)
            jumpCutRequested = false; //False until otherwise triggered
        }

        if (jumpCutRequested) //Jump button was released
        {
            if (velocity.y > 0)
            {
                velocity.y = velocity.y * jumpCutMultiplier; //SLows upward speed for shorter jump
            }

            jumpCutRequested = false; //Turns flag off
        }

        rb.linearVelocity = velocity; 
    }

    // CameraZone calls this when Mia walks into a zone
    public void ChangeCamera(Transform newCamera)
    {
        viewCameraTransform.gameObject.SetActive(false); //Switches old camera off
        newCamera.gameObject.SetActive(true); //Switches new camera on
        viewCameraTransform = newCamera; //Remembers which camera is on screen
    }

    // Called when Mia enters a trigger collider
    void OnTriggerEnter(Collider other)
    {
        Grabbable grabbable = other.GetComponent<Grabbable>(); //Checks if grabbable

        if (grabbable != null) //The object is grabbable (NULL means no)
        {
            nearbyGrabbable = grabbable; //Remembers the object
            nearbyBody = other.GetComponent<Rigidbody>(); 
        }
    }

    // Triggering collider
    void OnTriggerExit(Collider other)
    {
        Grabbable grabbable = other.GetComponent<Grabbable>(); //Checks if it was grabbable

        if (grabbable != null && grabbable == nearbyGrabbable) //Far away from the object we were grabbing before
        {
            nearbyBody.isKinematic = true; //Locks the object 
            nearbyGrabbable = null; //Forget object
            nearbyBody = null; 
        }
    }
}