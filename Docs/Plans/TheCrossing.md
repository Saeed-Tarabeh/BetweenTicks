# Feature 17 — The Crossing implementation plan

- **Specification** — [The Crossing](../Specs/TheCrossing.md)
- **Milestone** — Home Assignment 03 · Agentic Workflow · Lesson 10
- **Approval** — Approved on 2026-12-15

Use one task branch and pull request at a time after approval. Preserve both approved documents on the first task branch. Author serialized objects through Unity Editor or supported Unity CLI operations. Use the existing scripts and shared Input Actions asset. Capture actual results per criterion, then complete independent review and owner Play Mode verification before advancing to the next task.

## Task 1 — Author and validate the standalone puzzle

- **Outcome** — The Crossing plays from spawn to provisional completion when opened directly in the Editor. Saved The Awakening still plays through its existing Prototype Complete panel and R replay.
- **Dependencies** — Approved Feature 17 documents, merged Room Progression, and the verified player, moving platforms, environmental smoothing, passenger handling, death and restart components.
- **Expected change scope** — Approved spec and plan on the first branch, plus `Assets/Scenes/TheCrossing.unity` and its Unity-generated metadata. Author banks, walls, player, shuttles, marks, camera, light, time/restart roots, doorway and completion UI. Use disposable runtime probes for measurements and remove them before review. Keep The Crossing out of the effective build list until Task 2.

### Acceptance criteria

1. **Room and route.** Meet specification criteria 1 **Authored room and readability**, 2 **Repeatable timed crossing** and 3 **Route constraints**.
2. **Local lifecycle.** Meet specification criterion 4 **Death, completion and restart** through direct Editor Play Mode. Verify the existing Awakening route still completes and replays.

### Verification checks

| Criterion | Setup and action | Expected result and evidence |
|---|---|---|
| 1 | Recompile, inspect saved Inspector wiring, then open The Crossing at 4:3 and 16:9. Run existing Edit Mode suite. | One player, camera, room time controller and dispatcher. Two correctly wired decks and complete framing. Compilation and suite pass. Record counts and distinguish expected validation warnings from unexpected diagnostics. |
| 1 | Run the spec's three clean routes with standard input. Sample effective input, grounded/carrier state, multiplier, current-tick shuttle velocities and completed positions across takeoffs, landings, reversals and idle carry. Deliberately let the first transfer alignment pass in one run. | Boarding works on both sides of A's reversal, each side of the transfer cue works, the alignment recurs, and a dismount at the earlier cue lands safely. Record actual X values, window durations, held poses, drift and fixed-step timing. Submit any required changes to approved settings for renewed approval. |
| 1 | Try the spec's bypass cases with normal inputs and representative frozen snapshots. Measure the collider edges and log support transitions. | No bypass, wall climb or unintended support. Stationary A cannot bridge start to B and stationary B cannot bridge A to exit. |
| 2 | Miss each jump separately. Use R at the spec's listed positions and across one load. Reach the local exit, then replay. Count deaths, completions and scene loads and sample fresh state before physics. | One reload per death or fresh R, one completion and working replay. Restore authored poses and directions, hidden panel, live player and zero initial multiplier. Held R and release cause no additional load. |
| 2 | Play the saved Awakening from spawn through its original shuttle route, finish and replay. Inspect the working tree and Console. | Prototype Complete appears and R replays The Awakening. Saved Awakening, build list and shared files match base. Remove probes and report zero unexpected Console errors or warnings in normal gameplay. |

## Task 2 — Activate the production route

- **Outcome** — Windows and Editor players start in The Awakening, cross into The Crossing and can finish or replay the second room.
- **Dependencies** — Task 1 independently reviewed, owner-verified and merged. Feature 16 dispatcher and exit integration available on the intended base.
- **Expected change scope** — `Assets/Scenes/TheAwakening.unity` and the effective build scene list (`ProjectSettings/EditorBuildSettings.asset` for the current configuration). Add The Crossing as enabled after The Awakening. Switch the existing doorway to Progression, assign its local dispatcher and exact path, clear the completion panel reference and remove the now-unused prototype-only Canvas from The Awakening. Retain the existing doorway visual and trigger footprint. Create any temporary probes and Windows verification output for verification only.

### Acceptance criteria

1. **Production transition and fresh arrival.** Meet specification criterion 5 **Production progression** in Editor and in the built executable.
2. **Lifecycle and scope regression.** Preserve specification criterion 4 for The Crossing after real arrival. Verify the source restart priority, one-load guard and authored build exclusions.

### Verification checks

| Criterion | Setup and action | Expected result and evidence |
|---|---|---|
| 1 | Inspect saved source exit wiring and build list, compile, check Console and run existing Edit Mode suite. Build Windows with the effective list and open the executable. | Source remains first, destination second, and SampleScene and MechanicsTest are excluded. Only intended serialized changes. Record compile, suite and build outcomes. |
| 1 | In Editor and Windows, use normal controls on the saved route from Awakening spawn to its doorway, then cross The Crossing through its provisional finish. Observe scene callbacks and sample the destination before its first step in an instrumented run. | One completion and one Single load of the exact destination, without a source overlay. One live player and fixed camera, correct initial poses and zero multiplier. The second room responds to movement, jump, idle and carry and finishes with its own panel. Record an owner physical-control run in Editor and Windows. |
| 2 | In the source, use a fresh R before leaving. At the saved exit, use a temporary runtime observer to request restart before dispatch both before and after the advance queues. Request R during an already-dispatched advance. | Pre-dispatch restart reloads the source each time. In-flight restart is ignored and arrival occurs once. Record paths, counts and request timing. |
| 2 | After real arrival, intentionally fall, press and hold R through a reload, release and press again. After another successful run, replay from the panel. | One current-room reload per death or fresh R. No additional load on hold or release. Authored destination state returns and The Awakening does not reload. Remove probes and fixtures and check the final scope and Console. |

