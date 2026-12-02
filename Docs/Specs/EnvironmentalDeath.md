# Feature 09 — Environmental Death Detection

## Goal

Detect contact with environmental hazards and falls below the playable room. Stop the player at the detected death pose and expose a one-shot notification that Feature 10 can use for room restart.

## Feature behavior

Add one `EnvironmentalDeath` component alongside `PlayerController` on the player GameObject under `Assets/Scripts/Player/`. It owns hazard and fall detection and the death transition for that player instance. Use the existing player controller, dynamic `Rigidbody2D`, and solid player collider. Hazards continue to own their own geometry and motion. The environmental time controller continues to own the shared speed multiplier.

Handle `OnTriggerEnter2D` and `OnTriggerStay2D` on the player. Also query overlaps using the player's actual collider shape each fixed tick while alive and eligible. Enter detects new contacts from simulation, stay covers continuing contacts, and the query covers initial and already-existing overlaps without waiting for a new callback. Qualify only active, enabled 2D trigger colliders whose own GameObject has the `Hazard` tag and whose attached body, if any, is simulated. Use the same eligibility and hazard checks for callbacks and queries. Explicitly guard callbacks when the detector is disabled or inactive. Reuse growable query storage so a crowd of other colliders cannot hide a hazard. Detection is independent of blade motion and the environmental speed multiplier.

Expose a private serialized **Fall Death Y** in world-space units. Author the value per room in the player instance Inspector and set it to **−4** in `MechanicsTest`. Detect death when `Rigidbody2D.position.y` is at or below that line. Check the latest physics pose in the fixed loop, before the player's −100 movement pass, so a death already visible at the start of the tick stops that tick's movement and carry. Keep the existing relative execution order of player, environmental time, environmental motion, and passenger transportation. The lower line allows ordinary ledge falls, air control, and recovery above it.

Route every qualifying result through one death transition. Set the public read-only `IsDead` latch before applying side effects. Disable `PlayerController` immediately so its existing cleanup clears input, queued jumps, grounding and pending carry. Clear the player's linear and angular velocity and set `Rigidbody2D.simulated` to false. Keep the GameObject and renderer visible at the detected pose. Then invoke the public, cause-free `Died` event exactly once. Feature 10 can subscribe and read `IsDead` when binding to account for a transition that already happened. The latch survives detector disable and re-enable for the current player instance.

The environmental time controller already publishes zero immediately when its player controller becomes disabled. Platforms and blades apply zero motion commands before the next simulation step, retaining their completed poses and motion progress. A trigger callback from a completed step leaves the motion already simulated for that step intact. Keep the global physics loop and `Time.timeScale` unchanged.

Validate detection paths independently. A non-finite **Fall Death Y** suspends fall detection. A missing, invalid, or disabled player collider suspends hazard detection. A missing or unavailable dependency required for the stopped-state transition suspends both paths. The required dependencies are the active and enabled player controller and the player's simulated dynamic body. An intentionally disabled component, inactive GameObject, or explicitly suspended body is quiet. Warn descriptively once per invalid configuration issue while it persists. Leave authored values and components as configured. Resume eligible detection on the next fixed tick after correction or re-enablement, including an overlap or below-boundary position already present.

## Acceptance criteria

Verify after implementation in `MechanicsTest` with the saved automatic 2D physics loop and 0.02-second fixed timestep. Use a debugger or temporary tick-labelled observer to record player pose, notification count, the environment multiplier on the step that produced the contact, and completed platform and blade poses. Use a fresh Play Mode session for each death case.

