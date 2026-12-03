using UnityEngine;

// Watches the three desk spots. When all three have a desk, it makes the collectible appear.
// Put this on any GameObject that is always switched on (for example an empty called DeskGoal).
public class DeskGoal : MonoBehaviour
{
    // The three spots. Drag them here in the Inspector.
    public DeskSpot spot1;
    public DeskSpot spot2;
    public DeskSpot spot3;

    // The collectible that appears as the reward. It starts switched off in the scene.
    public GameObject collectible;

    void Update()
    {
        // "&&" means "and": this is only true when all three spots have a desk.
        if (spot1.hasDesk && spot2.hasDesk && spot3.hasDesk)
        {
            // Switch the collectible's GameObject on so it appears. It stays on from now on.
            collectible.SetActive(true);
        }
    }
}
