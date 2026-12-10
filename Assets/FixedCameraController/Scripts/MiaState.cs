using UnityEngine;

//The parent of every state. Holds the code all states share
public abstract class MiaState
{
    protected MiaController mia; //The Mia this state belongs to

    public MiaState(MiaController mia) { this.mia = mia; }

    public virtual void Enter() { } //Runs once when the state starts
    public virtual void Exit() { } //Runs once when the state ends
    protected virtual void OnTick() { } //Runs every frame while in the state
    protected virtual void OnFixedTick() { SetHorizontalVelocity(MoveDirection() * mia.walkSpeed); } //Runs every physics step

    //Runs once at the start of the game
    public void Setup()
    {
        mia.MoveAction.Enable(); mia.JumpAction.Enable(); mia.DashAction.Enable(); mia.GrabAction.Enable();
        mia.rb = mia.GetComponent<Rigidbody>();
    }

    //Runs every frame, whatever the state
    public void Tick()
    {
        mia.move = mia.MoveAction.ReadValue<Vector2>();
        if (mia.dashCooldownTimer > 0) mia.dashCooldownTimer -= Time.deltaTime;
        OnTick();
    }

    //Runs every physics step, whatever the state
    public void FixedTick()
    {
        //Shoots an invisible line down from Mia's center to check if on the ground
        mia.isGrounded = Physics.SphereCast(mia.transform.position, 0.3f, Vector3.down, out _, mia.groundCheckDistance - 0.3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore); //A wide check, so a thin gap in the floor does not count as leaving the ground
        OnFixedTick();
    }

    //Walk direction that is relative to the camera, flat on the floor
    protected Vector3 MoveDirection()
    {
        Vector3 forward = mia.cameraTransform.forward, right = mia.cameraTransform.right;
        forward.y = 0; right.y = 0;
        return forward.normalized * mia.move.y + right.normalized * mia.move.x;
    }

    //Sets Mia's sideways speed and leaves gravity alone
    protected void SetHorizontalVelocity(Vector3 velocity)
    {
        velocity.y = mia.rb.linearVelocity.y;
        mia.rb.linearVelocity = velocity;
    }

    protected void SetVerticalSpeed(float y)
    {
        mia.rb.linearVelocity = new Vector3(mia.rb.linearVelocity.x, y, mia.rb.linearVelocity.z);
    }
}
