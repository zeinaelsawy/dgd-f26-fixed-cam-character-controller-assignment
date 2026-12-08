# Fixed Camera Controller

**Studio 3 – Research and Demo 1 · Zeina · Inner Fight**

A 3D character controller for fixed cameras, built in Unity 6.3 with the Input System
package and 3D physics. Greybox only: cubes and a capsule.

**Research question:** How do you make Mia walk, jump short or long, dash and push a
desk, with controls that follow a fixed corner camera?

**Link to our game:** this is Mia's moveset, which every room in the tutorial depends on.

## What I tried and what works

| Feature | How it works | Status |
|---|---|---|
| Walk | Mia moves relative to the fixed camera. W moves her away from the camera, flattened onto the floor. | Works |
| Jump | Tap for a short jump, hold for a long one. Her upward speed is cut when the button is released early. A raycast checks for ground. | Works |
| Dash | A short burst in the current move direction, with a duration timer and a cooldown timer. | Works |
| Push and pull | Hold E next to a desk and it moves with Mia. Desks are locked (kinematic) unless held. | Works |
| Camera cut | Walking into a zone cuts to that room's camera. | Works |
| Desk puzzle | Dragging a desk onto a floor marker snaps it into place, plays a sound and locks it. Three locked desks make part of the wall sink. | Works |
| Hints | "Press E to grab" and "Press Space to jump" each appear once, near a desk or a step. | Works |

### Answers to the research questions

- **Movement relative to the camera:** I take the camera's forward and right directions,
  set their y to 0 so they lie flat on the floor, and normalize them. W and S use the
  forward direction; A and D use the right direction.
- **Short and long jump:** a jump sets Mia's upward speed. If the button is released
  while she is still rising, that speed is multiplied by Jump Cut Multiplier.
- **Dash with a cooldown:** two timers count down with `Time.deltaTime`. One is the
  length of the dash and the other is the wait before the next dash.
- **Pushing an object:** while E is held, the desk is given the same velocity as Mia,
  so it works for pushing and pulling.
- **Not walking back through the door after a cut:** the script tracks two cameras, the
  one on screen and the one the controls are measured from. After a cut, the controls
  stay on the previous camera until the move keys are released.
- **Capsule height and low ceilings:** Mia is a default 2 m capsule and dashing does not
  change her height, so she needs ceilings higher than 2 m.

### Problems I solved

- **Pulling failed at first.** Floor friction made the desk fall behind Mia until she let
  go. I gave desks a zero-friction material and locked them unless held.
- **Mia stuck to walls in mid-air.** Her collider needed the same zero-friction material.
- **The camera stayed wrong at doorways.** Zones need a gap of about 1.5 m between them,
  because Mia is 1 m wide and could stand in two zones at once.

### Known limits

- Mia does not turn to face her move direction.
- She cannot dash while standing still, because a dash needs a direction.
- She cannot jump while hanging over a ledge. The ground check is one ray from her centre.
- Camera changes are hard cuts, with no blend.

## How to use this sample (for teammates)

Open `GreyboxTest` in `Assets/Research/FixedCameraController/` and press Play.

**Controls:** WASD to move, Space to jump, Left Shift to dash, hold E to grab.

To reuse the scripts in another scene:

| Script | Put it on | It needs |
|---|---|---|
| `MiaController` | Mia (a capsule) | A Rigidbody with Freeze Rotation X, Y, Z and Continuous collision detection. `MiaNoFriction` on her collider. The starting camera in Camera Transform. Four input actions bound in the Inspector. |
| `Grabbable` | Each desk | A kinematic Rigidbody, a solid collider with `MiaNoFriction`, and a second, slightly larger trigger collider. |
| `CameraZone` | One trigger box per room | The room's camera in Zone Camera. Every camera except the first starts switched off. |
| `DeskTarget` | One trigger box per floor marker | An Audio Source with the lock sound, the wall piece in Door, and the same height (Y) as the desks. |
| `DeskDoor` | The wall piece that sinks | Nothing else. |
| `HintZone` | Each desk and each step | A trigger collider on the same object, and the hint text in Hint. The text starts switched off. |

## Inspector values

| Script | Value | Setting | What it controls |
|---|---|---|---|
| MiaController | Walk Speed | 5 | Walking speed, in metres per second |
| MiaController | Jump Speed | 6 | Upward speed at the start of a jump. A full jump is about 1.8 m high (calculated) |
| MiaController | Jump Cut Multiplier | 0.3 | Upward speed is multiplied by this on early release |
| MiaController | Ground Check Distance | 1.1 | Length of the ground ray from Mia's centre |
| MiaController | Dash Speed | 12 | Speed during a dash |
| MiaController | Dash Duration | 0.2 | Seconds. Dash distance is about 2.4 m (speed × duration) |
| MiaController | Dash Cooldown | 1 | Seconds from the start of one dash to the next |
| Grabbable | Move Speed | 1.5 | Mia's speed while holding the desk |
| DeskTarget | Snap Distance | 0.4 | How close a desk must be to lock |
| DeskDoor | Desks Needed | 3 | Desks to place before the wall moves |
| DeskDoor | Slide Speed, Slide Time | 3, 2 | The wall sinks speed × time metres |

## Why Rigidbody, and not CharacterController

| | Rigidbody (used here) | CharacterController |
|---|---|---|
| Gravity | Applied by physics | I would write it myself |
| Ground check | I wrote a raycast | Built in (`isGrounded`) |
| Pushing objects | Physics objects react to her | Does not push Rigidbodies without extra code |
| Walls | Needed a zero-friction material | Slides along walls by default |

I chose Rigidbody because the course I learned from uses one, and because desks and Mia
are then both physics objects.

## Sources

1. Unity Learn, "2D Adventure Game: Robot Repair" (Unity 6). The code follows its
   patterns: InputAction fields, input in `Update`, physics in `FixedUpdate`, and
   countdown timers.
2. Unity Scripting API: https://docs.unity.com/en-us/engine/6000.6/script-reference
   Pages used:
   - `Rigidbody.linearVelocity` (moving Mia and the desks)
   - `Physics.Raycast` (the ground check)
   - `Transform.forward` (camera-relative movement)
   - `MonoBehaviour.OnTriggerEnter` (camera zones, grab zones and hints)

Lock sound: "Steampunk gadget lock and unlock" by DavidDumaisAudio.

## Alternative to test next

**A dedicated camera system instead of my own camera-switching code.**

`CameraZone` and `MiaController` switch cameras by turning one camera GameObject off and
another on. Unity's Cinemachine package is built for this job: one real camera stays on,
and several virtual cameras each describe a view. Switching means changing which virtual
camera has priority.

| | My approach (used here) | Cinemachine |
|---|---|---|
| Setup per room | A camera, a trigger zone, and the camera switched off at the start | A virtual camera and a trigger that raises its priority |
| Transition | Hard cut only | Cut or a blend, set in the Inspector |
| Code | Two short scripts I can explain line by line | Less code, but a package to learn |
| Controls after a cut | Solved: directions stay until the keys are released | I would still need this fix |

**What I expect:** less hand-work across the roughly 14 rooms in our level, and smooth
transitions if we want them. The door problem would not go away, because that is about
the controls, not the picture.

## How I used AI

I used Claude Code to draft the initial scripts and the first pass of this README, including the comparison tables. From there, I built out the scene in the Unity Editor, set up the input bindings, dialed in the feel of the values, and tested every feature myself. I read through all the code line by line to make sure I understood how everything worked under the hood, rewrote the comments in my own words, and structured the game's core logic and most of its physics.
