using UnityEngine;

//TEMPORARY test script: put it on Mia. It reports in the Console what happens while she grabs a desk
public class GrabDebug : MonoBehaviour
{
    MiaController mia;
    string lastState;
    float timer;

    void Start() { mia = GetComponent<MiaController>(); }

    void Update()
    {
        if (mia.stateName != lastState) //Mia changed state
        {
            lastState = mia.stateName;
            Debug.Log("GRAB TEST: Mia is now in " + lastState + ", grounded = " + mia.isGrounded + ", desk nearby = " + (mia.nearbyBody != null ? mia.nearbyBody.name : "none"));
        }

        timer -= Time.deltaTime;
        Rigidbody desk = mia.nearbyBody;
        if (lastState != "MiaGrabState" || desk == null || mia.move == Vector2.zero || timer > 0) return;

        Vector3 speed = desk.linearVelocity;
        speed.y = 0;
        if (speed.magnitude > 0.5f) return; //The desk is moving fine

        timer = 0.5f;
        string touching = "";
        Bounds box = new Bounds(desk.position, Vector3.zero);
        foreach (Collider part in desk.GetComponents<Collider>())
        {
            if (!part.isTrigger) box = part.bounds; //The solid part of the desk
        }

        foreach (Collider other in Physics.OverlapBox(box.center, box.extents + Vector3.one * 0.05f, Quaternion.identity, Physics.AllLayers, QueryTriggerInteraction.Ignore))
        {
            if (other.attachedRigidbody == desk || other.GetComponentInParent<MiaController>() != null) continue;
            touching += other.name + (other.transform.parent != null ? " (in " + other.transform.parent.name + ")" : "") + ", ";
        }

        Debug.Log("GRAB TEST: " + desk.name + " is STUCK. Locked = " + desk.isKinematic + ", has Grabbable = " + (mia.nearbyGrabbable != null)
            + ", Mia speed = " + mia.rb.linearVelocity.magnitude.ToString("0.0") + ", freeze settings = " + desk.constraints + ", touching: " + touching);
    }
}