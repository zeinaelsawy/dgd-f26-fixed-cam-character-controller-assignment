# Fixed Camera Controller (research demo for Mia)

A 3D character controller for fixed cameras, built in Unity 6.3 with the Input System
package and 3D physics. Greybox only: cubes and a capsule.

Research question: how do you make Mia walk, jump short or long, dash and push a desk,
with controls that follow a fixed corner camera?

## What I tried and what works

| Feature | How it works | Status |
|---|---|---|
| Walk | Mia moves relative to the fixed camera. W is away from the camera, flattened onto the floor. | Works |
| Jump | Tap for a short jump, hold for a long one. Upward speed is cut when the button is released early. A raycast checks for ground. | Works |
| Dash | A short burst in the current move direction, with a duration timer and a cooldown timer. | Works |
| Push and pull | Hold E next to a desk and it moves with Mia. Desks are locked (kinematic) unless held. | Works |
| Camera cut | Walking into a zone cuts to that room's camera. The controls keep the old camera's directions until the move keys are released, so Mia does not walk back through the door. | Works |
| Desk puzzle | Dragging a desk onto a floor marker snaps it in place, plays a sound and locks it. Three locked desks make part of the wall sink. | TODO: confirm |
| Hints | "Press E to grab" and "Press Space to jump" appear once, near a desk or a step. | TODO: confirm jump hint |

Problems I hit:

- Pulling a desk failed at first: floor friction made it fall behind Mia. Fixed with a
  zero-friction material and by locking desks unless held.
- Mia stuck to walls in mid-air until her collider got the zero-friction material.
- Camera zones need a gap of about 1.5 m at doorways, or the camera can stay wrong.

Known limits:

- Mia does not turn to face her move direction.
- No dash while standing still.
- She cannot jump while hanging over a ledge (one ground ray from her centre).
- She cannot climb stairs; use a ramp.
- Camera changes are hard cuts.

## How to use this sample (for teammates)

Open `GreyboxTest` in `Assets/Research/FixedCameraController/` and press Play.
Keys: WASD move, Space jump, Left Shift dash, hold E to grab.

| Script | Goes on | Needs |
|---|---|---|
| `MiaController` | Mia (capsule) | Rigidbody with Freeze Rotation X, Y, Z and Continuous collision. `MiaNoFriction` on her collider. Starting camera in Camera Transform. Four input actions bound. |
| `Grabbable` | Each desk | Kinematic Rigidbody, solid collider with `MiaNoFriction`, and a second, slightly larger trigger collider. |
| `CameraZone` | A trigger box per room | The room's camera in Zone Camera. All cameras except the first start switched off. |
| `DeskTarget` | A trigger box per floor marker | An Audio Source with the lock sound. The wall piece in Door. Same height (Y) as the desks. |
| `DeskDoor` | The wall piece that sinks | Nothing else. |
| `HintZone` | Each desk and each step | A trigger collider on the same object. The hint text in Hint. Hint text starts switched off. |

## Inspector values

TODO: check these against the scene.

| Script | Value | Setting | Meaning |
|---|---|---|---|
| MiaController | Walk Speed | 5 | Metres per second |
| MiaController | Jump Speed | 6 | Upward speed at the start of a jump |
| MiaController | Jump Cut Multiplier | 0.3 | Upward speed is multiplied by this on early release |
| MiaController | Ground Check Distance | 1.1 | Ray length from Mia's centre |
| MiaController | Dash Speed | 12 | Metres per second |
| MiaController | Dash Duration | 0.2 | Seconds. Distance is about speed x duration |
| MiaController | Dash Cooldown | 1 | Seconds from the start of one dash to the next |
| Grabbable | Move Speed | 1.5 | Mia's speed while holding the desk |
| DeskTarget | Snap Distance | 0.4 | How close a desk must be to lock |
| DeskDoor | Desks Needed | 3 | Desks to place before the wall moves |
| DeskDoor | Slide Speed / Slide Time | 3 / 2 | Wall sinks speed x time metres |

## Sources

TODO: at least two sources I actually used (Unity Manual, Scripting API, tutorials).

- Lock sound: TODO creator, site and licence.

## Alternative to test next

TODO: CharacterController versus Rigidbody, with pros and cons.

## How I used AI

The scripts and the first draft of this README were drafted with Claude Code and reviewed
by me. I set up the scene, bound the inputs, tuned the values and tested each feature in
the Unity Editor. I went through the code line by line and rewrote the comments in my own
words.

TODO: add anything else in my own words.

## Full map scene (FullMap)
`Assets/Scenes/FullMap.unity` is a copy of `GreyboxTest` with the rest of the level added. `GreyboxTest` is unchanged.

- The hallways and rooms are Unity cubes placed from the measurements of the team's `Testlevel_14.fbx`. The model itself is not in the scene.
- New scripts: `OrderButton`, `OrderPuzzle`, `RhythmPuzzle`, `MusicQuietZone`, `Collectable`.
- Solving both puzzles opens the red combat room (it reuses `DeskDoor`).
- The `HallwayMusic` object has no music file yet. Drag an eerie loop into its Audio Source.
- The scene file was generated by Claude Code and has to be checked in the Editor.
