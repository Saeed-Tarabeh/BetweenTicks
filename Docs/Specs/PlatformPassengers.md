# Feature 07 — Moving Platform Passenger Handling

## Goal

Let a grounded, stationary player ride a solid moving platform while environmental time runs. Preserve independent player controls, gravity and solid collision response for horizontal, vertical and diagonal platform travel.

## Feature behavior

`PlayerController` owns ground support, carrier selection, jump processing and player velocity. Refresh support from the latest completed physics step before writing player movement. Reuse the solid contact rule with a minimum upward normal Y of 0.7 and a contact-relative normal separation tolerance of 0.05 units/s. Use the velocities associated with the completed step. Wall-only, underside and trigger contacts cannot establish support.

Grounding requires any qualifying contact. Give qualifying permanent ground priority and apply no carry when it qualifies. When only moving platforms qualify, retain the current carrier while it remains eligible. Otherwise select the eligible platform with the most upward qualifying normal, using each platform's best qualifying contact and a stable tie-breaker such as the platform instance ID for equal scores. Selection is independent of contact enumeration order and produces at most one carrier. An unavailable carrier contributes no transport. Its solid contact can still ground the player if it qualifies.

Use Unity's automatic 2D physics loop with these `FixedUpdate` orders.

| Order | Component | Responsibility |
|---|---|---|
| −100 | `PlayerController` | Refresh ground support and carrier selection, assign normal horizontal movement and process pending takeoff. Clear grounding and the carrier immediately on accepted takeoff. |
| 0 | `EnvironmentalTimeController` | Publish the shared multiplier from grounding, effective horizontal input, and consecutive eligible time. Passive carry adds no movement intent. |
| +100 | `MovingPlatform` | Own path and direction and set the upcoming step’s scaled and clamped kinematic velocity, including shortened arrivals and zero on held steps. |
| +200 | Player-side passenger transportation component | Ask `PlayerController` to apply carry at most once after revalidating the selected support state and carrier availability. Unity then simulates both bodies and resolves contacts. |

At +200, use the selected platform’s actual velocity after its +100 evaluation. Apply this velocity once, with no additional multiplier scaling. An eligible carrier must be active and enabled with a valid simulated kinematic body and solid collider. A valid held platform supplies zero carry. An unavailable platform supplies no carry. Revalidation checks availability and the support selection already made at −100. A velocity change for the upcoming step cannot retroactively invalidate a contact from the completed step.

Compose the dynamic player's horizontal velocity from the normal movement command and the eligible carry contribution. On eligible supported ticks, use the platform's current vertical velocity as the grounded baseline and let Unity apply gravity and resolve contacts. Replace previous carry each tick. Platform motion never advances as a consequence of the passenger pass. Each body integrates its assigned velocity through the same automatic physics step.

Accepted takeoff skips carry and uses the configured jump speed of 6.5 units/s with normal horizontal control. On the first tick that observes loss of qualifying carrier support, clear the carrier and remove any remaining carry contribution without adding an impulse. Preserve independent airborne vertical motion and solver-resolved collision response. Neither horizontal nor vertical platform momentum is inherited on takeoff or support loss. A transition to qualifying permanent ground also ends carry.

Walking with nonzero effective input or an accepted jump freezes platform motion on that same physics tick. Grounded idle and grounded opposing input both follow the Feature 08.5 grace period and ramp while support qualifies. On unobstructed paths, a stationary rider maintains stable relative position. If a solid obstacle blocks the player, Unity's solver can limit the player's motion and allow relative slip until the player separates or loses support. The platform follows the existing time rules. Author paths with sufficient rider headroom and room to separate, and avoid closed pinch points.

## Acceptance criteria

Run these checks after implementation in `MechanicsTest` with the normal automatic 2D physics loop and 0.02-second fixed timestep. Use temporary tick-labelled instrumentation or a debugger. Record effective input, `IsGrounded`, selected carrier, `SpeedMultiplier`, and velocity commands for each tested tick. Record actual `Rigidbody2D.position` and `linearVelocity` for both bodies after simulation, before the next tick writes velocities. Match samples to the tick that produced them. Restore the original scene configuration and remove temporary instrumentation after testing. Report and explain failures using the approved tolerances.

