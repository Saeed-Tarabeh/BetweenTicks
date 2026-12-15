# Feature 19 — The Last Tick implementation plan

- **Specification** — [The Last Tick](../Specs/TheLastTick.md)
- **Milestone** — Home Assignment 03 · Agentic Workflow · Lesson 10
- **Approval** — Approved on 2026-12-15

## Task 1 — Author and connect The Last Tick

- **Outcome** — Four playable rooms in sequence, ending at The Last Tick's local completion and replay panel.
- **Dependencies** — Owner approval of both Feature 19 documents, The Trap Task 1 merged, and the existing movement, machinery, death, restart and progression components.
- **Expected change scope** — Both Feature 19 documents, `Assets/Scenes/TheLastTick.unity` and its Unity-generated metadata, `Assets/Scenes/TheTrap.unity` for exit wiring and prototype Canvas removal, and `ProjectSettings/EditorBuildSettings.asset` for scene inclusion. Author the scene in Unity and verify standalone play before connecting it within this task.

### Acceptance criteria

1. **Combined traversal.** Meet spec criterion 1, **Readable combined puzzle**.
2. **Room lifecycle.** Meet spec criterion 2, **Local recovery and finish**.
3. **Connected route.** Meet spec criterion 3, **Four-room route**.

### Verification checks

| Criterion | Setup and action | Expected result |
|---|---|---|
| 1 | Inspect saved references, patrol and camera at 4:3 and 16:9. In Play Mode try the direct pit jump, then board near the left mark, ride with neutral input and jump near the right mark. Wait at the blade and door cues and cross each while holding input. Deliberately skip a cue. From outside the closed door try walking and jumping against it. | Cues are visible and the direct jump fails. The rider stays supported while all three machines advance on idle. Input or takeoff holds their poses while the player moves independently. A later cue works, and the closed door and pocket block passage. |
| 2 | Miss the shuttle into the pit and touch the frozen blade on separate attempts. Stop below the open door until it tries to close, then move clear. Finish and hold R through replay, release, and press again. | Each death or fresh R yields one local load, with authored poses, hidden panel and initial zero multiplier. The door holds before unsafe contact and resumes when clear and idle. Completion stops all machinery and shows the panel. A held R adds no extra load. Record load counts and fresh-state observations. |
| 3 | Inspect the effective build list and saved exit wiring. Compile in Unity, check the Console and run the existing Edit Mode suite. Have the owner play the saved four-room route with normal controls in Editor and replay the last room. | Successful compile and suite, no unexpected Console diagnostics, and one Single load per intermediate exit without an overlay. The owner reaches The Last Tick's panel and can replay. Record the results for independent review and remove temporary verification fixtures. |

Use the existing suite and targeted Editor checks for HA03. Defer Windows verification until final game verification.

