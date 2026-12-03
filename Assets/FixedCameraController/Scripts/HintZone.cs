using Unity.VisualScripting;
using UnityEngine;

public class HintZone : MonoBehaviour
{

    //Hint Variables 
    public GameObject hint;

    void OnTriggerEnter(Collider other)
    {
        MiaController mia = other.GetComponent<MiaController>(); //Checks if Mia is the object touching

        if (mia != null && hint != null) 
        {
            hint.SetActive(true); //Shows the text
        }
    }

    void OnTriggerExit(Collider other)
    {
        MiaController mia = other.GetComponent<MiaController>(); //Checks if Mia is no longer touching object

        if (mia != null && hint != null) // NULL is no (this is Mia)
        {
            Destroy(hint); //Doesn't show text
        }
    }

}
