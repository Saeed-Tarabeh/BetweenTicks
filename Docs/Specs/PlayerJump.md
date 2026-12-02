# Feature 04 — Player Jumping

## Goal

Give the player a repeatable jump for traversing permanent platforms while preserving existing horizontal control and exposing reliable airborne state for future environmental time logic.

## Feature behavior

Add W and Up Arrow to the existing `Player/Jump` Button action in `Assets/Settings/InputSystem_Actions.inputactions` and preserve all existing bindings. Assign the action to `PlayerController`. Clone and filter it at runtime using the existing movement approach so gameplay jump input comes from Space, W, and Up Arrow. A fresh press requests one fixed-height jump. Releasing the key leaves the arc unchanged, holding through landing never repeats the jump, and simultaneous approved presses produce at most one takeoff.

Capture press events through the input action callback. Latch a single pending request only if the published `IsGrounded` is true at capture. Keep the request until the next `FixedUpdate` even if the key has already been released. Refresh support from the latest completed physics step before evaluating the request. Consume it once whether or not support still qualifies. Discard airborne presses and clear the pending request when the controller is disabled.

On accepted takeoff, set the vertical `Rigidbody2D` velocity to the configured **Jump Speed**, default **6.5 Unity units/s**, and immediately set `IsGrounded` to false. Expose Jump Speed as a private serialized field. Keep Gravity Scale editable on the `Rigidbody2D` with a default of **1** and use normal 2D gravity and solid collision response. Keep horizontal speed at **5 units/s** with the same immediate stop, reversal, and opposing-input cancellation on the ground and in the air.

Ground support still requires a solid contact with a normal pointing toward the player and a Y component of at least `0.7`. Reject a qualifying contact when relative velocity at the contact point shows the player separating from the surface along that normal beyond a small solver tolerance. Treat negligible separation as zero to avoid flicker. Use the surface's velocity at the contact point, with zero for static geometry. Grounding depends on current support and relative motion, without an elapsed-time lockout or a world-space vertical-velocity gate. Keep `IsGrounded` false through ascent, apex, and descent until support qualifies. Keep the existing read-only Inspector values and preserve `HasHorizontalInput` semantics.

The player controller owns takeoff and continues using normal player physics independently of future environmental freeze. Future environmental time logic can read the resulting state after player movement and jump processing. The support rule accommodates a future moving platform that carries the player with negligible relative separation at the contact.

## Acceptance criteria

The Play Mode checks below are pending implementation. Use `MechanicsTest` and restore or discard temporary test changes afterward.

1. **Bindings and fixed-height behavior.** On clear floor, jump from rest with Space, W, and Up Arrow individually. Compare a short tap with a held press on each key under the same conditions. Both reach the same height and follow the same arc. Hold each key through landing and confirm the player stays grounded until a fresh press. Press multiple approved keys together and confirm one takeoff. Inspect the asset and runtime action to confirm the existing bindings are preserved in the asset and only the three approved keys are enabled for gameplay jumping.
2. **Short presses and single consumption.** Use controlled input timing to press and release an approved key between consecutive physics ticks while grounded. Confirm one takeoff on the next tick. Inspect or trace the request to confirm it is consumed once and that disabling and re-enabling the controller before consumption clears it.
3. **Grounded-only authorization.** Press jump during ascent, descent, and a ledge fall. Confirm there is no extra takeoff, including after landing while the key remains held. With controlled tick timing, capture a press while the published state is grounded but the newest physics contacts no longer provide support. Confirm the next tick consumes the request without takeoff. Repeat with a press just before grounding is published and confirm a fresh press after publication is required.
4. **Takeoff, stale contacts, and normal landing.** Jump vertically on clear floor and inspect successive physics ticks. Confirm `IsGrounded` clears on the takeoff tick and any residual separating floor contact cannot restore it. Confirm it stays false through ascent, apex, and descent and becomes true on the first controller tick after physics reports qualifying floor support. Stand idle on the floor and confirm grounding stays stable. Review the support check for the existing normal threshold and tolerance for negligible relative separation.
5. **Raised platform (Permanent Platforms criterion 6).** Start on the floor to the left of the existing raised platform, with the player's center near X = 0.25. Press jump with right input and steer as needed. Confirm the player clears the solid left side, descends onto the top at Y = 1.5, and stands there with `IsGrounded` true after releasing horizontal input. Verify this with the existing platform position and dimensions.
6. **Ceiling collision and quick recovery.** Jump vertically from directly beneath the existing raised platform. Confirm its underside blocks upward travel and does not supply ground support. Confirm the player falls and regains grounding on floor support. Repeat with a temporary solid ceiling that leaves only a small gap above the standing player. Confirm the player returns to grounded as soon as qualifying support is reported, even when the return follows immediately after the ceiling hit. Confirm a fresh grounded press can jump again.
7. **Air control and tuning.** On a clear jump, hold one direction, release it, reverse direction, and then hold opposing directions. Confirm the same next-tick horizontal response as on the floor and that each input leaves vertical motion to takeoff, gravity, and collisions. Temporarily reduce Jump Speed in the Inspector and confirm the jump is lower, then restore 6.5. Confirm Gravity Scale remains editable and set to 1 for the default checks.

## Edge cases

- A press just before touchdown can be discarded until the controller publishes grounding. A captured grounded press also expires if support is lost before processing.
- Wall and underside contacts cannot ground the player. Simultaneous floor and wall contacts can ground the player through the qualifying floor contact.
- Zero vertical speed at the apex provides no support. A fast return to the floor after a ceiling hit can restore grounding on the first eligible tick.
- Several approved presses captured before one physics tick share a single pending request.

## Examples

| Situation | Expected result |
|---|---|
| Tap Space while standing on clear floor | One vertical jump at the configured takeoff speed. |
| Hold W through landing | One jump, then the player stays grounded until a fresh press. |
| Walk off the right ledge and press Up Arrow | The player continues falling under gravity with normal air control. |
| Jump from the left toward the raised platform | The player can clear the side, land on top, and stand there. |

At Gravity Scale 1 with project gravity of 9.81 units/s² downward, the default arc is estimated to rise **2.1 units**, reach its apex in **0.66 seconds**, and return to takeoff height in **1.3 seconds**. At a constant horizontal speed of 5 units/s, estimated travel is **6.6 units** back to takeoff height or **5.1 units** by the time the player descends to the platform's top height. These estimates use continuous motion. Verify the actual trajectory and landing in Unity Play Mode with the project's physics timestep and colliders.

## Out of scope

Double jumping, variable jump height, automatic jumping, coyote time, gameplay jump buffering, environmental time and consumer sequencing, moving platforms and passenger handling, and unrelated gameplay systems.
