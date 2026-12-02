# Feature 08 — Rotating Blades

## Goal

Give HA02 a reusable rotating hazard that players can observe and freeze at a useful angle. Keep the occupied blade area hazardous in every environmental time state and preserve independent player physics.

## Feature behavior

Add a reusable `RotatingBlade` component under `Assets/Scripts/Environment/`. Expose a private serialized reference to the scene’s `EnvironmentalTimeController` and one private serialized signed Angular Speed field in degrees per second. Positive speed rotates counterclockwise, negative speed rotates clockwise, and zero produces a stationary hazard. Use the object’s authored Z rotation as its initial orientation.

Use a red, double-ended rectangular prototype visual and a single centered, enabled `BoxCollider2D` trigger matching the visual’s dimensions and orientation. Put the pivot at the exact center. Register the reusable `Hazard` tag through Unity and assign it to the GameObject that contains the trigger. The entire occupied rectangle, including its center, is hazardous. The open portion of the circular sweep produces no blade overlap. The trigger remains enabled during running time, frozen time, zero speed, and intentional rotation-component disablement. Overlap leaves player movement, jumping, gravity, grounding, and passenger transportation to their existing systems. Feature 09 will implement the player’s response.

Use a simulated kinematic `Rigidbody2D` with X and Y position locked, Z rotation free, and interpolation disabled. The fixed pivot, visual, and trigger share the same physics rotation. At `DefaultExecutionOrder(100)`, command signed Angular Speed × the current tick’s `SpeedMultiplier`. Use Unity’s automatic physics step. The actual body angle is the rotation state. A zero multiplier holds that angle. The first positive tick advances by its scaled signed step from the retained pose.

| Order | Work |
|---|---|
| −100 | `PlayerController` refreshes support and processes horizontal movement and takeoff. |
| 0 | `EnvironmentalTimeController` publishes the shared current-tick multiplier. |
| +100 | `RotatingBlade` and `MovingPlatform` apply that multiplier to their velocity commands independently. |
| +200 | `PlatformPassengerTransportation` applies eligible carry through `PlayerController`. Unity then simulates physics. |

A missing, destroyed, or disabled controller holds rotation. Warn once per enable for an unassigned controller. Intentional disablement is quiet. Disabling the motion component immediately clears angular velocity and leaves the active trigger and tag in place. Re-enabling the rotation component uses the controller’s current multiplier on the next motion evaluation from the held angle. Re-enabling the environmental controller starts a fresh grace period and ramp. Validate the required body and collider, the body configuration, and finite angular speed. Invalid configurations must hold scripted rotation, produce a descriptive diagnostic, and preserve authored settings for correction in the Inspector.

In `MechanicsTest`, place one blade at **(8, 4.8, 0)** with a **2.4 × 0.25 unit** red visual and matching trigger. Start horizontal at **+90°/s** and assign the existing environmental controller. Preserve all existing scene objects and configurations. Keep the blade visible through the existing camera and clear of the previously verified traversal paths.

## Acceptance criteria

Use `MechanicsTest` in Play Mode with Unity’s normal automatic 2D physics loop and the existing **0.02-second** fixed timestep. Use temporary tick-labelled instrumentation or a debugger. Record `SpeedMultiplier` and angular velocity command before simulation, then actual `Rigidbody2D.rotation`, `angularVelocity`, and pivot position after simulation and before the next tick writes velocity. Match each completed sample to the tick that produced it. Compute signed angle differences with wraparound-aware subtraction. Report measured maxima and any failures against the approved tolerances.

