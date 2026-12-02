# Feature 02 — Horizontal Movement and Independent Player Physics

## Goal

Give the player precise horizontal control for the HLD’s observe, plan, manipulate, and traverse loop. Establish independent player physics so the player can keep moving and falling when a future feature freezes the environment.

## Feature behavior

Use the project’s Input System Package and existing `Assets/Settings/InputSystem_Actions.inputactions` asset. Limit gameplay movement to A / Left Arrow for left and D / Right Arrow for right while preserving the shared asset’s bindings. Ignore vertical input and movement input from other devices. Treat the keys on each side as one direction. Effective horizontal input is −1 for left only, +1 for right only, and 0 when neither or both directions are held. Releasing one side of an opposing pair restores the direction still held.

Use a reusable player controller to own movement input and apply the requested horizontal speed on the next physics step. Start, stop, and reverse immediately, with the same control on the ground and in the air. Player input adds no acceleration, deceleration, momentum, or intentional sliding. Default speed is **5 Unity units per second**, exposed as a private serialized Inspector field. Preserve vertical `Rigidbody2D` velocity when applying horizontal movement so gravity and future jumps retain control of that axis.

Use a dynamic `Rigidbody2D` with Z rotation frozen and an Inspector-configurable Gravity Scale of **1**. Give the player an enabled, non-trigger `BoxCollider2D` aligned with the sprite, with a Physics Material 2D set to zero friction and zero bounciness. The floor and raised platform can support the player. Walls and platform faces block movement on contact, and the player can fall while holding input against a wall.

Use an adjustable blue rectangular placeholder in `MechanicsTest`, initially **0.75 × 0.9 Unity units** and centered at **(−4, 0.5)**. The player settles onto the floor at spawn and can walk underneath the existing raised platform. Use the existing fixed inspection camera and permanent geometry.

Keep effective horizontal input available independently of actual body velocity. A later movement-state feature can distinguish blocked input at a wall from a grounded, stationary player holding opposing directions. Opposing directions produce zero effective input and make a supported player eligible for the idle grace period and ramp defined in Feature 08.5. Keep player physics independent of environmental time and leave room for later grounding, jumping, and passive platform carry by keeping player-driven horizontal motion distinct from future platform displacement.

## Acceptance criteria

1. **Placeholder and physics setup.** Inspect the player in `MechanicsTest`. Confirm a blue rectangle sized 0.75 × 0.9 at (−4, 0.5), with an aligned solid `BoxCollider2D`, a dynamic `Rigidbody2D`, frozen Z rotation, Gravity Scale 1, and a collider material with zero friction and zero bounce. Enter Play Mode without input. The player settles upright on the floor and stays there.
2. **Keyboard controls and response.** On clear floor, press each approved key individually. A and Left Arrow move left, and D and Right Arrow move right, at 5 units per second. Release the active direction or switch to the other direction. The player stops or reverses on the next physics step. From rest, vertical keyboard input and available non-keyboard movement controls cause no movement. Inspect the input setup to confirm non-keyboard bindings remain in the shared asset and are excluded from gameplay movement.
3. **Simultaneous keys.** Hold A and Left Arrow together, then repeat with D and Right Arrow. Each pair moves the player at normal speed. Hold a left key and a right key together. Horizontal motion stops on the next physics step. Release one side. On the next physics step, movement resumes at full speed in the remaining direction.
4. **Ground and left wall (Permanent Platforms criterion 4).** From spawn, walk left and keep holding input against the wall. The floor supports the player, and the wall stops horizontal travel without penetration or rotation. Release the key and move right. The player moves away on the next physics step.
5. **Raised platform clearance.** Walk right from spawn across the full width of the raised platform’s underside. The player stays on the floor and passes beneath the platform without sticking or being displaced vertically.
6. **Open ledge and air control (Permanent Platforms criterion 5).** Walk right past the floor’s edge at X = 10. Once the collider clears the floor, the player falls freely. Before leaving the camera view, stop and reverse horizontal movement while clear of geometry. Horizontal speed responds on the next physics step with the same cap as on the ground, and the player keeps falling. Hold opposite directions during the drop and confirm horizontal motion stops while downward speed continues to increase under gravity.
7. **Falling against the wall.** For the test, temporarily start the player at (−9.5, 3) in `MechanicsTest`. Enter Play Mode and immediately hold left so the player contacts the wall while airborne. Keep holding left. The wall blocks horizontal travel while the player continues descending to the floor without sticking, bouncing, or rotating. Restore the normal spawn after the test.
8. **Inspector tuning.** Temporarily set horizontal speed to 3 in the Inspector. In Play Mode, verify on clear floor that steady horizontal velocity has a magnitude of 3 units per second in both directions, then restore 5. Confirm Gravity Scale is editable on the `Rigidbody2D`.

## Edge cases

- Holding a vertical key alongside a horizontal key leaves the horizontal speed unchanged.
- Releasing one of two keys held for the same direction keeps full movement until the last key on that side is released.
- Holding input at the wall leaves effective input nonzero even though contact blocks horizontal travel.
- The player begins falling when the collider loses support at the right edge. Falling out of view requires ending and re-entering Play Mode to repeat the test.

## Examples

- From spawn, hold A against the left wall, then press D while still holding A. Both directions cancel. Release A while keeping D held to walk away.
- Hold Right Arrow from spawn to cross beneath the raised platform and walk off the right ledge. Release Right Arrow to fall vertically, then hold Left Arrow to steer left while still airborne.

## Out of scope

Jumping, grounded and airborne state detection, environmental time and freeze behavior, moving platforms and passenger handling, death and restart, camera follow, and final player art or animation.
