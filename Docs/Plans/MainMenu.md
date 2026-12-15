# Feature 21 — Main Menu implementation plan

- **Specification** — [MainMenu](../Specs/MainMenu.md)
- **Milestone** — Home Assignment 03 · Agentic Workflow · Lesson 10
- **Approval** — Approved on 2026-12-15

## Task 1 — Add the startup menu and connect Start Game and Quit

- **Outcome** — The game opens to the Main Menu, starts the existing four-room route and exits on request. The production route remains playable through the current ending and replay.
- **Dependencies** — Existing four-room route, uGUI and the project's UI input actions.
- **Expected change scope** — This specification and plan, `Assets/Scenes/MainMenu.unity` and metadata, `Assets/Scripts/UI/MainMenuController.cs` and metadata, and the effective build scene list in `ProjectSettings/EditorBuildSettings.asset`. Author the scene, wire buttons and update the scene list through Unity. Reuse the existing Input Actions asset.

### Acceptance criteria

1. **Menu wiring.** Match spec criterion 1, **Startup and controls**.
2. **Start and smoke check.** Match spec criterion 2, **Start and local gameplay**, and the invalid-destination edge case.
3. **Exit action.** Match spec criterion 3, **Quit**. Verify the Windows process exit during final game verification.

### Verification checks

| Criterion | Setup and action | Expected result |
|---|---|---|
| 1 | Inspect the saved scene, action references and effective scene list. Open MainMenu in Play Mode at 16:9 and 4:3. Navigate down and up with the arrow keys. | Record the five enabled scene paths in order, readable labels, default Start Game selection and focus movement. |
| 2 | Click Start Game. In a fresh run, submit Start Game by keyboard and repeat activation during departure. Observe scene loads. In The Awakening, move and jump, press R and follow the four-room route. Reach the final panel and press R. | Record one Single load per menu departure, authored Awakening spawn, working controls and local reload, the three existing handoffs, and final-room replay. |
| 2 | In Play Mode temporarily set the Start destination to a missing path and activate Start once. Stop Play Mode and confirm the saved reference. | One diagnostic for the attempt. Menu remains usable and the authored path is intact. |
| 3 | From fresh menu runs, click Quit and use Down and keyboard submit to activate it. During final Windows verification, launch the game and click Quit. | Editor Play Mode stops in each run. The Windows player opens on the menu and its process exits on Quit. |
| 1–3 | Inspect the saved diff, run Unity compilation and the existing Edit Mode suite, and check the Console after Play Mode verification. | Record compile status, test totals and Console results with zero unexpected diagnostics. Record the deliberate invalid-path diagnostic separately. Provide scene-list and Play Mode evidence for independent review and owner verification. |
