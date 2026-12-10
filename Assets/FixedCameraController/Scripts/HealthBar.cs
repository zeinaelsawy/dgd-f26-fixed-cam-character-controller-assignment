using UnityEngine;

//Shows Mia's hearts (spheres for now) above her head and removes one each time she is hit
public class HealthBar : MonoBehaviour
{
    public MiaHealth mia; //Whose health the hearts show
    public CameraManager cameras; //Knows which camera is on screen
    public Renderer[] hearts; //The spheres, in order from left to right

    void Update()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].gameObject.SetActive(i < mia.health); //One heart for each point of health, lost from the right
        }

        transform.rotation = cameras.activeCamera.rotation; //Turns the row to face the camera on screen
    }
}