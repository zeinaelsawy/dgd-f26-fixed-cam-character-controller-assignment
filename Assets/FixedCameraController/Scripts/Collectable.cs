using UnityEngine;

public class Collectable : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        MiaController mia = other.GetComponent<MiaController>(); //Checks if Mia touched the collectable

        if (mia != null)
        {
            Destroy(gameObject); //Removes the collectable from the scene
        }
    }
}
