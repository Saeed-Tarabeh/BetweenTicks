# Feature 12 — Basic Camera

## Goal

Give the player a stable side view of the puzzle room so they can read the route and observe platforms and hazards while planning a move.

## Feature behavior

Use one fixed, room-owned orthographic Unity Camera with the existing URP 2D renderer. Reuse `Inspection Camera` in `MechanicsTest` and set its position to **(1.25, 1, −10)**, rotation to **(0°, 0°, 0°)**, and Orthographic Size to **9.5**. Keep its full-screen viewport and existing rendering, background, and AudioListener setup. Author the framing in the Inspector. A fixed room view keeps the entire puzzle available while the player moves or waits, so this feature needs no camera script or gameplay references.

Frame the spawn, outer left wall, floor, raised platform, full moving-platform path and rider clearance, full blade sweep, and right ledge. Keep the usual walk-off fall visible through detection at widescreen aspects. At 4:3, keep the ledge and initial drop visible. A player continuing to steer right after leaving the room may leave the frame before death at that aspect. Camera edges have no effect on movement, collision, or death detection.

Keep vertical framing fixed as the window size changes. An orthographic size of 9.5 shows **19 world units vertically**, from **Y = −8.5 to 10.5**. The horizontal span is **19 × viewport aspect ratio**, centered at **X = 1.25**. Use the full viewport with the normal Unity projection. At 4:3 and wider, keep the core puzzle visible. Wider windows show more space to either side. Narrower windows may crop the edges. Keep existing project display settings.

The camera pose and size stay fixed during walking, jumping, passive carry, environmental freeze, grace, acceleration, and full speed. The camera has no time or restart subscription. Automatic and manual restart reload the room and restore the authored shot on the first rendered frame of the replacement room.

For Feature 13, author the same kind of fixed camera for The Awakening using its own layout. Frame the spawn, exit approach, traversal routes and full movement ranges of puzzle elements. Allow clearance for the player on rides and jumps. Fit the authored view to the narrowest supported aspect. For an intended framing rectangle with half-width `w` and half-height `h`, including clearance, center the camera on the rectangle and use a size of at least `max(h, w / aspect)`. MechanicsTest's coordinates apply to its own layout.

## Acceptance criteria

1. **Camera setup.** Inspect the saved `Inspection Camera`. Confirm a single enabled room camera, orthographic projection, the specified pose and size, full viewport, existing 2D renderer and one AudioListener. Confirm camera framing uses Inspector settings and has no gameplay dependency.
2. **Puzzle visibility.** At 16:9 and 4:3, confirm the outer left wall at X = −11, complete floor and raised platform, spawn, moving platform at both endpoints, rider clearance, and blade at both horizontal and vertical orientations are visible. Frame the full blade sweep within its approximately **1.21-unit** radius about **(8, 4.8)**. Walk the main route and verify visible jump and landing poses and the start of the right drop.
3. **Resolution and aspect.** Test **1280 × 720** and **1920 × 1080** for identical world bounds at 16:9. Test **1280 × 800** at 16:10, **1024 × 768** at 4:3, and **2520 × 1080** at 21:9. Check viewport bounds on the gameplay plane within **0.01 world units** of the values below. Resize or switch aspect during Play Mode and verify that the visible width changes with aspect while height and center stay fixed.

   | Aspect | Visible X bounds | Visible Y bounds |
   |---|---|---|
   | 4:3 | −11.42 to 13.92 | −8.50 to 10.50 |
   | 16:10 | −13.95 to 16.45 | −8.50 to 10.50 |
   | 16:9 | −15.64 to 18.14 | −8.50 to 10.50 |
   | 21:9 | −20.92 to 23.42 | −8.50 to 10.50 |

4. **Fall visibility.** At 16:10 and 16:9, walk off the right ledge at normal speed while holding right. Verify the full player sprite stays in view from ledge departure through the detected death pose at or below Y = −4. At 4:3, verify ledge departure and initial descent are visible. Use a debugger or temporary observer if the automatic reload makes the death pose too brief to inspect.
5. **Fixed framing through gameplay.** Record camera position, rotation and size at startup. Walk, jump and ride the platform. Observe the environment while frozen, in grace, accelerating and at full speed. Verify the camera values stay constant and fixed geometry stays at the same screen positions for a given viewport size.
6. **Restart and regression.** Trigger automatic restart by falling and manual restart with R. Verify the replacement room renders with the same framing at the current aspect, one active camera and one AudioListener. Confirm movement, jump, carry, hazard, time smoothing and both restart paths behave as before. Keep `MechanicsTest` excluded from the normal Windows build scene list, restore any temporary test settings, and finish with zero unexpected Console errors or warnings.

## Edge cases

- The 4:3 view keeps the puzzle visible. A continued fall beyond the right side can leave that view, and death still uses the existing world-space boundary.
- Resizing during gameplay changes view width with aspect. The center, height and room state stay fixed.
- A future room with wider routes or taller jumps needs its own authored framing. Include the full travel range during authoring so a moving object does not leave the intended view.

## Examples

| Situation | Expected result |
|---|---|
| The player rides a platform while the environment accelerates | The rider, platform and room remain visible in a stable shot. |
| The window switches from 16:9 to 4:3 | The viewport shows less space to either side and retains the core puzzle. |
| The player dies or presses R | The replacement room starts in the same authored shot. |

## Out of scope

Player follow, hybrid corridor cameras, runtime bounds tracking, dynamic zoom, letterboxing and aspect-ratio enforcement, camera shake, cinematic cameras, transitions, advanced visual effects, and changes to room layout or gameplay.
