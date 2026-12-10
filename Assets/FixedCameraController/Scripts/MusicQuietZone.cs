using UnityEngine;

public class MusicQuietZone : MonoBehaviour
{
    public AudioSource music; //The hallway music

    void OnTriggerEnter(Collider other)
    {
        MiaController mia = other.GetComponent<MiaController>(); //Checks if Mia entered the quiet area

        if (mia != null)
        {
            music.Stop(); //Mia is near a room so the music stops
        }
    }

    void OnTriggerExit(Collider other)
    {
        MiaController mia = other.GetComponent<MiaController>(); //Checks if Mia left the quiet area

        if (mia != null)
        {
            music.Play(); //Mia is back in the hallway so the music plays
        }
    }
}
