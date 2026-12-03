using UnityEngine;

// Put this on a small trigger box that marks where a desk should go.
// It remembers whether a desk is standing on the spot right now.
public class DeskSpot : MonoBehaviour
{
    // True while a desk is on this spot. It is public so DeskGoal can read it,
    // and so it shows as a tick box in the Inspector while testing.
    public bool hasDesk;

    // The desk that is standing on this spot right now. null means "none".
    Grabbable deskOnSpot;

    // Unity calls this when something enters this trigger box.
    void OnTriggerEnter(Collider other)
    {
        // Ask the thing that entered whether it is a grabbable object (a desk).
        Grabbable desk = other.GetComponent<Grabbable>();

        // NEW: other.isTrigger tells us if the collider that entered is itself a trigger.
        // A desk has two colliders: its solid body and its bigger "grab zone" trigger.
        // We only count the solid body, so the desk must really be standing on the spot.
        if (desk != null && !other.isTrigger && deskOnSpot == null)
        {
            // Remember the desk and tick the box.
            deskOnSpot = desk;
            hasDesk = true;
        }
    }

    // Unity calls this when something leaves this trigger box.
    void OnTriggerExit(Collider other)
    {
        // Ask the thing that left whether it is a grabbable object.
        Grabbable desk = other.GetComponent<Grabbable>();

        // If it is the same desk we remembered, and it was its solid body that left...
        if (desk != null && !other.isTrigger && desk == deskOnSpot)
        {
            // ...forget it and untick the box.
            deskOnSpot = null;
            hasDesk = false;
        }
    }
}
