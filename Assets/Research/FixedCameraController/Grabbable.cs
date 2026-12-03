using UnityEngine;

// Put this on any object Mia is allowed to grab and push/pull (for example a desk).
// It works like a label: MiaController looks for this script to know "this one can be grabbed".
// The object also needs a Rigidbody with "Is Kinematic" ticked, a normal collider with a
// zero-friction Physics Material, and a second collider set to "Is Trigger".
public class Grabbable : MonoBehaviour
{
    // How fast Mia moves while she is holding this object, in metres per second.
    // Use a small number for heavy things like desks.
    public float moveSpeed = 1.5f;
}
