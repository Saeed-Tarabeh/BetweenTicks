# Feature 17 — The Crossing

## Goal

Make room 2 of HA03 a step up from The Awakening. The player calls a shuttle by standing still, rides it while watching a second shuttle, and freezes both at a reachable alignment to transfer over one continuous pit.

## Feature behavior

Author `Assets/Scenes/TheCrossing.unity` in Unity. All dimensions and positions below are in world units on the gameplay plane. Use simple sprites and the existing 2D lighting setup. Banks and decks share a top at Y = 0. Colliders match their visual footprints unless marked visual only.

| Field or object | Configuration |
|---|---|
| Start bank | X = −8 to 0, Y = −1 to 0. Player spawns at (−6, 0.5). Provide a clear entry approach from spawn and a small visual-only takeoff mark at X = −0.6. |
| Exit bank | X = 32 to 39, Y = −1 to 0. Clear exit approach leads to the green doorway centered at (37.5, 1.1), size 1.6 × 2.2. |
| Perimeter | Solid walls X = −8.5 to −8 and X = 39 to 39.5, each Y = −1 to 5. Open pit between banks, with no other supports. |
| Shuttle A | Orange solid box, 2.0 × 0.25, center initially (12.5, −0.125), travel offset (−9, 0), speed 1.5 units/s. Reverses at X = 3.5 and 12.5. |
| Shuttle B | Amber solid box, 2.4 × 0.25, center initially (27.5, −0.125), travel offset (−9, 0), speed 0.75 units/s. Reverses at X = 18.5 and 27.5. |
| Timing cues | Thin muted tracks showing each shuttle's travel, with end marks below deck level. Use matching colors to distinguish routes. Tracks and marks have no colliders. The right end of A and left end of B form the visible transfer cue. |
| Player | Reuse the approved player, solid 0.75 × 0.9 collider, dynamic body, gravity scale 1, horizontal speed 5 units/s, jump speed 6.5 units/s and shared input. Keep passenger transportation and set local EnvironmentalDeath Fall Death Y to −4. |
| Time and restart | One EnvironmentalTimeController bound to this player and shared by both shuttles. Grace 0.06 s, smoothstep ramp 0.50 s. Both platforms use the verified MovingPlatform setup with simulated kinematic bodies, Z rotation locked and solid box colliders. Assign local death to RoomRestart and reuse ManualRoomRestartInput with Player/Restart. |
| Camera | Fixed orthographic, centered at (15.5, 0.75, −10), size 19. At 4:3 it shows about X = −9.83 to 40.83 and Y = −18.25 to 19.75. At 16:9 it retains vertical framing and expands horizontally. |
| Intermediate endpoint | Reuse RoomCompletion in PrototypePanel mode at the doorway with a local 1.6 × 2.2 trigger and local player death reference. Use an initially hidden overlay patterned on Feature 14, reading “The Crossing Complete” and “Press R to replay.” When The Trap is ready, its integration can reuse this reserved boundary for progression. |

Keep the fixed-step order at death −200, completion −150, player control and grounding −100, environmental time 0, shuttle motion +100, and passenger transportation +200. Effective horizontal input or an airborne player holds both shuttles immediately at their retained poses and patrol progress. Grounded neutral input, including passive carry, resumes both from the same current-tick multiplier. The rider uses the supporting shuttle's actual current-tick velocity. Player physics, collision and fall detection remain active through a hold. With neutral grounded input, eligible ticks 1–3 hold, tick 4 first moves and tick 28 reaches full speed at 0.02 s per tick. Keep global time and shared tuning intact.

### Intended route and timing

1. Walk to the takeoff mark. Wait until A is near the left end, center X = 3.5–4.8. Jump right and aim for its center, then release direction before landing. The target is 4.1–5.4 units from the mark. Catch A on either side of its reversal.
2. Ride A with neutral input. Watch the gap close between A's right end and B's left end. From a centered ride, transfer when A is at X ≥ 12.05 and B at X ≤ 18.725. Aim 0.6 units left of B's center, release direction there and land. Nominal travel is 5.40–6.075 units. Use the player's actual X if off-center and re-center with a short input if needed.
3. Ride B right. If it was still moving left on landing, wait through the reversal. Jump right when B's center is X ≥ 27 and the player's center is X ≥ 26.4. Aim for X = 32.5 or farther, then walk to the doorway. The recommended target is at most 6.1 units from the takeoff cue.

Let effective patrol time be the sum of each fixed timestep multiplied by the shared multiplier. At full speed A takes 6 seconds per leg and B 12. From the authored poses, first boarding is around effective time 5.13–6.87 s. A reaches the right endpoint and B the left endpoint around effective time 12 s, with a nominal centered transfer window of 11.70–12.30 s. Jumping holds that alignment for the entire flight. The same alignment returns about every 24 effective seconds. If a transfer is missed, remain on A for another pass. Plan to verify the repeat after endpoint clamping and multiple holds in Unity. Dismount near B's right reversal, with about 1.33 full-speed seconds across both sides of the reversal for B center X ≥ 27. Initial idle and post-landing smoothing add real time to the effective clock. Use visual cues in play.

