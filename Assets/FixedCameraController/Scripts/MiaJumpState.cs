public class MiaJumpState : MiaState
{
    public MiaJumpState(MiaController mia) : base(mia) { }

    public override void Enter() { SetVerticalSpeed(mia.jumpSpeed); } //Launches Mia

    protected override void OnTick()
    {
        float upSpeed = mia.rb.linearVelocity.y;

        if (mia.JumpAction.WasReleasedThisFrame() && upSpeed > 0)
        {
            SetVerticalSpeed(upSpeed * mia.jumpCutMultiplier); //Letting go early makes a shorter jump
        }
    }
}