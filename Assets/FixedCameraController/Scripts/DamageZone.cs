using UnityEngine;

//Hurts Mia each time she walks into this trigger box
public class DamageZone : MonoBehaviour
{
    public int damage = 1; //How many hearts Mia loses

    void OnTriggerEnter(Collider other)
    {
        MiaHealth mia = other.GetComponent<MiaHealth>(); //Checks if Mia is the object touching

        if (mia != null)
        {
            mia.TakeDamage(damage); //Takes hearts away
        }
    }
}