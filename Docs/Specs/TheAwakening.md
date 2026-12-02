# Feature 13 — The Awakening

## Goal

Teach the player to observe, plan, manipulate environmental time, and traverse. Let them discover on safe ground that waiting moves the machinery and movement freezes it, then use that rule to cross one pit and reach a clearly marked exit.

## Feature behavior

### Layout and lesson

Create `Assets/Scenes/TheAwakening.unity` as a separate, playable room. Keep `MechanicsTest` dedicated to mechanics verification. The shuttle crossing is the only required challenge. The blade is visible from spawn and stays clear of ordinary traversal. The player starts on a wide safe bank with the shuttle visibly out of jump range. Waiting brings it toward the player. Walking toward the lip or jumping visibly holds the shuttle and blade. The shuttle's orange deck and docking marks show the intended route. Grounded stillness on the deck produces safe passive carry. The green exit stays visible across the gap. A missed jump falls into the pit and restarts immediately through the existing restart flow.

```text
Side view, not to scale. The shuttle starts at the far dock.

 Y=5                   red rotating blade (6, 5)
                                *
 Y=0  |  player -> wait -> jump     stand still / ride -> jump     green exit  |
      |==================|    [near dock] <---------- [shuttle]    |===========|
 X   -8                 0         3.5                    15       19          26
                          <------------- 19-unit pit ------------>
 Y=-4                     . . . . . . fall death line . . . . . .
```

### Scene and object settings

All positions and dimensions are world-space XY values at Z = 0 unless a Z coordinate is given. Sizes are width × height. Transforms use zero rotation and unit scale by default. Scale aligned placeholder sprites and colliders to the listed world dimensions as needed. Use the existing simple sprite and URP 2D visual setup. Dark neutral banks and walls, a blue player, an orange shuttle, a red blade and a bright green exit distinguish their roles.

| Object | Center or position | World size and settings |
|---|---|---|
| Start Bank | (−4, −0.5) | 8 × 1 solid static box. Top Y = 0, spans X = −8 to 0. |
| Left Wall | (−8.5, 2.5) | 1 × 5 solid static box, flush against the start bank at X = −8. |
| Exit Bank | (22.5, −0.5) | 7 × 1 solid static box. Top Y = 0, spans X = 19 to 26. |
| Right Wall | (26.5, 2.5) | 1 × 5 solid static box, flush against the exit bank at X = 26. |
| Player | (−5, 0.5) | 0.75 × 0.9. Reuse the existing dynamic body, solid collider and physics material, movement and jump references, passenger pass, and `EnvironmentalDeath`. Speed 5 units/s, jump speed 6.5 units/s, gravity scale 1, rotation locked, Fall Death Y = −4. |
| Shuttle | (15, −0.2) | 2.4 × 0.4 solid orange deck, top Y = 0. Reuse the simulated kinematic platform with rotation locked, no interpolation, speed 1.5 units/s, and travel offset (−11.5, 0). It starts toward the near dock at (3.5, −0.2). |
| Near Dock Mark | (3.5, −0.8) | 2.4 × 0.12 muted orange visual with no collider. |
| Far Dock Mark | (15, −0.8) | 2.4 × 0.12 muted orange visual with no collider. |
| Rotating Blade | (6, 5) | 2.4 × 0.25 centered red visual and matching `Hazard` trigger. Reuse the simulated kinematic blade body with X/Y position locked and no interpolation. Start horizontal at +90°/s. The centered visual child has local position zero. |
| Exit Marker | (24.5, 1.1) | 1.6 × 2.2 bright green doorway silhouette, flush with the bank top. Visual only. Reserve its rectangle for Feature 14. |
| Inspection Camera | (9, 0.75, −10) | Fixed orthographic size 14, zero rotation, full viewport, existing URP 2D setup and one AudioListener. |
| Global Light 2D | (0, 0) | Reuse the prototype global 2D light settings from `MechanicsTest`. |
| EnvironmentalTimeController | (0, 0) | Explicit player reference. Keep grace 0.06 s, acceleration 0.50 s, and existing execution order. Assign it to the shuttle and blade. |
| RoomRestart | (0, 0) | Assign this room's death detector. Keep `ManualRoomRestartInput` on the same root with the existing `Player/Restart` reference. |

