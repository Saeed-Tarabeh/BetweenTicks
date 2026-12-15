# Feature 15 — Moving Doors implementation plan

- **Specification** — [Moving Doors](../Specs/MovingDoors.md)
- **Milestone** — Home Assignment 03 · Agentic Workflow · Lesson 10
- **Approval** — Approved on 2026-12-14

## Task 1 — Implement the reusable moving door

- **Outcome** — A working solid door with the complete cycle, shared environmental time and player obstruction handling. Verify in a temporary MechanicsTest fixture. The Awakening remains playable.
- **Dependencies** — Existing player controller, environmental time controller, Physics2D and room reload.
- **Expected change scope** — `Assets/Scripts/Environment/MovingDoor.cs` and Unity-generated metadata, plus the approved specification and plan on the first task branch. Create the specification fixture temporarily through Unity and discard it after verification. Task 1 also permits the read-only `ControlsPlayerBody(Rigidbody2D)` ownership query in `Assets/Scripts/Environment/EnvironmentalTimeController.cs` solely for validating the moving door's assigned player collider. Preserve the controller's existing timing and gameplay behavior. All other shared-system modifications and saved scenes are outside Task 1 scope.
- **Task 1 scope amendment** — Approved on 2026-12-15. The ownership query lets the door reject a collider on a different player body in the same room and hold motion safely.

### Acceptance criteria

1. **Cycle and ordering.** Meet spec 1 **Fixture and ownership** for component and temporary wiring, spec 2 **Travel and hold** and spec 3 **Freeze and shared time**.
2. **Safe motion and lifecycle.** Meet spec 4 **Obstruction and collision** and the dependency, disable and invalid-configuration portions of spec 5 **Puzzle and recovery**.
3. **Existing route.** Preserve the The Awakening start-to-exit route, completion and replay in spec 5.

### Verification checks

| Criterion | Setup and action | Expected result |
|---|---|---|
| 1 | Build the specified fixture temporarily in Unity. Inspect component references and execution order. Log pre-simulation commands and completed poses during startup, full cycles and interrupted travel and dwell. Include a shortened arrival and temporary zero dwell. | Match spec timing and pose tolerance. Held ticks spend no time or distance. Record tick samples and maximum pose error. |
| 1 | Apply blocked input and jump during each cycle phase. Release input and repeat while riding the separate platform with zero input. | Log matching door and controller tick decisions, normal player control and ordinary passive carry. |
| 2 | Idle under the door and near each edge. Compare with a stationary panel. Temporarily increase speed to challenge the full-step obstruction check. Check upward obstruction, clear the path, then stop. Disable and re-enable motion, disconnect required references and exercise invalid settings. | No overlap or forced movement. The unsafe command is zero and the next safe positive command follows the retained target. Record pose and player displacement comparisons, dependency holds and expected bounded diagnostics. Remove instrumentation and discard temporary fixture. |
| 3 | Recompile in Unity after each implementation step and inspect Console. Run full Edit Mode suite and play The Awakening through completion and R. | No new compile errors or unexpected Console messages. Full suite passes. Existing route, completion and replay work. Record actual results for independent review. |

## Task 2 — Author and verify the MechanicsTest door puzzle

- **Outcome** — A saved, repeatable door puzzle for evaluating clearance, obstruction and recovery. The Awakening remains playable as the existing build entry.
- **Dependencies** — Task 1 reviewed and verified.
- **Expected change scope** — `Assets/Scenes/MechanicsTest.unity`, authored through Unity. Add the panel, lintel and their visuals and wire room-local references. Temporary probes or Play Mode variations are discarded before handoff.

- **Task 2 scope amendment** — Approved on 2026-12-15. Task 2 also permits changes to `Assets/Scripts/Environment/MovingDoor.cs` and its regression tests solely to correct the unexpected validation warning during normal player death. Preserve the safe hold, bounded warnings for invalid wiring, and existing movement, timing, collision and restart behavior.

### Acceptance criteria

1. **Saved fixture.** Meet spec 1 **Fixture and ownership** and confirm the authored timing and actual clearance from specs 2 and 5.
2. **Playable puzzle.** Meet spec 4 **Obstruction and collision** and spec 5 **Puzzle and recovery** in the saved scene. Preserve the separate platform passenger and blade loops from spec 3.

### Verification checks

| Criterion | Setup and action | Expected result |
|---|---|---|
| 1 | Reopen the saved scene. Inspect positions, panel body, collider, controller and player references, visual alignment and build scene list. Enter Play Mode from the saved scene and observe a full cycle. | Fixture matches the spec, the open hold occurs, the panel clears the floor by 1.25 units and only The Awakening is enabled for the build. Record Inspector and scene evidence. |
| 2 | Walk up to the closed panel and try a jump bypass. Wait for clearance and cross both ways. Stop under the panel, clear it and wait. Miss an opening and succeed on a later cycle. | Closed panel and lintel block the bypass. Movement freezes a passable opening. Obstruction preserves pose and direction without death or displacement, and the later crossing succeeds. Record the observed route and obstruction outcome. |
| 2 | Use R during a hold and after obstruction. Trigger an existing hazard death. Ride the platform without input and check the blade still detects contact. Replay The Awakening through completion and R. | Reloads restore initial state. Separate carry, hazards, completion and replay pass. Record actual results and restore any temporary test changes. |
| 2 | Recompile in Unity, inspect Console and run the full Edit Mode suite. Inspect the scene diff for unrelated changes. | No compile errors or unexpected diagnostics, suite passes and the scene diff is limited to the fixture. Provide evidence for independent review and owner Play Mode verification. |
