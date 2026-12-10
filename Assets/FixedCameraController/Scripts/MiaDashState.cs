using UnityEngine;

public class MiaDashState : MiaState
{
    Vector3 direction; //The direction of dash

    public MiaDashState(MiaController mia) : base(mia) { }

    public override void Enter()
    {
        direction = MoveDirection().normalized; //Locks current direction
        mia.dashTimer = mia.dashDuration; //Starts timer
        mia.dashCooldownTimer = mia.dashCooldown; //Starts cooldown timer
    }

    protected override void OnTick() { mia.dashTimer -= Time.deltaTime; } //Count down

    protected override void OnFixedTick() { SetHorizontalVelocity(direction * mia.dashSpeed); }
}