Use a zero-position `Room Geometry` root for the banks, walls and dock marks. Keep the player, moving bodies, exit marker, camera, light, and controller roots directly identifiable in the Hierarchy. Reuse existing components and the shared Input Actions asset. Scene authoring can copy the configured objects through Unity and then rebind all room references. Enable The Awakening as the first Windows build scene. Preserve the existing `SampleScene` entry and keep `MechanicsTest` excluded.

### Intended solution and timing

1. Walk from spawn to the safe edge and stop with the player center around **X = −0.6**. Observe the shuttle starting far away and moving left while the player waits. The last 0.6 units provide a clear takeoff target without standing on the collider's edge.
2. Wait until the shuttle center is in **X = 3.5 to 5.25**, near the left dock. Jump right to freeze it. Aim for the center of the orange deck, release direction above it, and land. A jump from X = −0.6 needs about **4.10 to 5.85** units of horizontal travel to reach those centers, or **0.82 to 1.17 s** at 5 units/s.
3. Keep horizontal input released after landing. The grace and ramp begin again, then the shuttle carries the player right. If it initially travels left, stay aboard through the near reversal.
4. When the player's center reaches **X = 13.5 or more** near the far mark, jump right. Aim for **X = 19.5** or farther on the exit bank. From X = 13.5 that target is **6.0 units** away. Walk to the green doorway at X = 24.5.

With gravity 9.81 units/s² and jump speed 6.5 units/s, the continuous equal-height estimate is **1.325 s** and **6.63 units** of reach, with about **2.15 units** of rise. At the existing 0.02 s fixed step, the gravity-first estimate crosses the takeoff height on step **66**, for about **6.60 units** of horizontal travel. These are planning estimates. Verify completed trajectories and solid contacts in Unity.

At full speed, the **11.5-unit** shuttle leg takes about **7.67 s**. Initial idle grace and smoothstep acceleration add about **0.30 s** versus instantaneous full speed for an uninterrupted leg. From the authored far dock, the shuttle first reaches X = 5.25 after about **6.80 s** of qualifying idle. The boarding window spans **1.75 units** on each side of reversal, or about **2.33 s** total at full speed. For a centered rider, the dismount window from X = 13.5 to 15 and back lasts about **2.00 s**. Use the player's actual position as the dismount cue if boarding off-center. A missed window returns on the next patrol.

### Bypass checks, camera and ending handoff

- **Direct jump.** The banks are 19 units apart. Allowing 0.375 units of collider overhang at each bank, the required center travel is at least **18.25 units**.
- **Stationary shuttle.** Use a conservative **6.70-unit** limit per jump. Even with edge takeoffs and landings on the 2.4-unit deck, two jumps bridge at most **2 × 6.70 + 2.40 + 4 × 0.375 = 17.30 units**. The authored gap leaves **1.70 units** of margin. No other surface spans the gap. The dock marks and blade supply no support. The walls are 5 units high, above the ordinary jump envelope. A valid crossing therefore needs shuttle movement after boarding.
- **Blade clearance.** The blade radius is about **1.21**, so its lowest swept point is about **Y = 3.79**. An equal-height jump from either bank or deck takes the player's top from **Y = 0.9** to roughly **Y = 3.05** at most by the continuous estimate, leaving about **0.74 units** of clearance. Verify the measured clearance throughout the intended route.
- **Camera.** The target framing rectangle is **X = −9.5 to 27.5** and **Y = −5 to 7**, including clearance. Its center is **(9, 1)**. With the authored center at **(9, 0.75)**, the required vertical half-height is **6.25** and horizontal half-width is **18.5**. At 4:3, the minimum size is **max(6.25, 18.5 ÷ (4/3)) = 13.875**. Size 14 gives visible X bounds about **−9.67 to 27.67** and Y bounds **−13.25 to 14.75**. Wider views preserve the height and show more horizontal space.
- **Feature 14 handoff.** Feature 13 considers the route complete when the living player reaches the marked doorway on the exit bank. Feature 14 can place a player-only completion trigger at **(24.5, 1.1)** with a **1.6 × 2.2** footprint matching the visual. In Feature 13 the marker has no gameplay effect.

