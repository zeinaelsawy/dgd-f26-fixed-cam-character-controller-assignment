using UnityEngine;

public class DeskDoor : MonoBehaviour
{

    //Desk Variables
    public int desksNeeded = 3;// How many desks must be placed before the doorway opens
    int desksPlaced;// How many desks have been placed so far. It starts at 0


    //Wall Variables
    public float slideSpeed = 3.0f; // How fast the wall sinks, in metres per second
    public float slideTime = 2.0f; // How long the wall keeps sinking, in seconds. Distance moved = slideSpeed x slideTime.
    float slideTimer; // Counts down while the wall is sinking. Above 0 means "still moving"


    public void DeskPlaced()
    {
        
        desksPlaced = desksPlaced + 1; 
        if (desksPlaced == desksNeeded)
        {
            slideTimer = slideTime; //Starts timer
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        if (slideTimer > 0) //Timer running
        {
            slideTimer = slideTimer - Time.deltaTime; //Count down
            transform.position = transform.position + Vector3.down * slideSpeed * Time.deltaTime; // Moves the object downward at a constant speed, adjusts in terms of frame rate
        }
    }
}
