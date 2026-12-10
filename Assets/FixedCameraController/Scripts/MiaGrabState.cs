using UnityEngine;

public class MiaGrabState : MiaState
{
    const float lift = 0.04f; //How far a held object is raised off the floor, in metres

    bool holding; //True while Mia is holding an object
    bool lifted; //True while the held object is raised off the floor
    float reach; //How far the object may get from Mia before she loses it

    public MiaGrabState(MiaController mia) : base(mia) { }

    public override void Enter()
    {
        holding = true;
        reach = Vector3.Distance(mia.transform.position, mia.nearbyBody.position) + 0.5f;

        mia.nearbyBody.isKinematic = false; //Unlocks object (static unless actively grabbing)
        mia.nearbyBody.useGravity = false; //A held object is carried, it does not rest on the floor
        mia.nearbyBody.position += Vector3.up * lift; //Raised slightly so it cannot catch on the edges where floors meet
        lifted = true;
    }

    public override void Exit()
    {
        holding = false;
        PutDown();
    }

    protected override void OnFixedTick()
    {
        if (mia.nearbyBody == null) return;

        if (mia.nearbyGrabbable == null) //The desk was locked onto its spot (DeskTarget removed its Grabbable)
        {
            lifted = false; //DeskTarget already placed it exactly, so it must not be lowered again
            PutDown();
            return;
        }

        if (Vector3.Distance(mia.transform.position, mia.nearbyBody.position) > reach) //The object got left behind
        {
            PutDown();
            mia.nearbyGrabbable = null; //Forget object
            mia.nearbyBody = null;
            return;
        }

        Vector3 velocity = MoveDirection() * mia.nearbyGrabbable.moveSpeed; //Mia moves at the object's speed
        SetHorizontalVelocity(velocity);
        mia.nearbyBody.linearVelocity = velocity; //Moves object (level, because it is being carried)
    }

    //Mia touched a trigger collider
    public void TriggerEnter(Collider other)
    {
        if (holding) return; //Already holding an object, so nothing else can take its place

        Grabbable grabbable = other.GetComponent<Grabbable>(); //Checks if grabbable
        if (grabbable == null) return;

        mia.nearbyGrabbable = grabbable; //Remembers the object
        mia.nearbyBody = other.GetComponent<Rigidbody>();
        if (mia.nearbyBody != null) mia.nearbyBody.isKinematic = true; //Locks object so it cannot be shoved
    }

    //Mia stopped touching a trigger collider
    public void TriggerExit(Collider other)
    {
        if (holding) return; //A held object is only let go by releasing the button or leaving it behind

        Grabbable grabbable = other.GetComponent<Grabbable>();
        if (grabbable == null || grabbable != mia.nearbyGrabbable) return;

        if (mia.nearbyBody != null) mia.nearbyBody.isKinematic = true; //Locks the object
        mia.nearbyGrabbable = null; //Forget object
        mia.nearbyBody = null;
    }

    //Sets the held object back on the floor and locks it
    void PutDown()
    {
        if (mia.nearbyBody == null) return;

        if (lifted) mia.nearbyBody.position -= Vector3.up * lift; //Back down to the floor
        lifted = false;
        mia.nearbyBody.useGravity = true;
        mia.nearbyBody.isKinematic = true; //Locks object so it cannot be shoved
    }
}