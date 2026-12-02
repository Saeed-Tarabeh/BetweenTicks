# Feature 06 — Moving Platforms

## Goal

Give HA02 a reusable solid platform that the player can reposition by standing still and freeze in place by moving or becoming airborne. Keep player physics independent and make platform timing predictable for traversal puzzles.

## Feature behavior

Place the reusable `MovingPlatform` component under `Assets/Scripts/Environment/`. Each instance owns its endpoints, current position and target direction. Expose three private serialized fields in the default Inspector.

| Field | Configuration |
|---|---|
| Environmental Time Controller | Explicit reference to the scene’s `EnvironmentalTimeController`. |
| Travel Offset | World-space `Vector2` in Unity units. Supports either sign on either axis and diagonal paths. |
| Speed | Non-negative float in Unity units per second, measured along the path. |

At initialization, capture the body’s placed world position as the starting endpoint. Add Travel Offset to get the destination. Both endpoints stay fixed during gameplay, including across component disable and re-enable. Moving the platform before Play Mode repositions the entire path. Start at the placed position with the destination as the target on the first running physics tick.

Use a simulated kinematic `Rigidbody2D` with Z rotation locked and an enabled, solid, non-trigger `BoxCollider2D` attached to it. Disable interpolation on the MechanicsTest platform. Give the motion component `DefaultExecutionOrder(100)`. In `FixedUpdate`, observe any arrival from the last completed physics step and read the current tick’s `IsRunning` after the player (−100) and environmental controller (0) have evaluated.

On a running tick, calculate a displacement from the actual body position toward the target, capped at Speed × `Time.fixedDeltaTime` and clamped to the remaining distance. Set `Rigidbody2D.linearVelocity` to that displacement divided by `Time.fixedDeltaTime`. Unity’s automatic physics step applies the movement and resolves solid contacts. Confirm endpoint arrival from the resulting body position, allowing for floating-point precision. Arrival retains the opposite endpoint as the next target, including when the next evaluation is frozen. Return on the next running tick without a dwell tick. Discard unused travel on the arrival step.

When `IsRunning` is false or the controller is unavailable, set the valid kinematic body’s linear velocity to zero before that physics step. Also zero its velocity when the motion component is disabled. Hold the completed body position and next target throughout the freeze or disablement. Resume with one normal step toward the retained target on the first eligible running tick. The collider and body simulation stay enabled during a motion hold. The dynamic player keeps ordinary control, gravity and collision response. The moving body’s velocity is available to the player’s existing contact-relative grounding check.

Treat zero speed and zero offset as valid stationary setups. Validate the controller assignment at initialization or enable. Validate negative or non-finite speed, non-finite path values, and missing or incorrectly configured body and collider. An invalid setup holds scripted motion and emits a descriptive warning once per initialization or enable cycle. Leave authored physics settings as configured. An assigned controller that is intentionally disabled or becomes unavailable during gameplay causes a quiet hold.

Draw a selected-only Scene view gizmo with a path line and endpoint markers. In Edit Mode, use the placed world position and authored offset. In Play Mode, use the captured endpoints. Keep the preview separate from runtime motion.

In MechanicsTest, add one orange rectangular GameObject named `MovingPlatform` with a matching solid collider. Use the existing scene controller, player spawn, permanent geometry, camera and components.

| Initial center | Size (width × height) | Travel Offset | Speed |
|---|---|---|---|
| (−8, 1.3) | 2.0 × 0.4 | (2.5, 0) | 1.5 units/s |

## Acceptance criteria

Run these checks in MechanicsTest after implementation using Unity’s normal automatic 2D physics loop and the existing 0.02-second fixed timestep. Use a debugger or temporary tick-labelled instrumentation to record `IsRunning` and actual `Rigidbody2D.position` and `linearVelocity`. Sample after the +100 decision but before simulation, then sample the completed step before the next platform velocity write. A pre-simulation sample alone cannot establish that the body moved or stopped. Remove temporary instrumentation and restore test configurations afterward.