1. **Ordering and ownership.** Verify −100 → 0 → +100 → +200 with no project overrides. Confirm the player owns support and velocity, the platform owns path motion, and the passenger pass composes carry once from the upcoming step's platform velocity. Confirm grounding uses completed-step contacts and relative velocities, including when the upcoming velocity differs at a reversal or hold.
2. **Unobstructed ride and drift.** At 1.5 units/s, test offsets (2.5, 0), (0, 1.5) and (2.5, 1.5) separately. Use the default platform placement and temporarily start the player just above it in a clear setup. Let normal physics establish qualifying support and settle the rider before recording the reference `player.position − platform.position`. Complete at least five full round trips per path. After each step, verify that each axis stays within 0.02 units of the settled reference. Compare equivalent endpoint and travel direction samples across cycles and require accumulated drift of at most 0.01 units per axis. Verify stable grounding and correct carry through grace, acceleration, and full speed with zero effective input. Repeat a segment with opposing directions held and confirm cancellation. Include repeated grace periods and interrupted ramps in the ride measurements.
3. **Arrival, reversal, freeze and resume.** Include both endpoint reversals and shortened arrival steps in the ride measurements. Temporarily disable and re-enable the environmental controller mid-path in both directions and just after completed endpoint arrival while the rider remains idle. Verify no stale carry, stable grounding, and zero platform displacement during the hold and fresh grace period. Verify movement toward the retained target on the first positive tick using the scaled and clamped velocity. Apply the existing criterion 2 bounds across these transitions. For an offset that divides evenly into full steps, use the horizontal and diagonal runs to exercise shortened arrival.
4. **Walking and takeoff.** While riding each path, apply a single direction, then separately perform an accepted jump from idle. In each case verify zero platform displacement on the same tick as the input decision or accepted takeoff. Confirm normal 5 units/s horizontal command, normal airborne input response and a 6.5 units/s pre-simulation vertical takeoff command. Use the completed-step samples to compare the jump with a permanent-ground jump under equivalent clear conditions. Repeat near endpoint reversals and with different platform travel directions. Confirm immediate carrier clearing on takeoff and no inherited velocity.
5. **Stepping off and support loss.** On all three paths, including near reversals, walk off the edge and separately withdraw qualifying support during passive carry in a controlled setup, such as temporarily disabling the support collider above open space. Confirm carry ends on the first tick that observes loss of qualifying support, environmental time remains frozen while airborne, and the player falls with ordinary gravity and horizontal control without a carry impulse. Compare the before and after velocity samples with an equivalent unsupported player trajectory.
6. **Support selection and unavailable carriers.** In temporary seam and overlap setups, test transitions between permanent ground and a platform, two qualifying platform carriers, and loss of the current carrier. Confirm permanent ground priority, retention of an eligible current carrier, stable selection when a new carrier is needed, and a single carry contribution. Verify a disabled motion component supplies no carry while its qualifying solid contact can still ground the player. Verify missing or invalid carrier availability clears transport. Test isolated wall-only, underside and trigger contacts and confirm they never ground or carry the player.
7. **Solid obstruction.** Use a separate temporary side-obstruction setup with room for safe separation. Verify the obstacle limits rider movement through ordinary collisions, relative slip is allowed, and carry ends if qualifying support is lost. Confirm the platform follows environmental time without special stopping or reversal and the player receives no forced position correction.
8. **Features 01–06 regressions.** Restore the normal scene setup and repeat the existing checks for static supports and solid geometry, keyboard movement and opposing inputs, grounding and ledge falls, jumping and landing, same-tick environmental freeze and grace-then-ramp resumption, and the moving platform's solid endpoint patrol when the player is elsewhere. Confirm the original spawn, geometry, camera, platform settings and player Rigidbody2D and material settings are restored.

## Edge cases

- Carrier selection follows qualifying support reported by physics. Transport is zero during held ticks and uses the actual platform velocity on positive ticks. A player spawned above the platform remains airborne until support qualifies.
- A shortened arrival step, endpoint reversal or freeze changes the next step's carry velocity. Support is still evaluated against the completed step's contact and relative motion.
- A stationary platform with zero speed or zero travel offset can support the player with zero carry. If its motion component or environmental controller is disabled, ordinary solid contact can still support the player.
- If the current carrier becomes unavailable between support selection and transport, skip its carry. Refresh the support selection on the next player tick.
- A floor contact can ground a player who also touches a platform side. A qualifying permanent floor contact takes priority even when a platform top also qualifies.
- A solid obstruction can break relative alignment or support. The unobstructed ride tolerances apply to clear paths.

## Examples

| Situation | Expected result |
|---|---|
| Stand idle on a descending platform | The rider remains grounded during the hold, then follows the platform’s scaled descent and reversal while support qualifies. |
| Hold one direction while riding diagonally | The platform freezes that tick and normal horizontal walking applies. |
| Jump just after the platform completes an upward arrival step | The platform holds at the endpoint on takeoff and the player jumps at the configured speed without inheriting platform motion. |
| Straddle a qualifying floor and moving platform | The floor keeps the player grounded without passenger carry. |
| A wall blocks a horizontal rider with room to separate | The solver limits rider movement. The platform can slip underneath the rider while support and zero effective input keep time running. |

## Out of scope

Player parenting, direct Transform movement, teleportation, global time scaling, platform momentum inheritance, multi-platform velocity blending, crushing detection or damage, automatic platform reversal or stopping on obstruction, special obstruction recovery, rotating blades, moving doors, death, restart and unrelated gameplay systems.
