# Feature 05 — Environmental Time Controller

## Goal

Let the player control environmental motion through movement and stillness. Keep player movement, jumping, gravity, and solid collision response active throughout environmental holds and resumption.

## Feature behavior

Place one `EnvironmentalTimeController` component on a dedicated root GameObject named `EnvironmentalTimeController` in `MechanicsTest`. Put the runtime script under `Assets/Scripts/Environment/`. Assign its private serialized `PlayerController` reference in the Unity Inspector. The controller belongs to the scene, and future environmental objects reference it explicitly.

Expose one public read-only `SpeedMultiplier` in [0, 1]. Use `PlayerController.IsGrounded` and `PlayerController.HasHorizontalInput` to determine eligibility. Blocked input freezes time, opposing inputs cancel, and passive carry adds no horizontal intent. Apply the whole-step grace period and smoothstep ramp defined in [Feature 08.5](EnvironmentalTimeSmoothing.md).

Use Unity's normal automatic 2D physics loop and the following `FixedUpdate` order. Verify that project-level Script Execution Order settings do not override these values.

| Order | Component | Work on each physics tick |
|---|---|---|
| −100 | `PlayerController` with `DefaultExecutionOrder(-100)` | Refresh ground support from the latest completed physics step, apply horizontal movement, then process any pending jump. Clear `IsGrounded` immediately on accepted takeoff. |
| 0 | `EnvironmentalTimeController` with `DefaultExecutionOrder(0)` | Evaluate environmental time from the resulting player state. |
| +100 | `MovingPlatform` and `RotatingBlade` | Read the assigned controller’s current-tick `SpeedMultiplier` and set motion velocities. |
| +200 | `PlatformPassengerTransportation` | Apply eligible carry using the platform’s current-tick velocity. Unity then simulates physics. |

An accepted jump freezes environmental motion on its takeoff tick. The first controller tick reporting qualifying landing support with zero effective input starts the eligible sequence. A ledge fall freezes motion from the first controller tick that observes loss of support, including when horizontal input has been released.

Environmental motion components own their motion phase and use the current-tick `SpeedMultiplier` as their sole time input. A zero multiplier or unavailable controller holds motion with collision active. Positive values scale motion from the retained pose and phase.

Initialize the multiplier to zero. Startup, controller re-enablement, and restoration or replacement of the player dependency start a fresh eligible sequence. Expose zero immediately while the controller or player is unavailable or disabled. Detect player disable/re-enable and reference removal/restoration between fixed ticks as specified in Feature 08.5. Warn once per enable with a missing player reference. Intentional disablement is quiet.

Keep the serialized player reference and timing fields visible. In Play Mode, display the controller’s actual read-only `SpeedMultiplier` and its status of Frozen, Grace Period, Accelerating, or Full Speed. Keep the custom Inspector Editor-only.

## Acceptance criteria

Use `MechanicsTest` in Play Mode with the existing automatic physics loop and 0.02-second fixed timestep. For tick-level checks, use temporary instrumentation or a temporary consumer at order +100 to capture the completed evaluation in the same fixed tick. Use a debugger or tick-labelled samples to distinguish consecutive physics ticks. Remove temporary scripts and objects and restore temporary scene or Inspector changes after verification.

1. **Wiring and ordering.** Inspect the dedicated root object and its assigned player reference. Confirm the runtime location, declared orders, and absence of project-level overrides. Confirm `SpeedMultiplier` is public and read-only and a +100 consumer sees the value published for the current physics tick.
2. **Grounded input.** Test idle, left-only, right-only, and opposing inputs on clear floor. Grounded idle and sustained opposing inputs follow the Feature 08.5 grace period and ramp. Either single direction freezes it on the tick the player processes that input. Hold two keys for the same direction and confirm they still freeze time. Walk into the left wall and keep holding left. Time stays frozen while the floor supports the player and the wall blocks travel. At the wall, add right input while holding left. Verify cancellation begins the eligible sequence and releasing either side resets it on the tick a single direction becomes effective. Include a brief overlap that ends during grace and holds motion throughout.
3. **Takeoff and landing.** From grounded idle, jump vertically on clear floor. Confirm the +100 consumer sees zero on accepted takeoff and throughout ascent, apex, and descent. Confirm the first qualifying landing evaluation with zero effective input is eligible tick 1. Verify the default sequence of three held ticks, 0.004672 on tick 4, and 1 on tick 28. Repeat with a direction held through landing and verify the sequence starts only after effective input returns to zero.
4. **Airborne input and ledge fall.** During airborne tests, use no horizontal input, left-only, right-only, and opposing inputs. Time stays frozen in each case while gravity and air control continue. Walk off the right ledge and release input after losing support. Confirm time remains frozen on and after the first evaluation without qualifying support.
5. **Startup and unavailable components.** Enter Play Mode from the normal spawn without input. Confirm zero at startup and count the first evaluation with qualifying support as eligible tick 1. Exercise missing and destroyed player references, a disabled player component, an inactive player GameObject, and environmental controller disablement. Verify immediate zero while unavailable and a fresh eligible sequence after restoration, including the between-tick cases in Feature 08.5. Confirm one warning per enable with a missing player reference, quiet intentional disablement, and no recurring warnings from fixed updates.
6. **Independent player physics.** With both components active, confirm horizontal control, takeoff, gravity, and collision response behave as specified while environmental time changes state. Disable the environmental controller and repeat movement and a jump. Time remains frozen and the active player retains its normal controls and physics.
7. **Permanent Platforms criterion 7.** Record the floor, left wall, and raised platform transforms and enabled non-trigger colliders. Start grounded and idle on the floor, walk into the left wall, hold input against it, then release. Observe running, frozen, and resumed in order. Confirm all three objects retain their positions, rotations, sizes, and enabled solid colliders throughout. Confirm the floor supports the player and the wall blocks travel during the freeze.
8. **Inspector.** In Play Mode, verify the default Inspector shows the player reference and timing settings. Verify the read-only multiplier and four statuses directly reflect the runtime controller state. Confirm Editor-only Inspector code, no Game view overlay, and no continuous Console logging.

## Edge cases

- The player may start slightly above the floor. Environmental time stays frozen until qualifying support is published.
- Wall-only contact, underside contact, and zero vertical speed at the jump apex do not establish support. At the floor–wall seam, a qualifying floor contact can still support the player.
- If a requested jump is rejected, environmental time follows the support and horizontal input published for that tick.
- A supported player with zero effective input remains eligible throughout passive platform carry. Eligibility uses intent and support independently of world-space velocity.

## Examples

| Situation | Environmental time |
|---|---|
| Standing on the floor with no keys held | Grace, then acceleration to full speed. |
| Holding left against the wall while supported by the floor | Frozen |
| Holding left and right while supported by the floor | Zero effective input starts the same sequence while grounded. |
| Jump accepted from grounded idle | Frozen on the takeoff tick |
| Falling beyond the right ledge with no input | Frozen |
| Qualifying landing support with zero effective input | Eligible tick 1. |
| Riding a moving platform with support and no effective input | Eligibility continues while support qualifies and effective input stays zero. |

## Out of scope

Moving platforms, passenger handling, rotating blades, moving doors, death, restart, room management, and player-facing time feedback. Use explicit scene references and a single normalized motion multiplier. Global singletons, automatic scene searches or recovery, service locators, `DontDestroyOnLoad`, environmental time broadcasts and additional time abstractions are out of scope. Preserve the existing `Time.timeScale`, global physics simulation, and player Rigidbody2D configuration.