1. **Setup and ordering.** Inspect the named orange platform, center, size, collider alignment, explicit controller reference and all three serialized fields. Confirm kinematic body type, simulation enabled, Z rotation locked and interpolation disabled. Check for project-level overrides of the −100 → 0 → +100 execution order. Verify the placed body holds at startup until the first eligible running tick, then moves toward the destination on that step.
2. **Speed and path.** With the player idle on clear floor, measure actual displacement and body velocity on consecutive full running steps. At 1.5 units/s, expect 0.03 units per step along the path in either direction. Temporarily test horizontal, vertical, diagonal and negative offsets, including negative components on both axes. Check world-space direction, endpoint positions and constant scalar speed on full steps. Move the platform before entering Play Mode and confirm both endpoints shift with its placement. Restore the approved settings.
3. **Endpoint arrival and reversal.** Test both ends of the default path over multiple cycles. At each end, confirm the short arrival step stops at the endpoint within floating-point tolerance. Check that the following running step moves away at the normal step distance, with no overshoot, accumulated drift, extra pause or carried-over travel. Repeat with a temporary path shorter than a normal step and verify the body arrives once per running step and reverses only after actual arrival.
4. **Same-tick freeze and resume.** While the platform is in motion, apply a single horizontal input from grounded idle. Confirm the first physics tick that publishes frozen, including when input is blocked at the left wall, has zero platform velocity before simulation and zero platform displacement after it. Release input while grounded and confirm the platform advances on the first tick that publishes running. Repeat with a vertical jump from the normal spawn. Confirm the accepted takeoff tick holds the platform, all airborne ticks hold it, and the first tick reporting qualifying landing support with zero effective input advances it.
5. **Retained position and direction.** Freeze mid-path while travelling each way and compare a short hold with a long hold. The body position and target remain fixed across held steps. The first resumed step goes toward the retained target by the normal capped distance. Repeat with the first frozen evaluation immediately after actual endpoint arrival. Confirm the platform stays at the endpoint until the next running tick, then departs toward the opposite endpoint. Disable the motion component mid-path and verify zero velocity while disabled, solid collision, and continuation on the captured path after re-enable.
6. **Solid collisions and independent player physics.** Check that the collider and body simulation stay enabled in both time states. Use controlled approaches to observe the dynamic player contact a platform side or underside, and land on top while it is frozen. Confirm solid response during a running step as well, using a temporary controlled test setup if needed to maintain a grounded idle player at a moving side contact. Allow ordinary contact pushes. Confirm the player can walk, jump, fall and collide under normal physics while the platform is held, including with the environmental controller disabled.
7. **Unavailable controller and invalid settings.** Enter Play Mode with the controller reference unassigned and confirm a stationary solid platform and a descriptive warning. Disable an assigned controller during motion and separately test loss of the assigned reference at runtime. Confirm zero platform velocity and no further displacement from the first affected physics step, with no recurring warnings. Re-enable the controller and confirm retained-state continuation when time next runs. Separately test zero speed and zero offset as quiet stationary cases. Exercise negative or non-finite speed, non-finite path data, and representative invalid body and collider setups. Confirm no scripted movement, descriptive warnings bounded to the initialization or enable cycle, and no automatic rewriting of authored physics settings.
8. **Inspector and gizmo.** Confirm the default component Inspector exposes the three approved gameplay fields. Select and deselect the platform in Scene view. Check that the line and both endpoint markers appear only while selected. In Edit Mode, reposition the platform or change the offset and confirm that the preview follows. During Play Mode, confirm the path stays anchored while the body moves, freezes and resumes.
9. **MechanicsTest regressions.** Walk beneath the moving platform toward the left wall without obstruction. Confirm vertical jump clearance from the original spawn at both endpoints and across the platform’s full sweep. Repeat the existing raised-platform landing and open-right-ledge fall checks. Release horizontal input after losing ledge support and confirm the platform stays frozen while gravity and air control continue. Confirm the scene’s original spawn, permanent geometry, camera and existing components match their prior setup.

## Edge cases

- An arrival step may be shorter than a full step. At the approved speed and timestep, the 2.5-unit leg takes 83 full steps and one 0.01-unit arrival step, within floating-point tolerance.
- If environmental time freezes just before arrival, the platform keeps moving toward that endpoint on resumption. If the most recent simulated step reached the endpoint, the next running step goes the other way.
- Both an unavailable controller and a disabled motion component stop scripted movement. A valid platform body and collider remain active for ordinary contacts.
- A moving platform can push a dynamic body through normal collision response. Passenger travel is outside this feature. Keep authored paths clear of permanent geometry and avoid closed pinch points in the test layout.
- Invalid body or collider settings can compromise collision behavior. Correct the setup in the Inspector to meet the solid-platform requirements.

## Examples

| Situation | Expected result |
|---|---|
| Player stands idle on clear floor | The platform patrols between (−8, 1.3) and (−5.5, 1.3). |
| Player jumps from the normal spawn | The platform holds on the accepted takeoff tick and resumes on the first eligible grounded tick. |
| Player holds left against the wall while supported by the floor | The platform holds its pose and direction until environmental time runs again. |
| Travel Offset is (−2, 1) | The platform moves left and up from its placed center, then returns along the same line. |
| Speed or Travel Offset is zero | The platform remains stationary and solid. |

## Out of scope

Feature 07 passenger transportation, player parenting, carry compensation, and changes to the player’s grounding or movement code. Waypoints, endpoint GameObjects, acceleration, deceleration, easing, endpoint delays, rotating blades, moving doors, death, restart, room management and unrelated gameplay systems.
