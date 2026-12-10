using UnityEngine;

//A door that sinks into the floor when Mia walks up to it and rises again when she leaves (unless it is locked)
public class SlidingDoor : MonoBehaviour
{
    public Transform mia; //Who the door opens for
    public bool locked; //A locked door never opens. Untick this to make the room playable
    public float openDistance = 3.5f; //How close Mia must be for the door to open, in metres
    public float slideSpeed = 6.0f; //How fast the door moves, in metres per second

    Vector3 closedPosition; //Where the door sits when it is shut
    Vector3 openPosition; //Where the door sits when it is fully sunk

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.down * (transform.localScale.y + 0.05f); //Just below the floor

        if (mia == null)
        {
            mia = FindFirstObjectByType<MiaController>().transform;
        }
    }

    void Update()
    {
        Vector3 toMia = mia.position - closedPosition;
        toMia.y = 0; //Only the distance along the floor matters

        bool open = !locked && toMia.magnitude < openDistance;
        Vector3 target = open ? openPosition : closedPosition;
        transform.position = Vector3.MoveTowards(transform.position, target, slideSpeed * Time.deltaTime);
    }
}
