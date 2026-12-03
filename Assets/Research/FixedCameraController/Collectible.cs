using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on the reward object, which needs a collider set to "Is Trigger".
// When Mia touches it, the scene starts again from the beginning.
public class Collectible : MonoBehaviour
{
    // Unity calls this when something enters this trigger.
    void OnTriggerEnter(Collider other)
    {
        // Ask the thing that touched us whether it is Mia.
        MiaController mia = other.GetComponent<MiaController>();

        // Only if it really was Mia...
        if (mia != null)
        {
            // NEW: SceneManager loads scenes. GetActiveScene().name is the name of the scene
            // we are in now, so loading it again resets everything to how it started.
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