The approved equal-height reach is about 6.6 units at the fixed step. Using 6.7 units as a conservative upper bound and 0.375 units of player overhang per edge, the largest two-jump span via stationary A is 2 × 6.7 + 2.0 + 4 × 0.375 = 16.9 units. B's nearest left edge is X = 17.3, leaving 0.4 units of margin. A alone cannot reach the exit. A jump from A at its furthest right can reach B only with B's center at or below X = 22.15. A jump from B can reach the exit bank only with B's center at or above X = 23.35. B must carry the player between those ranges. Wall tops exceed the jump's approximately 2.15-unit rise. Verify jump contacts and bypass cases in Unity.

### Arrival, death and restart

Enable The Crossing as the second build scene with The Awakening first. Once the saved room is playable, switch The Awakening's existing doorway to Progression and assign its local RoomRestart and the exact destination path `Assets/Scenes/TheCrossing.unity`. Preserve its trigger footprint and puzzle. Its exit requests one async Single load with no intermediate overlay. Keep one player and one camera in the arriving scene. Use the safe start bank as the incoming corridor and the exit approach as the outgoing segment.

A pit miss crossing the local death line reloads The Crossing once. R while grounded, riding, airborne or at the completion overlay also reloads The Crossing. Sample fresh arrival and reload before the first simulated step for authored spawn, live player with zero velocity, fresh jump, grounding and carrier state, authored shuttle poses and initial direction toward decreasing X, hidden panel and zero multiplier. Holding R across a load follows the existing release-before-rearm rule. Preserve source restart priority until dispatch and in-flight suppression under Feature 16.

## Acceptance criteria

1. **Authored room and readability.** Inspect saved geometry, references and timings against the table. With 4:3 and 16:9 views, see both full patrols, the spawn, all jumps and the doorway. Verify solid support only at listed surfaces and visible motion cues from the start and on A.
2. **Repeatable timed crossing.** Complete three consecutive clean runs using normal controls, covering A boarding before and after its near reversal, a transfer on each side of the alignment, and a deliberately skipped transfer followed by recovery on the next shared alignment. Include a dismount near the earlier end of its cue. Record actual cue ranges and sample both shuttles and the rider before and after physics steps. Both shuttles hold on inputs and jump, landings restart the approved timing, and idle carry follows the platform once with no more than 0.02 units of settled relative drift per axis across each ride.
3. **Route constraints.** Try the immediate jump, direct bank-to-bank jump, bank-to-B jump, an edge-to-edge route via stationary A at representative positions, skipping B, traversing via B held at transfer positions, and ordinary perimeter jumps. Confirm both rides are required, and no hidden support or accidental collision creates a shortcut. If a route bypasses either ride, bring the measured case back for spec revision before linking the production rooms.
4. **Death, completion and restart.** Miss boarding, transfer and dismount separately. Each fall yields one death/reload at the local boundary. Press R on each bank, on each shuttle, airborne and after completion. Hold R over one reload, release, then press again. Each fresh press reloads once, and all fresh starts restore authored state. Reach the doorway alive and confirm one completion, stopped player and shuttles, visible overlay and working replay.
5. **Production progression.** Play the saved Awakening from spawn to its doorway in Editor and Windows. Verify one Single load of the exact path, no intermediate overlay, fresh arrival, responsive movement and working timing/carry. Verify fall and R reload The Crossing and a fresh R before leaving The Awakening reloads The Awakening. Use a temporary probe to check pre-dispatch restart priority at the actual exit and in-flight suppression. Check build ordering and exclusions, remove temporary fixtures and verify no unexpected diagnostics.

## Edge cases

- A jump after losing support can be rejected. The marked takeoff leaves room before the lip.
- A missed timing window can be recovered by waiting on solid support. A jump that misses both decks eventually hits the death line.
- Opposing horizontal inputs cancel under the existing eligibility rules. Stepping on a deck with effective horizontal input keeps its time held until input is released.
- Near reversal, a platform may command a shorter final step. Use actual pose and velocity for verification, and use the visible gap to choose takeoff.

## Examples

| Situation | Expected result |
|---|---|
| A is at the far initial end and the player runs right | Time holds while the player moves. The player can stop safely at the mark and call A. |
| The rider waits until the decks are closest and jumps | Both shuttle poses hold, making the transfer a jump to a stationary target. |
| The rider sees B moving away and chooses to wait | A reverses and brings the rider back for the next alignment. |
| The player reaches The Crossing doorway | A local provisional completion appears. R replays The Crossing. |

## Out of scope

The Trap, The Last Tick, mandatory hazard or door timing, the final ending, menus, changes to shared scripts or input, final art and audio.

