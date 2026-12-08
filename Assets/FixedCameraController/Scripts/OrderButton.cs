using UnityEngine;

public class OrderButton : MonoBehaviour
{
    public OrderPuzzle puzzle; //The puzzle this floor button belongs to
    public int number; //This button's place in the order (1 is first)

    void OnTriggerEnter(Collider other)
    {
        MiaController mia = other.GetComponent<MiaController>(); //Checks if Mia stepped on the button

        if (mia != null)
        {
            puzzle.ButtonPressed(number); //Tells the puzzle which button was stepped on
        }
    }
}
