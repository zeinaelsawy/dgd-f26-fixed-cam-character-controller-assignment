using UnityEngine;

public class MiaHealth : MonoBehaviour
{
    //Health Variables
    public int maxHealth = 3; //Full health
    public int health; //Health Mia has right now

    void Start()
    {
        health = maxHealth; //Mia starts on full health
    }

    public void TakeDamage(int amount)
    {
        health = Mathf.Clamp(health - amount, 0, maxHealth); //Never goes below 0
    }

    public void Heal(int amount)
    {
        health = Mathf.Clamp(health + amount, 0, maxHealth); //Never goes above full
    }
}
