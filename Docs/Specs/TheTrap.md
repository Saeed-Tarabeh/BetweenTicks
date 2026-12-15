# Feature 18 — The Trap

## Goal

In HA03 room 3, wait for rotating blades to clear a passage, then move to hold their safe angles. Progress from The Crossing and finish at a local replay endpoint.

## Feature behavior

Author `Assets/Scenes/TheTrap.unity` with placeholder sprites, the existing 2D lighting and these world-space settings.

| Object | Configuration |
|---|---|
| Corridor | Continuous floor from X = −6 to 20 with top Y = 0. End walls at X = −6.5 to −6 and 20 to 20.5, from Y = −1 to 5. Player spawn (−4, 0.5). |
| Blade A and B | Centers (2, 1.55) and (10, 1.55). Both begin vertical at Z = 90°. A rotates at +60°/s and B at −90°/s. Each uses a red 3.6 × 0.25 bar and a matching centered, enabled `Hazard` BoxCollider2D trigger, with a simulated kinematic body, X/Y locked and interpolation disabled. |
| Waiting marks | Visual-only marks at X = −0.25 and 7.75, 2.25 units before the respective pivots. Keep the intervening floor clear. |
| Player and time | Reuse the shared input and approved player (0.75 × 0.90 collider, speed 5 units/s, jump 6.5 units/s). Use one room-local `EnvironmentalTimeController` for both blades, with 0.06 s grace and 0.50 s smoothstep ramp. Reuse `EnvironmentalDeath` (Fall Death Y = −4), `RoomRestart` and `ManualRoomRestartInput`. |
| Camera and exit | Fixed orthographic camera at (7, 2, −10), size 10.5. Green doorway and matching 1.6 × 2.2 trigger at (17.5, 1.1). Local `RoomCompletion` in PrototypePanel mode with an initially hidden “The Trap Complete” / “Press R to replay” overlay. |

Walk to the first mark, stand still until the blade is nearly horizontal, then hold movement to pass underneath. Repeat at the second mark. The different speeds stagger the initial openings. At horizontal, the blade's lower edge is at Y = 1.425, leaving 0.525 units above the grounded player. The marks leave roughly 0.07 units beyond the full sweep even with the player's front edge included. The first horizontal cues are at 1.5 and 1.0 environmental seconds respectively. A missed cue recurs after half a turn. Read the visible bar and stay grounded while crossing.

Preserve the existing fixed-step sequence from death and completion through player control, environmental time, machinery and passenger transportation. Effective horizontal input or airborne movement holds both blades at their current angles. Grounded idle resumes both with the shared grace and ramp. Player physics and lethal trigger overlaps remain active during a hold. Overlap requests one reload of the current room. R also reloads it, restoring the vertical poses and hidden panel. Holding R across the load requires release before a fresh press can reload again.

Set The Crossing's saved doorway to Progression with its local dispatcher and the exact path `Assets/Scenes/TheTrap.unity`. Clear the old panel reference and remove the prototype Canvas. Preserve the doorway footprint and shuttle route. Enable The Trap third in the effective build list, after The Awakening and The Crossing.

## Acceptance criteria

1. **Hazard timing and traversal.** Verify the saved geometry, local references and framing at 4:3 and 16:9. From spawn, wait at each mark, observe rotation, freeze a near-horizontal pose with movement and pass both blades. A missed opening returns. An immediate run or jump at the initial vertical blade cannot bypass it.
2. **Local lifecycle.** Walk into a frozen blade and observe one reload of The Trap. Confirm authored spawn and blade poses, zero initial multiplier and a hidden panel. Finish alive, see the local overlay with player and blades stopped, and replay with R.
3. **Production progression.** Follow the saved route from The Awakening through The Crossing to The Trap in Editor. Defer Windows build verification until the final game is complete. Each doorway loads the next room once without an intermediate overlay. The build contains the three production rooms in order and excludes SampleScene and MechanicsTest.

## Edge cases

- If movement begins too early, stop outside the sweep and wait for the next opening. Releasing input under a blade can let it resume and kill the player.
- An airborne player holds rotation and remains vulnerable to the occupied bar.

## Out of scope

The Last Tick, final ending, menus, production art and audio, moving doors in this room, and changes to shared gameplay scripts, tuning or input.
