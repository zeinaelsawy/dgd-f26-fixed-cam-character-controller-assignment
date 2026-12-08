using UnityEngine;

public class OrderPuzzle : MonoBehaviour
{
    public DeskDoor door; //The door this puzzle helps open
    public int buttonCount = 3; //How many buttons are in the puzzle

    int nextNumber = 1; //The button Mia has to step on next
    bool solved; //True once the puzzle is finished
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Called by an OrderButton when Mia steps on it
    public void ButtonPressed(int number)
    {
        if (solved)
        {
            return; //Puzzle is finished so buttons do nothing
        }

        if (number == nextNumber) //Mia stepped on the correct button
        {
            nextNumber = nextNumber + 1; //Moves on to the next button
            audioSource.Play(); //Click sound for a correct step
        }
        else //Mia stepped on the wrong button
        {
            nextNumber = 1; //Starts the order again
        }

        if (nextNumber > buttonCount) //Every button was stepped on in order
        {
            solved = true;
            door.DeskPlaced(); //Counts this puzzle towards opening the door
        }
    }
}
