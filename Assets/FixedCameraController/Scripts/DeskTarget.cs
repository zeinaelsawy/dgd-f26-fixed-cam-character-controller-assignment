using UnityEngine;

public class DeskTarget : MonoBehaviour
{

    //Door Variables
    public DeskDoor door;

    //Target Variables
    public float snapDistance = 0.4f; // How close the desk's middle must be to this spot's middle, in metres
    bool filled; // True once a desk is locked here, so the spot only works once


    //Sound Variables
    AudioSource audioSource; //Plays clicking sound


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerStay(Collider other)
    {
        Grabbable desk = other.GetComponent<Grabbable>(); //Checks if object on placeholder is a desk (NULL is no)
        float distance = Vector3.Distance(other.transform.position, transform.position);

        if (!filled && desk != null && distance < snapDistance) //Desk is placed in correct proximity
        {
            filled = true;
            other.transform.position = transform.position; //Snaps the desk exactly onto the spot
            Destroy(desk); //Removes Grabbable script
            audioSource.Play(); //Plays sound
            door.DeskPlaced(); //Updates count
        }
    }

}
