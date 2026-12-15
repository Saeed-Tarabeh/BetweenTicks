# Feature 16 — Room Progression

## Goal

Support the HA03 route from The Awakening through The Crossing, The Trap and The Last Tick. Crossing an authored room boundary starts the destination at its own spawn with a fresh puzzle. This feature supplies the transition mechanism for the Backlog's connected rooms and complete gameplay flow.

## Feature behavior

Keep one gameplay scene loaded at a time. Author short corridors within the adjacent room layouts when those rooms are built. Place the advancing trigger at the outgoing boundary after any source-side corridor segment, with the incoming path starting at the destination's authored spawn. The transition uses an async single-scene replacement with no intentional delay, fade or confirmation.

| Field or object | Configuration |
|---|---|
| Exit marker | Existing scene-local RoomCompletion and BoxCollider2D trigger, with the assigned local player. Leave The Awakening's approved trigger dimensions and position intact for this feature. |
| Exit behavior | Existing completion panel by default. For an advancing exit, explicitly select progression and assign the same-room RoomRestart plus the destination's exact saved scene path. |
| Route | The Awakening → The Crossing → The Trap → The Last Tick. The Last Tick's finishing behavior belongs to the final ending feature. |
| Destination | Enabled in the effective build scene list for a shipped link. Owns one fully wired player, fixed camera, environmental time controller and local death/restart setup. |

RoomCompletion retains the same fixed-step overlap check, living-player eligibility and once-per-instance completion latch. In panel mode preserve Feature 14, including validation before stopping the player. An advancing exit requests a valid destination before committing completion, then disables the controller, clears body velocities, suspends simulation and emits Completed once. The intermediate exit shows no prototype panel. Use an explicit mode so missing progression wiring produces a configuration diagnostic. Destination paths keep routing independent of build-list ordering.

RoomRestart remains the scene-local owner of the pending load and in-flight guard. Death and R retain RequestRestart() and request the source scene. An eligible exit queues advancement through the same dispatcher. Dispatch in the next available Update. A pending source restart wins over advancement until dispatch, regardless of request order. Once any load is dispatched, further requests in the departing room are ignored. Death remains first in the fixed loop at −200 and disqualifies exit completion at −150. R in the destination restarts the destination and retains release-before-rearm across scene replacement.

Destination scene initialization uses the same lifecycle as a room reload. Before its first simulation, the authored player is alive, enabled and simulated at spawn with fresh input, velocity, jump, grounding and carrier state. The camera and machinery start at their authored poses, including platform direction, blade phase and door cycle where present. The multiplier starts at zero and the destination computes eligibility from its own physics contacts and current input. Preserve the 0.06-second grounded idle grace and 0.50-second smoothstep ramp, immediate freeze on movement or airborne state, passive carry eligibility, independent player physics and active hazard collision during ordinary freeze. Preserve existing fixed execution orders and Time.timeScale.

Future main-menu Play starts The Awakening by explicit scene identity. Future pause Restart calls the current room's RequestRestart(). When menu navigation and pause are implemented, their scene loads must coordinate with the active room's dispatch guard and restore any menu-owned pause state before gameplay starts. The final ending can use the existing panel-style completion and Completed signal for its own presentation and return-to-menu flow. This feature introduces no persistent run object.

## Acceptance criteria

1. **Authored exit routing.** In a temporary copy of The Awakening, wire an advancing exit to a temporary destination using the exact path. Reach it with normal input and observe one completion and one scene load, even if the player overlaps the exit across multiple fixed ticks. Verify no intermediate completion overlay and one active destination player and camera. Verify the unchanged saved Awakening still shows Prototype Complete and R replays it.
2. **Fresh arrival.** Approach after moving machinery and using movement and jump. Sample the destination before its first simulated step and check its authored spawn, live controller and simulated body, zero initial velocities, fresh contacts and carry state, initial machinery poses and zero multiplier. With neutral input on flat ground at a 0.02-second fixed step, count eligible ticks 1–3 at zero, 4 above zero and 28 at one. Verify move and jump work, effective input freezes machinery, idle carry still qualifies and frozen hazards remain dangerous.
3. **One transition per departure.** Test simultaneous hazard and exit overlap, R before and after the exit queues within the same pre-dispatch window, and R during an in-flight advance. Observe source reload for death or queued R and a single destination load once advancement is in flight. Hold R across a load, verify release has no effect and confirm a new press or death reloads the current scene.
4. **Configuration and recovery.** Exercise empty, self, missing and excluded destination paths and a missing or foreign dispatcher reference. An advancing exit with invalid setup leaves the player controllable and produces a bounded diagnostic. Exercise a load-start failure after an accepted request and confirm a fresh R can reload the stopped room. Verify an advancing exit in a door-equipped fixture holds the door quietly while the completed player is unsimulated.
5. **Windows scene inclusion.** In a temporary Windows build containing both fixtures, prove explicit routing even when the destination is separated from its source in build order. Keep MechanicsTest and SampleScene excluded. Restore the production scene list and remove temporary fixtures.

## Edge cases

- Excluded saved scenes retain the current Editor-only reload path for local restart. Progression requires an enabled build entry even in Editor Play Mode so missing shipped wiring surfaces early.
- If Unity rejects dispatch or returns no load operation after prevalidation, report the failure, release the guard and allow a fresh R to reload the source. The committed completion pose holds until reload.
- An exit mode change must be authored before play. Position arrival clear of exit triggers and hazards so startup never chains progression or immediately restarts.

## Examples

| Situation | Expected result |
|---|---|
| The Crossing later ships with a link to The Trap | Its advancing exit loads The Trap at The Trap's authored start. R there reloads The Trap. |
| The Awakening is played before its successor is ready | Its prototype panel and R replay still work. |

## Out of scope

Room and corridor construction, production link activation, menus, final ending presentation, checkpoints, saves and level selection. Enable each production link with its destination room's approved integration, once that room is playable and included in the build.
