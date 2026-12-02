# Feature 03 — Movement State Detection

## Goal

Expose reliable ground support and horizontal movement intent for future jumping and environmental time features. Verify both states in `MechanicsTest` while preserving Feature 02 movement and physics behavior.

## Feature behavior

`PlayerController` exposes two publicly readable properties with no public setters.

- `IsGrounded` is true when at least one current solid physics contact supports the player. False means airborne.
- `HasHorizontalInput` is true when the existing `EffectiveHorizontalInput` is nonzero. Left-only and right-only input each count, including when a wall blocks travel. No direction or opposing directions produce zero effective input. Actual velocity and passive displacement have no effect on this property.

Initialize `IsGrounded` to false. At the beginning of each `FixedUpdate`, refresh it from the player collider’s contacts from the most recently completed physics step. A supporting contact must be solid, with its normal oriented toward the player and a Y component of at least `0.7`. Express `0.7` as a named constant. Exclude triggers and use the existing collision layers and matrix. One qualifying contact is sufficient, even when other contacts are present. A future moving platform can supply support under the same rule, regardless of the player’s world-space velocity.

Landing and loss of support become visible on the first controller tick after physics reports the contact change. When jumping is added, the controller must use the refreshed support state to evaluate takeoff, clear `IsGrounded` immediately on an accepted jump, and prevent stale supporting contacts from restoring it. Future environmental time consumers must read the resulting player state after movement and jump processing through explicit sequencing. Jump handling and consumer sequencing belong to those later features.

Show `IsGrounded` and `HasHorizontalInput` as read-only runtime values in the `PlayerController` Inspector during Play Mode. Display the gameplay properties directly using a minimal Inspector solution. Any custom Inspector code belongs in the Editor only.

## Acceptance criteria

1. **Spawn and landing.** Enter Play Mode at the normal `MechanicsTest` spawn with no keys held. `IsGrounded` starts false and becomes true on the first controller tick after physics reports floor support. `HasHorizontalInput` stays false. Repeat from above the raised platform and observe the same transition when landing on its top.
2. **Walking and stopping.** On clear floor, walk in either direction, reverse, and release the keys. `IsGrounded` stays true. `HasHorizontalInput` is true while a single direction is effective and false after release. Speed, stopping, and reversal match Feature 02.
3. **Blocked input and opposing directions.** Walk left into the wall and keep holding left. Both properties stay true while the floor supports the player and the wall blocks horizontal travel. Hold right as well and verify `HasHorizontalInput` becomes false while `IsGrounded` stays true. Release left while keeping right held and verify horizontal intent returns and the player walks away.
4. **Open ledge.** Walk right off the floor. `IsGrounded` becomes false on the first controller tick after the last supporting contact disappears. Keep holding right, then release it while falling. `HasHorizontalInput` changes from true to false, and gravity and air control behave as in Feature 02.
5. **Wall-only contact.** Temporarily start at `(-9.5, 3)` and hold left while descending along the wall. `IsGrounded` stays false during wall-only contact and becomes true after floor support is reported, even while the wall contact continues. `HasHorizontalInput` stays true while left is held.
6. **Underside and trigger contacts.** In temporary test setups without floor support, use a brief upward Rigidbody2D velocity to contact the raised platform’s underside, then run a separate falling test through a trigger placed above the floor. `IsGrounded` stays false during each isolated contact. Discard temporary test changes afterward.
7. **State contract and inspection.** In Play Mode, verify that both values are visible and read-only on the `PlayerController` Inspector. Review the implementation to confirm the Inspector reads the gameplay properties directly, neither property is externally writable, and support depends on contact rather than velocity. Confirm there is no Game view overlay, continuous Console logging, or external package dependency.

## Edge cases

- Before physics reports support, a player spawned slightly above the floor is airborne even with zero input.
- At the floor–wall seam, the floor contact supplies support while the wall blocks movement. Grounding persists until the last qualifying contact disappears.
- Two keys for the same direction count as one effective direction. Opposing directions cancel in the air as well as on the ground.
- A future platform carrying the player with zero effective horizontal input leaves `HasHorizontalInput` false. While a qualifying contact persists, `IsGrounded` stays true.

## Examples

| Situation | `IsGrounded` | `HasHorizontalInput` |
|---|---|---|
| Standing on the floor with no input | True | False |
| Walking on the floor | True | True |
| Holding left against the wall while supported by the floor | True | True |
| Holding left and right while supported by the floor | True | False |
| Falling along the wall while holding left | False | True |
| Falling beyond the ledge after releasing input | False | False |
| Riding a future moving platform with no input | True | False |

## Out of scope

Jumping, coyote time, jump buffering, environmental freeze and its consumer sequencing, moving platforms and passenger transport, changes to movement tuning or collision layers, and player-facing state displays.
