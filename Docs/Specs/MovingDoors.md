# Feature 15 — Moving Doors

## Goal

Give HA03 rooms a reusable timing obstacle. The player waits on safe ground for enough clearance, then moves to freeze the door and cross.

## Feature behavior

A vertical solid panel starts closed, opens automatically, waits at full open, closes automatically and reverses after reaching fully closed. Capture both endpoints from the authored position and lift distance at initialization. At full open, hold for the configured duration in **environmental seconds**. Advance that timer by fixed timestep × the shared multiplier. The step that confirms open arrival is the first dwell step. If a step finishes the dwell, start closing on the next eligible step. With zero dwell, the first eligible step after confirmed open arrival starts closing. At fully closed, the first eligible step after confirmed arrival starts opening. Discard unused travel and any dwell overshoot. The open hold gives the player time to read the opening. Immediate reversal at closed keeps the cycle simple.

| Field or object | Configuration |
|---|---|
| Environmental Time Controller | Explicit reference to the room controller. |
| Player Collider | Explicit reference to the same room player's solid collider for obstruction checks. |
| Lift Distance | Positive world-space distance along +Y in Unity units. Fixture uses 1.25 units. |
| Speed | Positive maximum panel speed in units/s. Fixture uses 1.5 units/s. |
| Open Hold | Nonnegative duration in environmental seconds. Fixture uses 0.50 s. |
| Panel | Simulated kinematic Rigidbody2D with Z rotation locked and interpolation disabled. One matching enabled non-trigger BoxCollider2D. |
| MechanicsTest fixture | Panel center (−1, 0.75) closed, size 0.50 × 1.50. Static lintel center (−1, 2.65), size 0.80 × 2.30. Place a visible panel and pocket over the existing floor. |

The lintel covers the panel's exposed top and the upper route. Its overlap with the retracting panel forms the pocket. Check clearance under the lintel with the existing 0.90-unit-high player. At full open, the panel bottom is 1.25 units above the floor. From beside the opening, move through before releasing input. With the existing 5 units/s horizontal speed, clear the panel from a center 1 unit before its centerline to 1 unit beyond in about 0.40 s. The panel stays held during that crossing. A missed opening returns on the next cycle. Keep safe waiting areas on both sides and keep moving-platform passenger routes outside the door's sweep and clearance area. This fixture demonstrates the puzzle without changing The Awakening or designing a production room.

`MovingDoor` in `Assets/Scripts/Environment/` owns motion, dwell and obstruction. Use the existing −200 death → −150 completion → −100 player → 0 environmental time → +100 machinery → +200 passenger sequence. The door reads the same current-tick multiplier as platforms and blades. For a travel step, cap displacement at speed × fixed timestep × multiplier and clamp to the remaining distance. Use the actual completed Rigidbody2D pose to confirm arrival and command displacement divided by the timestep as velocity. Zero multiplier holds pose, travel direction and elapsed dwell. Ordinary player movement, gravity, grounding, solid contacts and hazard detection continue. Grounded passive carry remains idle and other machinery continues when a door is locally obstructed.

Before commanding movement in either direction, test the proposed panel sweep against the assigned player's solid collider, allowing for physics contact clearance and the player's possible approach during that simulation step. A conservative check is acceptable if the authored opening and crossing remain usable. Use the active fixed-step and collider geometry. Take account of gravity and the player's current velocity where relevant. The fixture separates the door from carrier routes so pending +200 carry cannot enter the sweep. If the step could bring the panel into the player or create a pushing contact, hold the entire step at zero velocity. Preserve position, target and cycle phase. Do not back up, restart the cycle, crush, kill, push or reposition the player. The solid collider stays enabled. On the first positive eligible step with clearance, resume toward the retained target with that step's budget. Effective input or airborne movement can keep the door frozen even after the obstruction clears.

Reloading the room restores the authored closed pose and initial cycle. Death or completion prevents further motion through the existing player and environmental-time flow. Disabling the motion component stops the body immediately and preserves progress. Re-enabling uses the current shared multiplier. Missing or invalid required wiring or non-finite, out-of-range settings hold motion with a bounded diagnostic. Loss of an assigned runtime dependency holds motion. Never move without a usable obstruction check.

## Acceptance criteria

Measure completed poses in MechanicsTest at the existing 0.02-second fixed step. Pair the pre-simulation multiplier and door velocity with the completed pose before the next command.

1. **Fixture and ownership.** Verify the authored geometry, explicit room references, enabled solid collider and fixed-step order. Confirm the fixture is outside the shuttle route and excluded from the build. The Awakening's scene and build entry are preserved.
2. **Travel and hold.** Check that default startup idle holds the first three eligible ticks, then produces 0.00014016 units of unclamped travel on tick 4 and 0.03 units at full speed. Compare commanded and completed displacement against scaled, clamped travel within 0.00001 units. Check both endpoints, shortened arrival, repeat cycles, the 0.50 environmental-second open hold and immediate eligible reversal at closed. Verify no overshoot or catch-up.
3. **Freeze and shared time.** Interrupt opening, open dwell and closing with grounded input, blocked input and accepted takeoff. Confirm zero displacement and zero dwell advancement whenever the shared multiplier is zero. After grounded idle, observe retained direction or remaining dwell through the existing grace and ramp. While carried with zero input on the separate shuttle, observe normal resumption.
4. **Obstruction and collision.** Stop grounded under the open door and let it attempt to close. Confirm the first unsafe command is zero and a sustained block leaves the panel solid and at the same pose and direction while other machinery runs. Confirm no overlap, clipping, death or measurable displacement attributable to the door by comparison with a stationary-door run. Repeat near both panel sides, with a step large enough to reach across the player if unchecked, and with player contact near the pocket while opening. Move the player clear, verify the input hold, then idle and verify closing resumes with no automatic reopening.
5. **Puzzle and recovery.** Verify a closed and a partially open door with insufficient clearance block movement, a closed door cannot be jumped over via the lintel, and the full opening can be crossed in both directions. Wait through a missed window and cross on a later cycle. Restart with R while held and after obstruction, then trigger an existing hazard death. Verify the authored door state and normal restart flow in each case. Replay The Awakening through completion and R. Check controller availability, motion disable/re-enable and invalid configuration in MechanicsTest, then restore test changes.

## Edge cases

- An initially occupied or intersecting panel is an invalid fixture placement. Hold motion on overlap and use safe spawn or room restart to recover.
- Contact at the panel's edge may conservatively hold the step until the player gives the door clearance. Both sides provide space to step back.
- A zero open hold leaves a traversable interval if the panel's actual open clearance and speed allow it. Positive lift and speed alone do not guarantee a valid puzzle layout.

## Examples

| Situation | Expected result |
|---|---|
| Player waits outside the opening, then crosses at full clearance | The panel stops as effective movement begins. Normal solid collision remains active. |
| Player stops under the panel | The panel can approach during idle but holds before an unsafe step. |
| Player walks clear and stops | Movement holds the door, then eligible idle resumes the retained closing motion. |

## Out of scope

Pressure plates, switches, crushing machinery, door hazards, door passenger carry, door-to-door or platform-to-door interaction, new production room layouts, progression, menus, art and audio.
