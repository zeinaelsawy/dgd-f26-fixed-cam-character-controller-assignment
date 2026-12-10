using UnityEngine;

public class HintZone : MonoBehaviour
{
    public enum DismissButton { Any, Grab, Jump, Dash } //Which of Mia's buttons gets rid of the hint
    
    //Hint Variables
    public GameObject hint;
    public DismissButton dismissButton = DismissButton.Any; //Any = E, Space or Left Shift (can narrow per zone in the Inspector)

    MiaController miaInZone; //Mia while she is inside the zone (NULL means she is not)

    void Start()
    {
        if (hint != null)
        {
            hint.SetActive(false); //Hint starts hidden until Mia is near
        }
    }

    void Update()
    {
        //Only works while Mia is near the object, uses Mia's own buttons
        if (miaInZone != null && DismissPressed())
        {
            Dismiss();
        }
    }

    bool DismissPressed()
    {
        bool grab = miaInZone.GrabAction.WasPressedThisFrame(); //E
        bool jump = miaInZone.JumpAction.WasPressedThisFrame(); //Space
        bool dash = miaInZone.DashAction.WasPressedThisFrame(); //Left Shift

        switch (dismissButton)
        {
            case DismissButton.Grab: return grab;
            case DismissButton.Jump: return jump;
            case DismissButton.Dash: return dash;
            default: return grab || jump || dash; //Any
        }
    }

    void OnTriggerEnter(Collider other)
    {
        MiaController mia = other.GetComponent<MiaController>(); //Checks if Mia is the object touching

        if (mia != null && hint != null)
        {
            miaInZone = mia; //Remembers Mia so we can read her buttons
            hint.SetActive(true); //Shows the text
        }
    }

    void OnTriggerExit(Collider other)
    {
        MiaController mia = other.GetComponent<MiaController>(); //Checks if Mia is no longer touching object

        if (mia != null)
        {
            miaInZone = null; //Mia has left

            if (hint != null)
            {
                hint.SetActive(false); //Hides the text, but it can come back if she returns
            }
        }
    }

    public void Dismiss()
    {
        if (hint != null)
        {
            Destroy(hint); //Hint is gone for good
        }
    }
}