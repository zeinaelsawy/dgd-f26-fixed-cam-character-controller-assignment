# Fixed Camera Controller (research demo for Mia)

A small 3D character controller for fixed cameras, built in Unity 6.3 (6000.3.26f1) with the
Input System package and 3D physics. Everything lives in this folder.

| File | What it is |
|---|---|
| `MiaController.cs` | Walk, jump, dash, grab, and the camera switch. Goes on Mia. |
| `Grabbable.cs` | A label for objects Mia may push and pull. Goes on each desk. |
| `CameraZone.cs` | A trigger box that cuts to its camera when Mia enters. |
| `DeskSpot.cs` | A trigger box that knows whether a desk is standing on it. |
| `DeskGoal.cs` | Shows the collectible when all three spots have a desk. |
| `Collectible.cs` | Restarts the scene when Mia touches it. |
| `MiaNoFriction.physicMaterial` | Zero-friction material for Mia and for grabbable objects. |
| `GreyboxTest.unity` | The test scene (cubes and a capsule only). |

## What I tried and what works

Each stage was tested by hand in the Unity Editor in `GreyboxTest`. There are no automated tests.

| Stage | What it does | Result in the Editor |
|---|---|---|
| 1. Walk | Mia walks relative to the fixed camera: up moves her away from the camera, flattened onto the ground. | Works |
| 2. Jump | Tap for a short jump, hold for a long jump. The upward speed is cut when the button is released early. A raycast checks for ground. | Works |
| 3. Dash | A short fast burst in the current move direction, with a duration timer and a cooldown timer. | Works |
| 4. Push and pull | Hold the grab button next to an object with `Grabbable` and it moves with Mia. | Works after one fix (see below) |
| 5. Camera zones | Entering a zone cuts to that zone's camera. Mia keeps steering by the previous camera until the move keys are released. | Works |
| 6. Desk goal | Three desks on three spots make a collectible appear. Collecting it restarts the scene. | TODO: not tested yet |

Things I found along the way:

- **Pulling first failed.** The object slowly fell behind Mia and she let go. Floor friction was
  slowing the object each physics step. Fix: grabbable objects are kinematic (locked) unless held,
  and use the zero-friction material.
- **Mia stuck to walls in mid-air** until her collider got the zero-friction material.
- **Camera zones must not touch.** Mia is 1 m wide, so zones need a gap of about 1.5 m at each
  doorway, or the camera can stay wrong when she steps back.

Known limits:

- Mia does not turn to face her move direction, so "in front of her" does not exist.
- No dash while standing still (there is no direction to dash in).
- The ground check is one ray from her centre, so she cannot jump while hanging over a ledge.
- She cannot climb stairs. Use a ramp.
- A grabbed object moves at its own `moveSpeed`. Its Rigidbody mass has no effect.
- After a camera cut, changing keys without fully releasing keeps the old camera's directions.
- Camera changes are hard cuts. There is no blend or fade.
- A plain Rigidbody box that Mia shoves by walking into it (no script) was suggested as a simpler
  Stage 4. TODO: say whether I tested it.

## How to use this sample (for teammates)

Open `GreyboxTest.unity` and press Play. Default keys in that scene: WASD to move, Space to jump,
Left Shift to dash, hold E to grab.

To rebuild it in a new scene:

**Room**
1. Floor: Cube, Position (0, -0.5, 0), Scale (20, 1, 20).
2. Walls and steps: more Cubes. Keep doorways wider than 1.2 m.

**Mia**
1. Capsule at Position (0, 1, 0).
2. Add a Rigidbody (3D). Freeze Rotation X, Y, Z. Collision Detection: Continuous.
3. Put `MiaNoFriction` on the Capsule Collider's Material slot.
4. Add `MiaController`. Drag the starting camera into Camera Transform.
5. Bind the four actions in the Inspector:
   - Move Action: Action Type Value, Control Type Vector 2, Up/Down/Left/Right Composite (W, S, A, D).
   - Jump Action: Button, Space.
   - Dash Action: Button, Left Shift.
   - Grab Action: Button, E.

**Camera**
1. Main Camera at Position (-7, 7, -7), Rotation (35, 45, 0). It must look down at an angle,
   not straight down.

