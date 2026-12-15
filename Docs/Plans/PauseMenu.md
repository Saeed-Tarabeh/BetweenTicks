# Feature 22 — Pause Menu implementation plan

- **Specification** — [PauseMenu](../Specs/PauseMenu.md)
- **Milestone** — Home Assignment 03 · Agentic Workflow · Lesson 10
- **Approval** — Approved on 2026-12-15

## Task 1 — Add the pause overlay and wire the three actions

- **Outcome** — All four rooms support pausing, resuming, restarting and returning to the startup menu. The production route remains playable through completion and replay.
- **Dependencies** — Feature 21 startup scene, existing room load dispatcher and progression, project Input Actions asset and uGUI.
- **Expected change scope** — This spec and plan, a shared pause overlay prefab and scene-local controller under `Assets/Scripts/UI/`, their metadata, four production room scenes, and `Assets/Settings/InputSystem_Actions.inputactions`. Extend `RoomRestart.cs` for guarded return to the exact startup path, transition status and load failure handling. Integrate pause input gating in `ManualRoomRestartInput.cs` and `PlayerController.cs` while keeping player and environmental component lifecycles intact. Author and wire Unity assets through the Editor or supported Unity CLI. Keep verification instrumentation temporary.

### Acceptance criteria

1. **UI and input.** Meet spec criterion 1, **Overlay and controls**, including input isolation.
2. **Simulation continuity.** Meet spec criterion 2, **Freeze and resume**, with the existing shared multiplier and fixed-step order.
3. **Scene actions and recovery.** Meet spec criterion 3, **Scene actions and existing flow**, and the transition, load failure, completion and teardown edge cases.

### Verification checks

| Criterion | Setup and action | Expected result |
|---|---|---|
| 1 | Inspect saved room wiring and input references. In each room, open with Escape, hold it, release and press again. Check 16:9 and 4:3. Use the pointer and keyboard navigation and submit. Press jump and R while paused, including Space if it submits Resume, and hold keys across close. | One overlay and EventSystem per room. One toggle per Escape press, readable buttons and default Resume focus. No jump or reload caused by menu input. Fresh gameplay presses work after closing. |
| 2 | In The Awakening or The Crossing, use a debugger or temporary tick probe. Capture state before and after a one-second real-time pause midair, during grace and during a ramp while riding. Resume with idle input and repeat with a direction held. Test normal collision with a frozen blade in The Trap. | No fixed steps during pause. Poses, velocities, environmental multiplier and terminal flags hold. Record the next eligible ramp sample, carry and airborne trajectory. A held direction still freezes machinery on the next tick and frozen blade contact outside pause triggers death. |
| 3 | Restart from The Trap's overlay, then return to MainMenu and start again. Repeat activations during a load. In a temporary Play Mode setup, force a load-start failure and retry after correction. Stop Play Mode while paused and enter again. | One Single load per accepted action. Correct authored spawn and fresh machinery on restart. Start Game opens The Awakening. One diagnostic per failed attempt and usable pause controls afterward. Authored settings and the original time scale are restored. |
| 3 | Follow the normal room exits and use R and a hazard death outside pause. Open and close pause on the final completion panel and press R. Check a queued room transition with Escape and verify Escape behavior on the startup scene. | Existing handoffs, local reload and replay still work. Completion remains visible after closing pause. Pending transitions take precedence and MainMenu stays usable. |
| 1–3 | Review the saved diff, compile in Unity, run the existing Edit Mode suite and check the Console after Play Mode. | Record compile status, test totals, scene wiring and Play Mode evidence for independent review and owner verification. Record deliberate diagnostics separately and resolve unexpected ones. |