1. **Wiring and safe spawn.** Confirm one detector on the player, **Fall Death Y** set to −4, read-only `IsDead` initially false, and zero notifications at the normal spawn. Confirm detection checks run before player movement and the existing −100 → 0 → +100 → +200 sequence remains intact. Confirm the original blade, geometry, player spawn, camera and physics settings are preserved.
2. **Fall threshold.** Walk off the open right ledge and verify normal gravity and left, right and opposing-input air control above the line. In controlled runs sample the body immediately above, exactly at, and below the line on entry to the detector's fixed evaluation. Expect survival above it and one death at or below it. Include a start below the line. Temporarily change the Inspector value and verify the same inclusive rule at the new height.
3. **Hazard contact at every speed.** Temporarily place the existing blade where the player can walk into its frozen trigger. For accelerating and full-speed cases, temporarily place and orient the blade so its rotation brings it into an idle, grounded player during the chosen phase. Verify the pre-simulation multiplier respectively equals 0, lies strictly between 0 and 1, or equals 1 on the contact-producing step. Exercise the occupied center and tip in separate runs, and verify a pose clear of the player inside the potential sweep survives while clearance persists. Also test zero angular speed and a disabled blade motion component with the trigger still active.
4. **Initial, persistent and filtered overlaps.** Start inside a hazard and verify death on the first eligible evaluation. Separately leave the detector disabled while overlapping for multiple physics steps, confirm survival, then re-enable it while overlap persists and verify death by the next fixed evaluation. Exercise a static tagged trigger without a blade script. Verify survival with untagged triggers, ordinary solids including a tagged solid, and a disabled or inactive hazard collider. Use several overlapping harmless triggers alongside a qualifying hazard to verify query results cannot hide it.
5. **One-shot stopped state.** Use overlapping hazards and a combined fall-plus-hazard setup. Verify one transition regardless of which path reports first. At notification time verify `IsDead` is true, the player controller is disabled, both velocities are zero, body simulation is off, and the player is still visible at the detected pose. Hold movement and jump inputs, advance multiple physics steps, and cycle the detector off and on. Confirm the pose, latch and event count stay fixed and a late consumer can read the latch. Include a death while supported and carried to verify pending carry ends.
6. **Environmental hold.** Cause death during acceleration and full speed. At notification time verify a zero published multiplier. From the next simulation step compare completed platform and blade poses with those at detection, and confirm zero motion commands and no reset or catch-up. Verify global physics continues at the saved timestep with unchanged `Time.timeScale`.
7. **Validation and recovery.** Exercise non-finite boundary values while hazard detection remains available, and invalid or disabled collider setups while fall detection remains available. Exercise an unavailable player controller or body and confirm both paths suspend. Verify quiet intentional disablement, bounded diagnostics for invalid wiring or settings, no automatic repair, and detection after restoring an eligible setup.
8. **Features 01–08.5 regressions and cleanup.** Restore the approved scene setup and repeat representative checks for solid permanent geometry, movement and opposing-input cancellation, jump and landing, grounding and ledge falls above the boundary, independent player physics, moving platform patrol and single passive carry, and blade alignment and motion. Verify blocked input and takeoff freeze the environment immediately, brief direction gaps stay held, and qualifying idle reaches the default three held ticks, first ramp sample on tick 4, and full speed on tick 28. Keep temporary hazard placements and observers in verification only and restore all temporary scene and Inspector changes.

## Edge cases

- A player can walk beyond the right ledge or lose ground support and remain alive above the fall line. Recovery to safe support above the line is allowed.
- An overlap caused by a player starting inside a trigger, a detector re-enabled during contact, or a hazard enabled around the player is lethal on its first eligible observation.
- Several simultaneous hazards or a fall and hazard in the same tick share one irreversible transition. Callback order has no effect on the outcome.
- The hazard tag belongs on the trigger's GameObject. A frozen or disabled motion component can leave a valid trigger active.
- Fixed-step detection can miss a hazard that passes entirely through the player between physics samples.

## Examples

| Situation | Expected result |
|---|---|
| Player jumps through a clear part of the blade's potential sweep | Player remains alive while actual overlap is absent. |
| Player walks into the occupied blade while it is held | Player stops at the detected pose and `Died` fires once. |
| Player drops off the right ledge and steers above Y = −4 | Normal gravity and airborne control continue while the player stays above the line. |
| Player position is exactly Y = −4 on a fixed evaluation | Player stops and `Died` fires once. |

## Out of scope

Automatic and manual room restart, respawning, horizontal and upper death boundaries, health systems, death animation, visual effects, audio, custom swept overlap and protection against between-sample tunneling, and unrelated gameplay systems.
