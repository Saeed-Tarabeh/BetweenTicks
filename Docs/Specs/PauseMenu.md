# Feature 22 — Pause Menu

## Goal

Let players pause any of the four HA03 rooms, resume play, retry the current room or return to the startup menu. The HLD assigns Escape to pause, and the Backlog lists the Pause menu as a Must.

## Feature behavior

Each production room starts unpaused. Press Escape once to open the overlay and again to close it. **Resume** closes the overlay with the same effect as Escape. **Restart Room** reloads the room from its authored spawn and resets its machinery. **Main Menu** returns to `Assets/Scenes/MainMenu.unity`. Start Game there begins a fresh run in The Awakening.

| Field or object | Configuration |
|---|---|
| Room UI | One shared scene-local uGUI overlay prefab, hidden initially, with a centered **Paused** title and the three buttons in the order above. Reuse the Main Menu's high-contrast styling and Screen Space Overlay canvas scaling at 1280 × 720 with a 0.5 width/height match. Draw above the existing completion panel. |
| Input | Add an Escape-only Button action to the project's Input Actions asset. Keep menu input responsive during pause through the Input System's dynamic updates. Use one EventSystem per room and reuse the existing UI pointer, click, navigation and submit actions. Select Resume on every open and clear selection on close. |
| Pause ownership | A scene-local pause controller captures the incoming time scale, sets `Time.timeScale` to zero while it owns a pause, and restores the captured value on Resume, Escape close or teardown. |

Suspending fixed ticks holds player and machinery poses and velocities, physics contacts, passenger state, and environmental grace or ramp progress. The pause leaves gameplay components enabled. The first resumed fixed tick uses the existing death, completion, player control and grounding, environmental time, machinery and passenger order. The environmental controller evaluates current input and support, continues its retained sequence if eligible and freezes immediately on movement or takeoff under the existing rules. Outside pause, frozen hazards can still kill and player physics remain independent of the environmental multiplier.

Consume jump and R presses during pause, including menu submit keys shared with gameplay. Discard any queued jump on opening the overlay. After closing, a held direction applies on the next fixed tick and jump and R require fresh presses if held through the menu. Escape toggles once per press.

## Acceptance criteria

1. **Overlay and controls.** In each production room, Escape opens and closes the overlay once per press, with Resume selected on open. At 16:9 and 4:3 the buttons are readable. Mouse and keyboard activate the intended buttons. Menu input produces no queued jump or R reload, including when a shared submit key closes the overlay.
2. **Freeze and resume.** Pause midair, during idle grace and during a ramp while passively riding. Across a real-time wait, the fixed tick count, body poses and velocities, death and completion state, and environmental multiplier hold. On resume, gravity and carry continue and the next eligible environmental tick advances the retained sequence. Releasing or holding movement while paused is reflected by the next tick under the normal rules. Outside pause, verify a frozen hazard remains lethal.
3. **Scene actions and existing flow.** Restart from the overlay in a later room and observe one fresh local load. Return to Main Menu from a room and start The Awakening again. Both destinations run at the restored scale. Verify normal R, automatic death restart, room progression and the final panel's R replay.

## Edge cases

- A queued or active scene transition takes precedence over opening pause. While a pause-menu load is outstanding, ignore additional activations and keep simulation frozen until room teardown. Route both actions through the existing scene-local `RoomRestart` dispatcher and its single-load guard. Restart uses the existing reload path. Main Menu resolves the exact enabled path and loads asynchronously in Single mode.
- If a pause-menu load cannot start, report one descriptive diagnostic per attempt, release the load guard and keep the pause overlay usable.
- Escape works from The Last Tick's completion panel. Closing pause reveals the completed state, with R replay available again. Escape has no pause action in MainMenu.
- Disabling the pause controller, unloading its room or stopping Play Mode releases the time scale it owns.

## Examples

| Situation | Expected result |
|---|---|
| Pause during a jump and select Resume | The airborne player continues from the held pose and velocity. |
| Select Restart Room in The Trap | The Trap reloads at its authored spawn with fresh machinery state. |

## Out of scope

Settings, confirmation prompts, transitions, audio, final UI art and final ending changes.
