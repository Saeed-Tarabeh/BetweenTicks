# Feature 20 — Connecting Corridors implementation plan

- **Specification** — [Connecting Corridors](../Specs/ConnectingCorridors.md)
- **Milestone** — Home Assignment 03 · Agentic Workflow · Lesson 10
- **Approval** — Approved on 2026-12-15

## Task 1 — Mark the three arrivals and verify the existing route

- **Outcome** — The existing exit approaches and marked arrivals form three readable corridor connections. All four rooms remain playable from The Awakening through The Last Tick's replay endpoint.
- **Dependencies** — Feature 16 Room Progression and the merged production integrations for The Crossing, The Trap and The Last Tick.
- **Expected change scope** — The feature specification and plan, and one scene-local `Arrival Marker` each in `Assets/Scenes/TheCrossing.unity`, `Assets/Scenes/TheTrap.unity` and `Assets/Scenes/TheLastTick.unity`. Create and save the markers through Unity using existing assets. Keep scripts, scene routing, build settings, collision geometry and camera settings outside the edit scope.

### Acceptance criteria

1. **Marked arrivals.** The three scenes meet spec criterion 1, **Readable corridor approaches**.
2. **Playable connection.** The four-room Editor route meets spec criterion 2, **Three handoffs on the playable route**.
3. **Regression checks.** Recovery, time behavior and scene inclusion meet spec criterion 3, **Local recovery and existing mechanics**.

### Verification checks

| Criterion | Setup and action | Expected result |
|---|---|---|
| 1 | Inspect each marker in the Editor. Check each destination in Play Mode at 4:3 and 16:9. Walk left through the marker toward the wall, then right toward the first puzzle cue. | Record the three marker transforms and components and both aspect results. Markers and spawns stay visible, with normal movement and existing wall collision. |
| 2 | Start The Awakening in Editor Play Mode. Solve each puzzle in order and note scene loads at the three intermediate exits. Finish The Last Tick and press R. | Record one Single load per handoff, fresh local arrival and no intermediate panel. The final panel appears, and one fresh R press replays The Last Tick. |
| 3 | Use R on a destination arrival approach. Observe a shuttle carrying the idle player, then freeze machinery with movement. In The Trap deliberately walk into a frozen blade when it blocks passage. Inspect the effective build scene list. | Record one reload for each restart and fresh local state. Idle carry and movement freeze work, frozen blade contact is lethal, and only the four production rooms are enabled in order. |
| 1–3 | Inspect the saved diff and references, run Unity's compile check and existing Edit Mode suite, and check the Console after the Play Mode checks. | Only the intended marker additions appear in the three scene diffs. No compile errors, test failures or unexpected Console diagnostics. Record test totals, expected warnings and route evidence for independent review and owner verification. |

Defer Windows build verification until final game verification, following the preceding HA03 room plans.
