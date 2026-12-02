# Feature 01 — Permanent Platforms

## Goal

Give the player stable surfaces for observing machinery and planning traversal. Provide a reusable HA02 test scene where movement, jumping, and environmental freeze can be verified before building The Awakening.

## Feature behavior

Use `Assets/Scenes/MechanicsTest.unity` for HA02 mechanics tests. Keep it separate from The Awakening and exclude it from the final Windows build. Leave `SampleScene` unchanged.

Use plain rectangular placeholder sprites and enabled, non-trigger `BoxCollider2D` components aligned to the sprite bounds. The geometry is static and needs no Rigidbody2D, scripts, or packages. Every face is solid in both environmental time states.

Use these initial dimensions in Unity units. Positions are rectangle centers.

| Object | Center (X, Y) | Size (width × height) | Function |
|---|---|---|---|
| Floor | (0, −0.5) | 20 × 1 | Walkable surface at Y = 0, with a right edge at X = 10. |
| Left wall | (−10.5, 2) | 1 × 4 | Meets the floor at its left edge and blocks horizontal travel. |
| Raised platform | (4, 1.25) | 3 × 0.5 | Jump target over the floor with a top at Y = 1.5. |

Keep the floor open between the wall and the raised platform. Leave the space beyond and below the right ledge clear of colliders. Keep the raised platform as a separate object so its height can be adjusted in the Inspector once jumping is available.

## Acceptance criteria

### Verifiable with Feature 01

1. **Layout.** Starting with MechanicsTest open, inspect the scene in 2D view. The floor, left wall, and raised platform are visible. The wall meets the floor without a gap, the floor has a clear approach to the wall and platform, and the right ledge opens into empty space.
2. **Solid, stationary geometry.** Starting with the scene open, inspect the three colliders and record their transforms, then enter Play Mode and observe them. Each object has an enabled, non-trigger collider aligned to its sprite and retains its position, rotation, and size.
3. **Build exclusion.** Starting with the Windows build scene list open, inspect the included scenes. MechanicsTest is absent or disabled.

### Requires the player controller

4. **Ground and wall.** Starting on the clear floor to the right of the wall, walk left and keep holding input on contact. The floor supports the player and the wall stops horizontal travel without penetration.
5. **Open ledge.** Starting on the floor near the right edge, walk right until the player leaves the surface. The player falls freely beyond the ledge.
6. **Raised platform.** Once jumping is available, start beside the platform and jump toward its top. With the platform adjusted to a reachable height if needed, the player can clear the side, land on top, and stand there.

### Requires the player controller and environmental time

7. **Collision across time states.** Starting grounded and idle on the floor with environmental time running, walk into the left wall, continue holding input briefly, then release it. Use the controller to observe Full Speed, Frozen, Grace Period, Accelerating, and Full Speed in that order while checking that the permanent geometry stays stationary and solid. All three rectangles retain their transforms and enabled colliders throughout. The floor supports the player and the wall blocks movement during the freeze.

## Edge cases

- The floor and wall meet at a flush seam. Ground-level movement into the corner should meet a solid barrier.
- The raised platform has solid sides and underside. A jump that contacts the underside is blocked. A jump that clears the edge can land on top.
- The right ledge provides a clear drop for falling tests. Death and recovery belong to later features.

## Examples

- Walk left along the clear floor and hold input against the wall to test freeze while blocked.
- Walk past the right edge to test airborne state without jumping.
- Approach the raised platform from the left and jump onto it to test landing on a permanent surface.

## Out of scope

Player movement, grounding and jumping, environmental time logic, moving platforms and passenger handling, hazards and restarts, camera behavior, The Awakening, and final art.
