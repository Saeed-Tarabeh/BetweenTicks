# Feature 05 — Environmental Time Controller

## Goal

Let the player control environmental motion through movement and stillness. Keep player movement, jumping, gravity, and solid collision response active in both environmental time states.

## Feature behavior

Place one `EnvironmentalTimeController` component on a dedicated root GameObject named `EnvironmentalTimeController` in `MechanicsTest`. Put the runtime script under `Assets/Scripts/Environment/`. Assign its private serialized `PlayerController` reference in the Unity Inspector. The controller belongs to the scene, and future environmental objects reference it explicitly.

Expose `IsRunning` as a public read-only bool with no public setter. After each ordered evaluation, it is true only when the assigned player is active, enabled, grounded, and has zero effective horizontal input. Use `PlayerController.IsGrounded` and `PlayerController.HasHorizontalInput` as the gameplay inputs. Blocked input still freezes time. Opposing inputs cancel, so a supported player holding both directions lets time run. Passive platform displacement has no effect on horizontal intent.

Use Unity's normal automatic 2D physics loop and the following `FixedUpdate` order. Verify that project-level Script Execution Order settings do not override these values.

| Order | Component | Work on each physics tick |
|---|---|---|
| −100 | `PlayerController` with `DefaultExecutionOrder(-100)` | Refresh ground support from the latest completed physics step, apply horizontal movement, then process any pending jump. Clear `IsGrounded` immediately on accepted takeoff. |
| 0 | `EnvironmentalTimeController` with `DefaultExecutionOrder(0)` | Evaluate environmental time from the resulting player state. |
| +100 | Reserved for future environmental motion components with `DefaultExecutionOrder(100)` | Read the assigned controller's `IsRunning` for this tick before advancing motion. |

An accepted jump freezes environmental motion on its takeoff tick. Landing allows motion on the first controller tick after physics reports qualifying support, provided effective horizontal input is zero. Loss of support at a ledge freezes motion from the first controller tick that sees the lost contact, even if horizontal input has been released.

Each future environmental motion component owns its phase and advances it using `Time.fixedDeltaTime` only on running ticks. While frozen, it preserves its phase, position, and rotation and keeps its collision active. On resumption, it continues from the saved phase. A consumer with an unavailable controller reference holds its motion. `IsRunning` is the sole consumer API.

Initialize `IsRunning` to false. It can become true only after a valid ordered physics evaluation. Disabling the environmental controller immediately makes it false. It stays false on re-enable until the next valid evaluation. A missing or destroyed player reference, disabled player component, or inactive player GameObject makes the public state false even between evaluations. When the environmental controller is enabled with a missing player reference, log one descriptive warning for that enable cycle. Intentional disablement is quiet, and evaluation produces no recurring warnings.

Follow the existing `PlayerControllerEditor` pattern for an Editor-only custom Inspector. Preserve the default Inspector and serialized player reference. In Play Mode, display the gameplay `IsRunning` value directly as one read-only checkbox.

## Acceptance criteria

Use `MechanicsTest` in Play Mode with the existing automatic physics loop and 0.02-second fixed timestep. For tick-level checks, use temporary instrumentation or a temporary consumer at order +100 to capture the completed evaluation in the same fixed tick. Use a debugger or tick-labelled samples to distinguish consecutive physics ticks. Remove temporary scripts and objects and restore temporary scene or Inspector changes after verification.

1. **Wiring and ordering.** Inspect the dedicated root object and its assigned player reference. Confirm the runtime location, declared orders, and absence of project-level overrides. Confirm the public property is read-only and a temporary +100 consumer sees the state published on the current physics tick.
2. **Grounded input.** Test idle, left-only, right-only, and opposing inputs on clear floor. Idle and opposing inputs run environmental time. Either single direction freezes it on the tick the player processes that input. Hold two keys for the same direction and confirm they still freeze time. Walk into the left wall and keep holding left. Time stays frozen while the floor supports the player and the wall blocks travel. Add right input, then release one side. Time runs while inputs cancel and freezes when a single direction is effective again.
3. **Takeoff and landing.** From grounded idle, jump vertically on clear floor. Confirm the +100 consumer sees false on the same tick as accepted takeoff and throughout ascent, apex, and descent. Confirm it sees true on the first tick that publishes qualifying landing support with zero effective input. Repeat with a direction held through landing. Time stays frozen until effective input returns to zero while grounded.
4. **Airborne input and ledge fall.** During airborne tests, use no horizontal input, left-only, right-only, and opposing inputs. Time stays frozen in each case while gravity and air control continue. Walk off the right ledge and release input after losing support. Confirm time remains frozen on and after the first evaluation without qualifying support.
5. **Startup and unavailable components.** Enter Play Mode from the normal spawn with no input. Confirm time starts frozen and first runs when the ordered evaluation reports qualifying floor support. Exercise a missing and a destroyed player reference, a disabled player component, an inactive player GameObject, and a disabled environmental controller. Confirm the public state is false in each case. Re-enable the components or restore the player reference and confirm time can run again on the next eligible ordered tick. Confirm one warning per enable with a missing reference, quiet intentional disablement, and no repeated warnings from fixed updates.
6. **Independent player physics.** With both components active, confirm horizontal control, takeoff, gravity, and collision response behave as specified while environmental time changes state. Disable the environmental controller and repeat movement and a jump. Time remains frozen and the active player retains its normal controls and physics.
7. **Permanent Platforms criterion 7.** Record the floor, left wall, and raised platform transforms and enabled non-trigger colliders. Start grounded and idle on the floor, walk into the left wall, hold input against it, then release. Observe running, frozen, and resumed in order. Confirm all three objects retain their positions, rotations, sizes, and enabled solid colliders throughout. Confirm the floor supports the player and the wall blocks travel during the freeze.
8. **Inspector.** In Play Mode, confirm the default Inspector and player reference remain visible and the single runtime checkbox reports `IsRunning` directly and is read-only. Confirm custom Inspector code is Editor-only and there is no Game view overlay or continuous Console logging.

## Edge cases

- The player may start slightly above the floor. Environmental time stays frozen until qualifying support is published.
- Wall-only contact, underside contact, and zero vertical speed at the jump apex do not establish support. At the floor–wall seam, a qualifying floor contact can still support the player.
- If a requested jump is rejected, environmental time follows the support and horizontal input published for that tick.
- A future platform can carry a supported player with zero effective input while environmental time runs. The decision uses player intent and support, independent of world-space velocity.

## Examples

| Situation | Environmental time |
|---|---|
| Standing on the floor with no keys held | Running |
| Holding left against the wall while supported by the floor | Frozen |
| Holding left and right while supported by the floor | Running |
| Jump accepted from grounded idle | Frozen on the takeoff tick |
| Falling beyond the right ledge with no input | Frozen |
| Qualifying landing support with zero effective input | Running on the first eligible tick |
| Riding a future moving platform with support and no effective input | Running |

## Out of scope

Moving platforms, passenger handling, rotating blades, moving doors, death, restart, room management, and player-facing time feedback. This feature uses explicit scene references and a single state property. Global singletons, automatic scene searches or recovery, service locators, `DontDestroyOnLoad`, time events, and additional time abstractions are outside its scope. Preserve the existing `Time.timeScale`, global physics simulation, and player Rigidbody2D configuration.
