using UnityEngine;

//Put this on Mia's model. It plays the animation for Mia's state, turns the model to face where she is going, and hides it in first person
public class MiaAnimator : MonoBehaviour
{
    public MiaController mia; //Whose state the model follows
    public CameraManager cameras; //Knows when the game is in first person
    public float turnSpeed = 720f; //How fast the model turns, in degrees per second
    public float blendTime = 0.1f; //How long it takes to blend from one animation to the next, in seconds

    Animator animator;
    Renderer[] parts; //Every visible piece of the model
    string playing; //The animation that is playing right now

    void Start()
    {
        animator = GetComponent<Animator>();
        parts = GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        string wanted = AnimationFor(mia.stateName);
        if (wanted != playing) //Mia started doing something else
        {
            playing = wanted;
            animator.CrossFadeInFixedTime(playing, blendTime);
        }

        Turn();

        bool firstPerson = cameras.activeCamera == cameras.firstPersonCamera;
        foreach (Renderer part in parts) part.enabled = !firstPerson; //The camera is inside her head, so the model is hidden
    }

    //Picks the animation name (as written in the Animator window) for one of Mia's states
    string AnimationFor(string state)
    {
        switch (state)
        {
            case "MiaWalkState": return "Walk";
            case "MiaJumpState": return "Jump";
            case "MiaFallState": return "Fall";
            case "MiaDashState": return "Dash";
            case "MiaGrabState": return mia.move != Vector2.zero ? "Grab" : "Idle"; //Stands still while holding a desk without moving
            default: return "Idle";
        }
    }

    //Turns the model to face the way Mia is moving, or the desk she is holding
    void Turn()
    {
        Vector3 direction = mia.rb.linearVelocity;
        if (mia.stateName == "MiaGrabState" && mia.nearbyBody != null) direction = mia.nearbyBody.position - mia.transform.position;
        direction.y = 0;

        if (direction.magnitude < 0.1f) return; //Standing still keeps the way she was facing

        Quaternion facing = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, turnSpeed * Time.deltaTime);
    }
}