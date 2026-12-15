# Feature 18 — The Trap implementation plan

- **Specification** — [The Trap](../Specs/TheTrap.md)
- **Milestone** — Home Assignment 03 · Agentic Workflow · Lesson 10
- **Approval** — Approved on 2026-12-15

## Task 1 — Author and connect The Trap

- **Outcome** — The third room is playable from a Windows build or Editor, via the existing first two rooms, and ends with local completion and replay.
- **Dependencies** — Approved Feature 18 documents. The Crossing Task 2 merged to the intended base. Existing RotatingBlade, environmental time, death, restart and progression components available.
- **Expected change scope** — This plan and spec, `Assets/Scenes/TheTrap.unity` and its Unity-generated metadata, `Assets/Scenes/TheCrossing.unity` for exit mode, local dispatcher, path and Canvas removal, and `ProjectSettings/EditorBuildSettings.asset` for build order. Author and verify The Trap standalone in Unity before connecting it within the same task. Keep verification output disposable.

### Acceptance criteria

1. **Playable timed corridor.** Meet spec criterion 1, **Hazard timing and traversal**.
2. **Death and replay.** Meet spec criterion 2, **Local lifecycle**.
3. **Three-room route.** Meet spec criterion 3, **Production progression**.

### Verification checks

| Criterion | Setup and action | Expected result |
|---|---|---|
| 1 | Inspect the saved Trap scene and view both aspect ratios. In Editor Play Mode try an immediate run and jump at A, then wait at each mark and cross near horizontal. Let one cue pass before crossing. | Both sweeps and the exit are visible. Initial vertical A blocks traversal by lethal overlap, cues recur, idle moves the blades and movement holds them while the player passes. |
| 2 | In The Trap, touch a frozen bar, then complete a clean route and press R from the panel. | One local load for the contact and one for R, with authored spawn, vertical bars and a hidden panel. Completion shows the local panel and stops the player and blades. Use a scene-load callback or equivalent observation to count loads and sample fresh state. |
| 3 | Inspect both exit references and the effective build list. Compile, inspect the Console, run the existing Edit Mode suite, and have the owner play the saved three-room route once in Editor. | Both transitions load the exact next scene in Single mode without a source overlay. The owner reaches the Trap panel and can replay. Build order and exclusions match the spec. Record compile, test, Console and gameplay outcomes for independent review. |

Defer Windows build verification until the final game is complete. Use the existing suite and the targeted room checks above for HA03. Remove any temporary verification fixtures before review.
