# Feature 21 — Main Menu

## Goal

Give the HA03 Windows game a startup screen that starts The Awakening or exits the application. The Backlog lists Main menu as a Must.

## Feature behavior

The player build opens the standalone `MainMenu` scene. A centered column shows **BETWEEN TICKS**, **Start Game** and **Quit**, in that order. Reuse the completion overlay's compact, high-contrast uGUI layout with a larger title and standard button states.

| Field or object | Configuration |
|---|---|
| Canvas | Screen Space Overlay, Scale With Screen Size, 1280 × 720 reference resolution, width/height match 0.5, centered anchors |
| EventSystem | One InputSystemUIInputModule using the project's existing UI actions for pointer, click, navigation and submit. Select Start Game initially. Up and Down move between the two buttons. |
| Effective build scene list | MainMenu first, followed by The Awakening, The Crossing, The Trap and The Last Tick. SampleScene and MechanicsTest are excluded. |
| Start destination | `Assets/Scenes/TheAwakening.unity`, resolved by exact enabled scene path independently of build order |

One scene-local `MainMenuController` owns both button actions. Start Game loads The Awakening asynchronously in Single mode without an intentional delay. The room initializes at its authored spawn through its existing scene lifecycle. While the load is in flight, both buttons ignore further activation. The menu has no persistent objects or gameplay components.

Quit exits the Windows player through `Application.Quit()`. In Unity Editor, Quit stops Play Mode so the button can be checked during HA03.

The menu leaves the room-owned environmental time and fixed-step order in place. Once gameplay begins, the room's shared machinery multiplier, grounded idle and passive carry behavior, independent player physics and frozen-hazard collision follow the existing rules. Death and R still reload the active room, and progression uses the existing exits.

## Acceptance criteria

1. **Startup and controls.** Inspect the effective build list and open MainMenu in Editor Play Mode. At 16:9 and 4:3, all three labels are visible and unclipped. Start Game is selected initially. Mouse clicks and keyboard navigation and submit activate the intended buttons.
2. **Start and local gameplay.** Start from MainMenu. One Single load opens The Awakening at its authored spawn, including when Start is activated repeatedly during departure. Move and jump, press R to see a fresh local reload, then traverse the existing four-room route to the current ending panel and confirm R replays The Last Tick.
3. **Quit.** Activate Quit from a fresh menu. Editor Play Mode stops. In the Windows player the application exits.

## Edge cases

- If the Start destination is invalid or Unity cannot begin loading it, keep the menu usable and log one clear diagnostic per failed attempt.

## Examples

| Situation | Expected result |
|---|---|
| The player submits the initially selected button | The Awakening opens at its authored spawn. |
| The player selects Quit and submits | The application exits, or Play Mode stops in the Editor. |

## Out of scope

Pause and return-to-menu flow, final ending changes, settings, level selection, saves, animations, fades, audio and final UI art.
