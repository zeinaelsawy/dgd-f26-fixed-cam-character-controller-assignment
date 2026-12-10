using UnityEngine;
using UnityEngine.InputSystem;

public class RhythmPuzzle : MonoBehaviour
{
    public InputAction PressAction; //The key Mia presses in rhythm
    public DeskDoor door; //The door this puzzle helps open
    public GameObject beatLight; //Blinks to show the speed

    public float beatTime = 1.0f; //Seconds between two presses
    public float allowedError = 0.25f; //How early or late a press can be
    public int pressesNeeded = 4; //Good presses in a row to win

    int goodPresses; //Good presses in a row so far
    float timeSincePress; //Seconds since the last press
    float beatTimer; //Counts up to beatTime for the blinking light
    bool miaInside; //True while Mia stands on the pad
    bool solved; //True once the puzzle is finished
    AudioSource audioSource;

    void Start()
    {
        PressAction.Enable();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (solved)
        {
            return; //Puzzle is finished so nothing else happens
        }

        beatTimer = beatTimer + Time.deltaTime;
        if (beatTimer >= beatTime)
        {
            beatTimer = 0; //Starts the next beat
        }
        beatLight.SetActive(beatTimer < 0.2f); //Light is on only at the start of each beat

        timeSincePress = timeSincePress + Time.deltaTime;

        if (miaInside && PressAction.WasPressedThisFrame())
        {
            float error = Mathf.Abs(timeSincePress - beatTime); //How far off the press was (Abs removes the minus sign)

            if (goodPresses > 0 && error < allowedError)
            {
                goodPresses = goodPresses + 1; //Pressed at the right speed
            }
            else
            {
                goodPresses = 1; //Too fast or too slow so this counts as a first press
            }

            timeSincePress = 0; //Starts timing the next press
            audioSource.Play(); //Click sound for every press

            if (goodPresses == pressesNeeded)
            {
                solved = true;
                beatLight.SetActive(true); //Light stays on to show it is solved
                door.DeskPlaced(); //Counts this puzzle towards opening the door
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        MiaController mia = other.GetComponent<MiaController>(); //Checks if Mia stepped on the pad

        if (mia != null)
        {
            miaInside = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        MiaController mia = other.GetComponent<MiaController>(); //Checks if Mia left the pad

        if (mia != null)
        {
            miaInside = false;
            goodPresses = 0; //Leaving the pad starts the count again
        }
    }
}