1. **Scene setup and ordering.** Verify the saved blade’s position, dimensions, centered horizontal orientation, red visual, matching trigger, `Hazard` tag, assigned controller, and kinematic body settings. Confirm the existing camera shows it and check the declared execution sequence for project overrides. Observe the blade and moving platform consuming the same current-tick time decision before the passenger pass and simulation.
2. **Signed angular speed and accumulated rotation.** Measure at least 1,000 full-speed ticks per direction at ±90°/s, plus ramp and held ticks. Verify signed post-simulation angular velocity and compare each completed step with configured signed speed × fixed timestep × that tick’s multiplier. The maximum per-step error is 0.01°. Sum signed steps across wraparound and compare with configured signed speed × fixed timestep × the sum of actual tick multipliers while the blade can move. Require accumulated error of at most 0.1° in each direction and pivot displacement of at most 0.001 units per axis.
3. **Same-tick freeze and resume.** From grounded idle, apply horizontal input and separately perform an accepted jump. Verify zero angular velocity and an orientation within **0.001°** of the last running pose on the first frozen step. Verify the hold during airborne movement, including after releasing horizontal input. Include short holds and at least one prolonged hold of **100 consecutive physics ticks**. Apply the same angular velocity and held-orientation limits throughout. After short and prolonged holds, verify all grace ticks keep zero angular velocity and the held pose within 0.001°. At default timing and ±90°/s verify tick 4 advances by ±0.0084096° and tick 28 by ±1.8°, each within 0.01°.
4. **Authored angle and zero speed.** Temporarily author a nonhorizontal starting angle before entering Play Mode. Verify the body starts at that pose and its first positive-multiplier step advances by the expected scaled angle from the authored pose. Separately set Angular Speed to zero and verify the blade remains at its authored orientation within **0.001°**, with zero angular velocity and an active tagged trigger.
5. **Availability and validation.** Test an unassigned reference, a destroyed controller, and a disabled assigned controller. Verify the blade holds from the first affected physics step with zero angular velocity and orientation error within **0.001°**. Verify one warning per enable for an unassigned controller and quiet intentional disablement. Disable the rotation component during motion, confirm immediate zero angular velocity and continued trigger availability, then re-enable the rotation component and verify the next motion evaluation uses the current multiplier without restarting the ramp. Test environmental controller re-enablement separately and verify a fresh grace period and ramp. Exercise a non-finite speed and representative invalid body or collider settings. Confirm a descriptive diagnostic, held scripted motion, and preservation of authored settings.
6. **Hazard overlap and independent player physics.** Use controlled temporary placements to observe `Hazard`-tagged trigger overlaps while rotating, frozen, stationary at zero speed, and with the rotation component disabled. Test overlap at the center and toward an end. Place the player within the potential sweep and clear of the blade at the sampled angle, and verify no overlap at that pose. Confirm the visual and trigger stay aligned and that overlap cannot obstruct, push, ground, or carry the player. Exercise overlap while walking or airborne and while supported by a moving platform in a controlled fixture.
7. **Features 01–07 regressions and cleanup.** Restore the approved scene setup. Verify permanent support and solid geometry, normal horizontal control and opposing input cancellation, jump and landing, grounding and ledge falls, same-tick environmental freeze and grace-then-ramp resumption, moving platform patrol, and passive passenger carry. Confirm the default blade sweep clears the previously verified routes and the camera shows it. Remove temporary instrumentation and restore all temporary test configurations.

## Edge cases

- Angle readings may cross the engine’s wraparound boundary. Measure signed step differences and compare held poses using wrapped angular distance.
- Zero speed leaves the whole occupied rectangle hazardous while the trigger is active and enabled.
- Losing the controller or disabling the motion component holds the current orientation. Disabling the trigger or deactivating its GameObject removes the overlap surface.
- A player touching only the blade trigger has no qualifying support. Simultaneous contact with a solid platform can still ground and carry the player.
- Resume after an angular wraparound or a long hold begins from the same actual body pose and uses the configured direction.

## Examples

| Situation | Expected result |
|---|---|
| Player stands idle on the floor at +90°/s | After grace and acceleration, the blade at +90°/s rotates counterclockwise by about 1.8° per physics step. |
| Player walks or takes off while the blade rotates | The blade holds its current angle on that tick and its trigger stays active. |
| Player lands and is idle after a long hold | Qualifying grounded idle begins a fresh grace period. The blade then accelerates from its held angle in the configured direction. |
| Player overlaps the center of a stationary blade | The tagged trigger registers overlap while player physics continue. |
| Player occupies an open part of the sweep | No overlap occurs while the bar is clear of the player. |

## Out of scope

Player death, damage, health, automatic or manual restart, moving doors, and unrelated gameplay systems. Hazard managers, base hazard classes, damage interfaces, custom swept-overlap systems, alternate rotation patterns, direct Transform rotation, separate rotation timers, and global time scaling. Shared idle grace and nonlinear environmental acceleration are defined in Feature 08.5.
