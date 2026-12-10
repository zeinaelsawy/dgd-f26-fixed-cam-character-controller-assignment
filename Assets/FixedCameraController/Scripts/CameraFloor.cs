using UnityEngine;

//Put this on a floor. While Mia is above that floor, the game shows this floor's camera
public class CameraFloor : MonoBehaviour
{
    public Camera floorCamera; //The fixed camera for the room this floor belongs to
    public bool firstPerson; //Tick this for hallway floors: the game shows what Mia sees instead
}