**Each grabbable object (desk)**
1. Cube with a Rigidbody. Tick Is Kinematic. Freeze Rotation X, Y, Z.
2. Put `MiaNoFriction` on its solid Box Collider.
3. Add a second Box Collider. Tick Is Trigger. Size (1.2, 0.5, 1.2).
4. Add `Grabbable`.

**Each extra camera and zone**
1. Add a Camera for the room and untick its GameObject so it starts switched off.
2. Create Empty, add a Box Collider, tick Is Trigger, and scale it to cover the room. Make it
   about 5 m tall.
3. Add `CameraZone` and drag the room's camera into Zone Camera.
4. Leave a gap of about 1.5 m between zones at every doorway.
5. The room Mia starts in also needs a zone, pointing at the starting camera.

## Inspector values

`MiaController`

| Value | Script default | In GreyboxTest | What it does |
|---|---|---|---|
| Walk Speed | 4 | 5 | Walking speed in metres per second. |
| Jump Speed | 5 | 6 | Upward speed at the start of a jump. Higher means a higher jump. |
| Jump Cut Multiplier | 0.5 | 0.3 | Upward speed is multiplied by this when jump is released early. Lower means a shorter tap jump. |
| Ground Check Distance | 1.1 | 1.1 | Length of the ray from Mia's centre down. Must be a little more than half her height. |
| Dash Speed | 12 | 12 | Speed during a dash. |
| Dash Duration | 0.2 | 0.2 | Seconds a dash lasts. Distance is roughly speed x duration. |
| Dash Cooldown | 1 | 1 | Seconds from the start of one dash until the next is allowed. |
| Camera Transform | (none) | Main Camera | The starting camera. |

`Grabbable`

| Value | Script default | What it does |
|---|---|---|
| Move Speed | 1.5 | How fast Mia moves while holding this object. |

`CameraZone`

| Value | What it does |
|---|---|
| Zone Camera | The camera to cut to when Mia enters this zone. |

Rigidbody settings that matter

| Object | Setting | Value | Why |
|---|---|---|---|
| Mia | Freeze Rotation | X, Y, Z | Stops the capsule falling over. |
| Mia | Collision Detection | Continuous | Stops a dash passing through thin walls. |
| Mia | Mass | 1 | Left at default. |
| Desk | Is Kinematic | ticked | Locked until Mia grabs it. The script unticks it while held. |
| Desk | Freeze Rotation | X, Y, Z | Stops it tipping or spinning. |

## Sources

TODO (me): list the pages, videos and courses I actually used.

Suggested reading for each new concept. These are page names to search for in the Unity
documentation, not links. Exact titles can differ between versions.

| Concept in the code | Unity Scripting API | Unity Manual / package docs |
|---|---|---|
| Camera-relative movement | `Transform.forward`, `Transform.right`, `Vector3.Normalize`, `Vector3.normalized` | Manual section on vectors ("Vector arithmetic") |
| Moving with velocity, gravity | `Rigidbody.linearVelocity`, `Physics.gravity`, `MonoBehaviour.FixedUpdate` | Rigidbody component reference; "Order of execution for event functions" |
| Ground check | `Physics.Raycast`, `QueryTriggerInteraction` | Manual pages on physics queries / raycasts |
| Button presses | `InputAction.WasPressedThisFrame`, `WasReleasedThisFrame`, `IsPressed` | Input System package manual: Actions |
| Timers | `Time.deltaTime` | (covered in the Robot Repair course) |
| Dash through walls | `Rigidbody.collisionDetectionMode` | "Continuous collision detection (CCD)" |
| Sticking to walls | `PhysicsMaterial` (named `PhysicMaterial` before Unity 6) | Physics Material reference |
| Push and pull | `Rigidbody.isKinematic`, `Component.GetComponent` | Rigidbody component reference (kinematic bodies) |
| Zones | `MonoBehaviour.OnTriggerEnter`, `MonoBehaviour.OnTriggerExit` | Manual pages on trigger colliders |
| Camera cut | `GameObject.SetActive` | Camera component reference |

## Alternative to test next

TODO (me)

## How I used AI

The scripts in this folder (`MiaController.cs`, `Grabbable.cs`, `CameraZone.cs`) and the first
draft of this README were drafted with Claude Code and reviewed by me. I set up the scene, bound
the inputs, tuned the Inspector values and tested every stage myself in the Unity Editor.

TODO (me): add anything else about how I used it, in my own words.
