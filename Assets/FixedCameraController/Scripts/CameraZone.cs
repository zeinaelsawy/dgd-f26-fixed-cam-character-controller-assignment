using UnityEngine;

public class CameraZone : MonoBehaviour
{
    public Camera zoneCamera; //The fixed camera that should appear

    // Unity calls this when something with a collider enters this trigger box.
    void OnTriggerEnter(Collider other)
    {
        MiaController mia = other.GetComponent<MiaController>(); //Checks if Mia is who entered zone

        if (mia != null)
        {
            mia.ChangeCamera(zoneCamera.transform); //Cuts to the camera zone that should be displayed
        }
    }
}
