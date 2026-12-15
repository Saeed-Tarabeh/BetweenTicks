# Feature 16 — Room Progression implementation plan

- **Specification** — [Room Progression](../Specs/RoomProgression.md)
- **Milestone** — Home Assignment 03 · Agentic Workflow · Lesson 10
- **Approval** — Approved on 2026-12-15

## Task 1 — Share the room load queue

- **Outcome** — The existing room dispatcher accepts a validated successor path alongside the current reload request. Existing scenes remain playable with their current exit, death and replay behavior.
- **Dependencies** — Features 09–11 and 14.
- **Expected change scope** — Assets/Scripts/Environment/RoomRestart.cs. Preserve RequestRestart(), same-room death binding, disable lifecycle and Editor-only reload fallback. Keep one pending request and one in-flight guard. Represent restart explicitly so it can replace advancement before dispatch, with a single async load path. Add focused Edit Mode regression coverage for request arbitration or failure recovery where existing tests cannot exercise it.

### Acceptance criteria

1. **Dispatch priority and recovery.** Meet specification criteria 3 and 4 for the dispatcher. Reject invalid advance requests before queueing and make any failed dispatch recoverable by a fresh request.
2. **Restart compatibility.** Preserve Features 10 and 11 in the existing rooms.

### Verification checks

| Criterion | Setup and action | Expected result |
|---|---|---|
| 1 | Exercise the dispatcher in a controlled temporary scene pair with two enabled saved paths. Queue advancement twice, then repeat with restart before and after advancement, and issue a request after dispatch. Exercise invalid paths and force the load-start rejection branch using a temporary verification setup. | One load for each successful departure, restart wins in both pre-dispatch orders, in-flight requests are discarded and fresh reload is possible after a rejected start. Record source and destination paths and load counts. |
| 2 | Recompile, inspect the Console, run the full Edit Mode suite. Play The Awakening from spawn to overlay, press R, fall into the pit, then hold R across a reload. Repeat a restart in excluded MechanicsTest. | Clean compilation and no unexpected diagnostics, suite passes, overlay and controls return as expected, death and R restore spawn once, and the Editor fallback remains usable. |

## Task 2 — Connect the fixed-step exit to progression

- **Outcome** — A configured intermediate exit advances on eligible overlap. The saved Awakening remains playable through its prototype overlay while the successor room is being authored.
- **Dependencies** — Task 1, Features 08.5, 13–15.
- **Expected change scope** — Assets/Scripts/Environment/RoomCompletion.cs and the narrow completed-player hold in Assets/Scripts/Environment/MovingDoor.cs. Reuse existing overlap and stop logic. For door-equipped rooms, recognize the unsimulated player as an expected hold only for a confirmed completion of that same player, preserving structural validation and the solid panel. Scope any completion query or explicit door reference to that check. Use temporary Editor-authored source and destination scenes, including a door for the lifecycle check, and temporary build configuration. No permanent fixture or input asset changes.

### Acceptance criteria

1. **Advancing exit and baseline.** Meet specification criteria 1 and 5.
2. **Fresh arrival and departure priority.** Meet specification criteria 2 and 3.
3. **Invalid setup and completed-player hold.** Meet specification criterion 4.

### Verification checks

| Criterion | Setup and action | Expected result |
|---|---|---|
| 1 | Recompile, inspect Console, run full Edit Mode suite. Play the saved Awakening and R replay. Traverse the temporary source in Play Mode and in a Windows build with an intervening build entry between source and destination. | Clean compile and no unexpected diagnostics, suite passes, saved overlay works, and the next room loads once by its exact path without showing an intermediate overlay. Capture the effective scene lists and restore them after verification. |
| 2 | Sample destination initialization before physics, then run the grounded idle, movement, jump, passive carry and hazard checks from the spec. Arrange death and R races using temporary runtime setup and capture load callbacks. Repeat R and death in the destination. | Authored pose and state, zero initial multiplier and correct grace/ramp timing. Movement and collisions remain independent. Death wins on its exit tick, R wins before dispatch, held R does not cause another load, and later retries stay in the destination. |
| 3 | Try an empty, self, missing or excluded target and absent or foreign dispatcher. Exercise accepted-load failure recovery. Complete a door-equipped scene and inspect the last source motion tick and Console. Repeat an existing invalid door-wiring check. | Invalid exits leave gameplay available with bounded diagnostics. Fresh R recovers after dispatch failure. The completed player's door holds without warnings, stays solid, and invalid door wiring still warns. |

Record actual results and owner Play Mode verification per task before review. Author shipped links as part of the corresponding room integrations, starting with The Awakening → The Crossing, and verify each actual link against this specification.
