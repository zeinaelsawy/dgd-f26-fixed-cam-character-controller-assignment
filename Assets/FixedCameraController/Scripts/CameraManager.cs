using UnityEngine;
using UnityEngine.InputSystem;

//Picks the camera from the floor under Mia. A room floor shows that room's fixed camera, a hallway floor shows what Mia sees
//Floors without a CameraFloor script (like the start room) still use the old camera zones
public class CameraManager : MonoBehaviour
{
    public MiaController mia; //The character the cameras keep track of
    public Transform firstPersonCamera; //Mia's eyes, used in the hallway

    public float hallwayDelay = 0.25f; //How long Mia must be in the hallway before first person starts, in seconds
    public float mouseSensitivity = 0.1f; //How fast the mouse turns the view
    public float stickSensitivity = 150.0f; //How fast the right stick turns the view, in degrees per second

    public Transform activeCamera { get; private set; } //The camera that is on screen right now

    Transform lastFixedCamera; //The fixed camera that was on screen before first person started
    float hallwayTimer; //How long Mia has been in the hallway
    float turn; //Where the first person view is facing, left and right
    float tilt; //Where the first person view is facing, up and down

    void Start()
    {
        activeCamera = mia.cameraTransform; //The camera the game starts on
        firstPersonCamera.gameObject.SetActive(false);
    }

    void Update()
    {
        CameraFloor floor = FloorUnderMia();
        bool inHallway = floor != null && floor.firstPerson;
        hallwayTimer = inHallway ? hallwayTimer + Time.deltaTime : 0;

        if (inHallway)
        {
            if (hallwayTimer > hallwayDelay && activeCamera != firstPersonCamera) StartFirstPerson();
        }
        else if (floor != null) //A room floor with its own camera
        {
            if (activeCamera != floor.floorCamera.transform) Show(floor.floorCamera.transform);
        }
        else //A floor with no CameraFloor script, like the start room
        {
            if (activeCamera == firstPersonCamera && lastFixedCamera != null) Show(lastFixedCamera); //Back from the hallway
            CheckZones();
        }

        if (floor != null) ForgetZones();

        if (activeCamera == firstPersonCamera)
        {
            Look();
            mia.cameraTransform = activeCamera; //Mia always walks the way she is looking
        }
        else if (mia.move == Vector2.zero) //When no move key is pressed
        {
            mia.cameraTransform = activeCamera; //Measure the controls from the camera on screen
        }
    }

    //Looks straight down from Mia for the nearest floor that has a CameraFloor script. Works while she is jumping too
    CameraFloor FloorUnderMia()
    {
        RaycastHit[] hits = Physics.RaycastAll(mia.transform.position, Vector3.down, 50, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide); //Room floors are triggers, so they are included
        CameraFloor nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (RaycastHit hit in hits)
        {
            CameraFloor floor = hit.collider.GetComponentInParent<CameraFloor>();

            if (floor != null && hit.distance < nearestDistance)
            {
                nearest = floor;
                nearestDistance = hit.distance;
            }
        }

        return nearest;
    }

    //The old way: a camera zone switches the camera when Mia walks into it
    void CheckZones()
    {
        Vector3 miaPosition = mia.transform.position;

        for (int i = 0; i < CameraZone.all.Count; i++) //Goes through every camera zone
        {
            CameraZone zone = CameraZone.all[i];
            bool inside = zone.Contains(miaPosition);

            if (inside && !zone.miaInside) //Mia has just arrived in this zone
            {
                Show(zone.zoneCamera.transform);
            }

            zone.miaInside = inside;
        }
    }

    //Zones are ignored while a floor is choosing the camera, so they count as new when Mia comes back
    void ForgetZones()
    {
        for (int i = 0; i < CameraZone.all.Count; i++)
        {
            CameraZone.all[i].miaInside = false;
        }
    }

    void StartFirstPerson()
    {
        lastFixedCamera = activeCamera;

        Vector3 velocity = mia.rb.linearVelocity;
        velocity.y = 0;

        if (velocity.magnitude > 0.1f)
        {
            turn = Mathf.Atan2(velocity.x, velocity.z) * Mathf.Rad2Deg; //Faces the way Mia was walking
        }

        tilt = 0;
        Show(firstPersonCamera);
    }

    //Turns the first person view with the mouse or the right stick
    void Look()
    {
        Vector2 look = Vector2.zero;
        if (Mouse.current != null) look += Mouse.current.delta.ReadValue() * mouseSensitivity;
        if (Gamepad.current != null) look += Gamepad.current.rightStick.ReadValue() * stickSensitivity * Time.deltaTime;

        turn = turn + look.x;
        tilt = Mathf.Clamp(tilt - look.y, -80, 80); //Stops the view flipping over
        firstPersonCamera.rotation = Quaternion.Euler(tilt, turn, 0);
    }

    void Show(Transform newCamera)
    {
        activeCamera.gameObject.SetActive(false); //Switches old camera off
        newCamera.gameObject.SetActive(true); //Switches new camera on
        activeCamera = newCamera; //Remembers which camera is on screen
        Cursor.lockState = newCamera == firstPersonCamera ? CursorLockMode.Locked : CursorLockMode.None; //Hides the mouse pointer in first person
    }
}

