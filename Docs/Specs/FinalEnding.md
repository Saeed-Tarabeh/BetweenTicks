# Feature 23 — Final Ending

## Goal

Complete the HA03 menu-to-ending loop. Reaching the exit of The Last Tick alive confirms that the player escaped the city and lets them return to the Main Menu. The Backlog lists Game ending as a Must.

## Feature behavior

| Field or object | Configuration |
|---|---|
| Exit Marker in The Last Tick | Existing green doorway and scene-local RoomCompletion, with its assigned player and existing 1.6 × 2.2 world-unit trigger centered at (34, 1.1). |
| Completion Canvas and panel | Reuse the initially hidden panel, centered anchors, high-contrast uGUI styling and Screen Space Overlay Canvas Scaler at 1280 × 720 with a 0.5 width/height match. Show **Game Complete**, **You escaped the city.**, **Main Menu** (button) and **Press R to replay**. |
| Input | Reuse the room's single EventSystem and existing project UI actions for pointer, click, navigation and submit. Select Main Menu when completion commits. |
| Main Menu destination | `Assets/Scenes/MainMenu.unity`, via the room's existing `RoomRestart.RequestMainMenu()` and guarded asynchronous Single load. |

Use the existing RoomCompletion panel path and one-shot Completed event. A scene-local ending UI controller handles focus and forwards the button to the room's dispatcher after completion. This keeps win detection and the player and machinery hold in the existing gameplay components. The live player remains visible at the exit, with movement disabled and body simulation suspended. The shared environmental multiplier publishes zero and the shuttle, blade and door hold their current poses. Completion leaves the camera and global time scale as authored during play.

Preserve death → completion → player control and grounding → environmental time → machinery → passenger transportation. Before completion, effective horizontal input and airborne motion hold the machinery, grounded idle and passive carry use the existing grace and ramp, carriage uses actual current-tick platform velocity, and player physics and hazard collision remain active during environmental freeze.

A fresh R press replays The Last Tick through the existing restart path. The new room instance starts at its authored spawn with fresh puzzle state and the panel hidden. The Main Menu button returns to the existing startup scene. Start Game there begins a fresh run in The Awakening. Escape opens the existing pause overlay above the ending. While paused, only pause controls are interactive. Resume or Escape restores the ending and its Main Menu focus, with the completed pose still held.

## Acceptance criteria

1. **Victory and hold.** Reach The Last Tick's exit alive. The panel appears once, the title, message, button and replay hint are readable at 1920 × 1080 and 1024 × 768, and the player and all three machines hold. Verify the existing living-player trigger filter and death priority.
2. **Return and replay.** From the ending, activate Main Menu by mouse and by keyboard submit in separate runs. Each accepted action loads MainMenu once, and Start Game loads a fresh Awakening. Fresh R on the ending loads The Last Tick once and resets it. Held R requires release before another replay.
3. **Pause and recovery.** Open pause from the ending, verify underlying controls are blocked, then close it with Resume or Escape and verify restored ending focus and replay. A failed Main Menu load leaves the ending visible and usable for retry or R. Confirm the three intermediate exits still advance through the production route.

## Edge cases

- When death and exit overlap are detected together, the existing death evaluation wins and the room reloads.
- A queued or active load blocks further ending-button requests. Preserve the dispatcher's existing restart precedence before a load starts and its single-load guard after it starts.
- A Main Menu load that fails to start uses the existing dispatcher warning and releases the guard. The completion latch and panel remain active.
- The existing panel validation still runs before gameplay is stopped.

## Examples

| Situation | Expected result |
|---|---|
| The player clears the door and reaches the final doorway | Game Complete appears with Main Menu selected. |
| The player presses R from Game Complete | The Last Tick reloads at its authored spawn with the panel hidden. |
| The player submits Main Menu and chooses Start Game | A fresh run begins in The Awakening. |

## Out of scope

Cinematics, animations, audio, additional visual polish, new scenes, persistent completion, changes to room geometry or gameplay tuning, and Windows runtime verification until final game verification.
