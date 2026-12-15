# Feature 23 — Final Ending implementation plan

- **Specification** — [FinalEnding](../Specs/FinalEnding.md)
- **Milestone** — Home Assignment 03 · Agentic Workflow · Lesson 10
- **Approval** — Approved on 2026-12-16

## Task 1 — Replace The Last Tick's temporary panel with the game ending

- **Outcome** — The production route remains playable from Main Menu through all four rooms. The final exit shows the victory overlay with return to Main Menu and local R replay.
- **Dependencies** — Feature 19 final doorway and completion panel, Feature 21 Main Menu, Feature 22 Pause Menu and shared room UI input, and the existing room load dispatcher.
- **Expected change scope** — This spec and plan, `Assets/Scenes/TheLastTick.unity`, a scene-local ending UI controller and its metadata under `Assets/Scripts/UI/`, and narrowly scoped integration with `PauseMenuController.cs` for modal input and focus restoration. Reuse the existing Canvas and RoomCompletion panel path. Add the pointer raycaster to the completion Canvas if needed and bind Main Menu to the existing room dispatcher through the ending controller. Keep the pause overlay above the ending and use the existing EventSystem. Author and wire scene changes through the Unity Editor or supported Unity CLI. Keep verification fixtures temporary.

### Acceptance criteria

1. **Victory and hold.** Meet spec criterion 1, **Victory and hold**, including one-shot completion and death priority.
2. **Return and replay.** Meet spec criterion 2, **Return and replay**, through existing scene-load and input paths.
3. **Pause and recovery.** Meet spec criterion 3, **Pause and recovery**, including modal input, retry and the production route.

### Verification checks

| Criterion | Setup and action | Expected result |
|---|---|---|
| 1 | Inspect The Last Tick's saved doorway and overlay wiring. Traverse the room using normal input, then hold movement and jump for one second after finishing. Check the overlay at 1920 × 1080 and 1024 × 768. | Original trigger footprint, hidden panel at spawn and one EventSystem. Capture the two readable layouts. Record one completion, stationary player and machinery, zero environmental multiplier and unchanged time scale. Normal passive carry and blade and door crossings still work before finishing. |
| 1 | In temporary Play Mode setups, overlap the doorway with an unrelated collider while the player is elsewhere, then test an eligible player overlap coincident with a lethal trigger. Restore fixtures after testing. | Foreign overlap leaves the room in play. Lethal overlap reloads the room once without presenting the ending. |
| 2 | Finish, click Main Menu, then select Start Game. Repeat using keyboard submit on the default focus and attempt repeated activation while loading. Finish again and hold R across the reload, then release and press it. | One Single load to MainMenu per accepted action. Start Game opens a fresh Awakening. R restores The Last Tick's spawn, controls and authored machinery, with the panel hidden. A held key causes one reload and a fresh press can reload again. |
| 3 | Finish, open pause with Escape and attempt to interact with the ending. Close with Resume, reopen, then close with Escape. Activate Main Menu by keyboard after resuming. In a temporary test, disable MainMenu in the effective build list, attempt the ending action and restore the list before retrying. | Only pause controls respond while paused. Closing restores the visible ending, Main Menu focus and the prior time scale. Failed load emits one descriptive warning per attempt and leaves replay and retry available. Retry loads MainMenu after restoration. |
| 3 | Start at MainMenu, choose Start Game and exercise each production exit in order. Smoke-test pause and local R or hazard recovery before the final exit. Reuse prior evidence for unchanged puzzle mechanics where applicable. | The three intermediate exits advance once each without a completion overlay. The Last Tick starts fresh and presents the ending at its final doorway. |
| 1–3 | Review the saved diff, compile in Unity after each implementation step, run the existing Edit Mode suite and check the Console. Record results and the Play Mode evidence for independent review and owner verification. | Compilation and existing tests pass. Console has zero unexpected errors or warnings. Deliberate warnings and any unverified checks are recorded separately. |