## Acceptance criteria

1. **Authored room and reuse.** Confirm a separate scene with the listed geometry, coordinates, colors, component values and local references. Verify the start and exit banks are solid, the pit contains no extra support, and the blade and dock marks cannot ground the player. Confirm unchanged shared gameplay parameters and input bindings. Verify The Awakening opens first in a test Windows build, with `MechanicsTest` excluded and preserved.
2. **Readable safe start.** From spawn, confirm the shuttle and blade visibly stop on movement and resume after grounded idle. Verify the player can walk from spawn to the safe takeoff area, land from a jump there, and wait indefinitely while the shuttle patrols. Confirm the far-authored deck is initially beyond boarding range and the green exit is readable from spawn.
3. **Reliable solution.** Complete at least three consecutive clean start-to-exit runs, including boarding on the approach and after the near reversal. Test near both edges of the X = 3.5 to 5.25 boarding window. Confirm a jump freezes the shuttle, landing and idle restart the smoothing sequence, and the rider is carried to the far side before jumping to the exit. Verify a centered dismount at about X = 13.5 as well as near X = 15. Record the elapsed idle approach time, actual jump ranges, and observed window widths against the estimates.
4. **Shortcuts and recovery.** Attempt a late direct running jump, a two-jump crossing with the shuttle held at representative positions including the midpoint, early dismounts, and ordinary jumps at the perimeter walls. Confirm none reaches the exit without shuttle travel. Confirm waiting through either reversal or an extra patrol can recover a missed window. Check that the blade sweep clears the intended jump and ride envelopes.
5. **Death and restarts.** Intentionally miss boarding and dismounting and verify one automatic reload per fall. Verify R from the bank, shuttle and air. Confirm the authored spawn, far dock start, blade orientation, and fresh timing state are restored. Exercise tagged blade contact in a temporary test fixture, restore the safe authored blade placement, and confirm no unexpected Console diagnostics.
6. **Camera and exit.** At 4:3 and 16:9, verify the spawn, puzzle motion, boarding and dismount arcs, exit approach and doorway stay visible. Confirm fixed framing across play and both restart paths. Verify a living player can reach the doorway and continue to move on the exit bank. Confirm the marker is ready for Feature 14's reserved trigger footprint.
7. **Regression and cleanup.** Repeat representative Features 01–12 checks in `MechanicsTest` and verify the scene is unchanged. Remove temporary probes and fixtures, restore temporary build or Editor test settings, and finish with zero unexpected Console errors or warnings.

## Edge cases

- Boarding near the endpoint can leave the shuttle heading briefly back toward the start. Stay still to ride through the reversal.
- A player near the edge of the deck can wait for the far dock or reposition with a brief input and release it to resume travel. The dismount cue is the player's world position.
- A jump pressed after support is lost can be rejected under the existing jump rules. Keep the takeoff point inside the bank and use automatic or R restart after a miss.
- The pit has no lower safe surface. A falling player may steer until reaching the existing death boundary.

## Examples

| Situation | Expected result |
|---|---|
| Player immediately runs to the lip and jumps | The far shuttle stays out of reach. The fall restarts the room. |
| Player waits near the lip, then jumps toward the near dock | The shuttle stops during the jump and supports the landing. |
| Player releases direction after landing on the shuttle | Smooth resumption carries the player toward the far bank. |
| Player reaches the green doorway | The Feature 13 route is complete. Feature 14 will attach completion behavior there. |

## Out of scope

Provisional ending behavior, additional rooms, corridors, mandatory blade timing, menus, final artwork, audio, new gameplay abilities, and retuning existing gameplay mechanics.
