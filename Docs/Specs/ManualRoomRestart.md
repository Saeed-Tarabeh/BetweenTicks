# Feature 11 — Manual Room Restart

## Goal

Let the player restart the current room with **R**, as specified in the HLD, and return to the authored starting state even when normal player controls are unavailable.

## Feature behavior

Add a `Restart` Button action to the existing `Player` action map in `Assets/Settings/InputSystem_Actions.inputactions`. Give it one binding, `<Keyboard>/r`, in the Keyboard & Mouse binding group. Use press-only behavior and keep initial state checking off. Preserve all existing actions, bindings, and player movement and jump references.

Place one `ManualRoomRestartInput` component on the existing `RoomRestart` root in `MechanicsTest`. Use a private serialized `InputActionReference` for `Player/Restart` and resolve the co-located `RoomRestart`. The component owns a runtime clone of only the restart action. Subscribe to `performed` before enabling the clone. Unsubscribe and disable it when the component is disabled, then dispose of it when the component is destroyed. The room root stays available when Feature 09 disables `PlayerController`.

Each fresh press calls `RoomRestart.RequestRestart()` once. A release or continuing hold makes no request. The Button action's disabled initial state check allows the new room instance to ignore a key already held when it enables. A key held through scene replacement or component re-enablement must be released and pressed again. Use the same behavior when the room first opens with R already held. A short press that starts and ends before the next fixed tick still counts.

Manual input works when grounded, moving, airborne, passively carried, or dead, provided the room restart component is available. Manual and automatic requests share Feature 10's queue and in-flight guard. Overlapping requests produce one load and are discarded after that load. The existing async reload restores the authored player spawn, controls and physics, clears previous death and passenger state, restores platform position and direction and blade orientation, and starts a fresh environmental time grace period and ramp.

A missing or invalid action reference or a missing co-located `RoomRestart` produces a descriptive warning once per enable and leaves manual input inactive. Correct the setup and re-enable the input component to recover. Disabling manual input or the restart target is quiet. Presses made while either is unavailable are discarded. If a request was already accepted when manual input is disabled, `RoomRestart` still owns that request and follows Feature 10's lifecycle.

## Acceptance criteria

1. **Action and wiring.** Confirm one `ManualRoomRestartInput` on the existing restart root, its assigned `Player/Restart` reference, and the single press-only R binding with initial state checking off. Compare the input asset and scene references with the previous setup. The existing movement and jump actions and bindings are preserved.
2. **One press, one load.** From a safe spawn, tap R once, including a tap completed between fixed ticks. Confirm one request and one load. Hold R throughout another reload and for at least one second afterward. Confirm no additional load during the hold or on release. Press R again and confirm one new load. Repeat with R held on entering Play Mode and across input-component re-enablement.
3. **Supported player states.** Press R while grounded and idle, moving, airborne above the fall line, and passively carried. For a dead-player case, temporarily disconnect the restart component's automatic death reference, then confirm R can reload the stopped player with `PlayerController` disabled.
4. **Shared request guard.** Arrange a death and R press before dispatch in the same frame. Press again during a load in a controlled test. Confirm one load and no carried-over request. Repeat a hazard death and a ledge fall without R to confirm automatic restart still works.
5. **Restored room state.** Restart after the moving platform has reversed and the blade has rotated. Sample the replacement room before its first physics step and verify the authored player pose and alive state, cleared motion and passenger state, initial platform direction and position, and initial blade pose. Confirm zero initial multiplier and the existing idle sequence at eligible ticks 1–3, 4, and 28.
6. **Availability and recovery.** Exercise a missing action reference, a missing restart target, and intentional disablement of each component. Verify bounded diagnostics for missing or invalid setup, no requests from disabled input, and successful restart on a new press after correction. Repeat reloads and check that each fresh component owns one action subscription.
7. **Editor and Windows.** In Editor Play Mode, verify manual restart with `MechanicsTest` excluded from the normal build scene list. In a temporary Windows player using a test-only scene list, run the executable and verify a fresh R press, a hold across reload, release, and a second fresh press. Remove the test build and fixtures and restore the build configuration.
8. **Features 01–10 regressions.** Verify solid geometry, movement and opposing inputs, jumps, grounding and gravity, immediate environmental freeze and smooth resumption, platform carry, blade motion, one-shot death, and automatic restart. Confirm no unexpected Console errors or warnings and remove temporary instrumentation.

## Edge cases

- A continuous R hold spanning any reload requires a release and fresh press, including when death initiated the reload.
- R can restore a stopped player after an automatic restart is unavailable or fails, once the room can be loaded.
- A press accepted just before disabling the input component remains under the restart component's ownership.

## Examples

| Situation | Expected result |
|---|---|
| Press R during a jump | Reload once and return to the authored spawn. |
| Hold R through a reload | The new room stays loaded until R is released and pressed again. |
| R and hazard death request restart together | The shared queue produces one reload. |
| Press R while the player controller is disabled after death | The room-owned input can still request a reload. |

## Out of scope

Restart UI and menus, configurable keybindings, controller bindings, animations and transitions, alternate scene-loading or reset logic, and unrelated gameplay systems.
