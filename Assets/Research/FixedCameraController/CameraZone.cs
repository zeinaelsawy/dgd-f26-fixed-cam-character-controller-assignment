using UnityEngine;

// Put this on an invisible box with a collider set to "Is Trigger".
// When Mia walks into the box, the picture cuts to this zone's camera.
public class CameraZone : MonoBehaviour
{
    // The fixed camera that should show this zone. Drag it here in the Inspector.
    public Camera zoneCamera;

    // Unity calls this when something with a collider enters this trigger box.
    void OnTriggerEnter(Collider other)
    {
        // Ask the thing that entered whether it is Mia, like the course did with PlayerController.
        // Boxes and desks can also enter the zone, and for those this gives null.
        MiaController mia = other.GetComponent<MiaController>();

        // Only if it really was Mia...
        if (mia != null)
        {
            // ...tell her script to cut to this zone's camera.
            mia.ChangeCamera(zoneCamera.transform);
        }
    }
}
