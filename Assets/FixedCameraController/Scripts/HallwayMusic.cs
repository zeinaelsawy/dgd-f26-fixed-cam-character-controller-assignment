using UnityEngine;

//Plays eerie music while the game is in first person, and stops it inside the areas you mark with boxes
public class HallwayMusic : MonoBehaviour
{
    public CameraManager cameras; //Knows when the game is in first person
    public Transform mia; //Who the silent areas watch for
    public Collider[] silentAreas; //Box colliders: the music stops while Mia is inside one
    public float maxVolume = 0.6f; //How loud the music is (0 to 1)
    public float fadeSpeed = 1.5f; //How fast the music fades in and out, per second (a high number is an instant stop)

    AudioSource music;

    void Start()
    {
        music = GetComponent<AudioSource>();
        music.loop = true; //Music repeats forever
        music.volume = 0; //Silent until Mia is in first person
        music.Play();
    }

    void Update()
    {
        bool firstPerson = cameras.activeCamera == cameras.firstPersonCamera;
        float target = firstPerson && !InSilentArea() ? maxVolume : 0;
        music.volume = Mathf.MoveTowards(music.volume, target, fadeSpeed * Time.deltaTime); //Changes smoothly
    }

    //True while Mia is inside one of the boxes
    bool InSilentArea()
    {
        foreach (Collider area in silentAreas)
        {
            Bounds box = area.bounds;
            bool insideX = mia.position.x > box.min.x && mia.position.x < box.max.x;
            bool insideZ = mia.position.z > box.min.z && mia.position.z < box.max.z;
            if (insideX && insideZ) return true; //Height does not matter, so jumping cannot bring the music back
        }

        return false;
    }
}
