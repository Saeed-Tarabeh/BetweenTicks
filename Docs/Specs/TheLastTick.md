# Feature 19 — The Last Tick

## Goal

Complete the fourth HA03 room by combining passive platform carry, safe blade timing and a door crossing. Connect The Trap to the final doorway.

## Feature behavior

Author `Assets/Scenes/TheLastTick.unity` with placeholder sprites and existing 2D lighting. Positions and dimensions are in world units.

| Object | Configuration |
|---|---|
| Room and spawn | Start bank X = −6 to 0 and exit bank X = 18 to 36, both Y = −1 to 0. Open pit between them. Player spawn (−4, 0.5). End walls X = −6.5 to −6 and 36 to 36.5, Y = −1 to 5. |
| Shuttle | Solid 2 × 0.25 deck at (15, −0.125), offset (−12, 0), speed 2.5 units/s. Use the existing kinematic MovingPlatform setup. Mark the track and boarding and dismount zones visually. Put a takeoff mark at X = −0.6. |
| Blade | Center (23, 1.55), initial Z = 90°, speed +60°/s. Reuse The Trap's 3.6 × 0.25 red bar and matching centered Hazard trigger with its kinematic setup. Mark the safe waiting position at X = 20.75. |
| Door | Solid 0.50 × 1.50 panel centered at (29, 0.75) when closed. Lift 1.25 units at 1.5 units/s with a 0.50 environmental-second open hold. Solid pocket spans X = 28.6 to 29.4 and Y = 1.15 to 5. Keep the opening visible. Mark X = 28 for waiting and keep both sides clear of the shuttle route and blade sweep. Wire the local player collider, time controller and RoomCompletion to MovingDoor. |
| Camera and endpoint | Fixed orthographic camera at (15, 1, −10), size 17. Green doorway and matching 1.6 × 2.2 trigger centered at (34, 1.1). RoomCompletion uses PrototypePanel mode with an initially hidden overlay reading “The Last Tick Complete” and “Press R to replay.” This gives the room a playable endpoint for the separate final ending feature. |

1. Wait at the takeoff mark until the shuttle center reaches X = 3–4.5. Jump toward the center and land with neutral input. Ride right, then jump from near the deck center at X = 14–15 toward X = 18.6 on the exit bank. These targets are nominally 3.6–5.1 and 3.6–4.6 units away respectively, within the existing roughly 6.6-unit level jump reach. A missed shuttle cue returns after reversal. The 18-unit pit makes a carry necessary. Even allowing a 6.7-unit jump and 0.375 units of overhang at each edge, two jumps via one stationary 2-unit deck span at most 16.9 units.
2. Wait at the blade mark for a near-horizontal bar, then hold right and pass beneath it on foot. At horizontal its lower edge is 0.525 units above the grounded player's head. The waiting mark clears the full sweep. If the opening passes, wait for another half-turn.
3. Wait one unit before the door until the panel is fully raised, then hold right until clear. The panel bottom is 1.25 units above the floor when fully open and the pocket leaves 1.15 units of clearance for the 0.90-unit player. The tall pocket blocks jumps over the door. If the player stops beneath the opening, the existing door obstruction check holds any unsafe step. Move clear to let the cycle resume on grounded idle.

Reuse the approved player and shared input with 5 units/s horizontal speed, 6.5 units/s jump speed and gravity scale 1. One room-local EnvironmentalTimeController serves all three machines with 0.06 s grace and a 0.50 s smoothstep ramp. Preserve the order of death, completion, player control and grounding, environmental time, machinery, then passenger transportation. Effective horizontal input or airborne movement holds all three mechanisms at their retained progress. Grounded neutral riding qualifies as idle and carry uses the shuttle's current-tick velocity. Player physics, solid contacts and hazard checks stay active while the world holds.

Reuse EnvironmentalDeath with Fall Death Y = −4, RoomRestart and ManualRoomRestartInput. A missed jump into the pit, lethal blade contact or a fresh R press reloads the current room once. Reload restores the authored player and machine poses, closed door with a fresh cycle, zero initial multiplier and hidden overlay. R retains release-before-rearm across loads. Reaching the doorway alive stops the player and all three machines and shows the replay overlay.

Once standalone play is verified, set The Trap's existing exit to Progression using its local RoomRestart and exact destination `Assets/Scenes/TheLastTick.unity`. Preserve the trigger footprint, clear its panel reference and remove its prototype Canvas. Enable The Last Tick fourth after The Awakening, The Crossing and The Trap.

## Acceptance criteria

1. **Readable combined puzzle.** The full route and cues are visible at 4:3 and 16:9. A normal-input run boards and rides the shuttle, crosses the held blade on foot and freezes the open door through passage. All three mechanisms share the hold and resume behavior. A skipped cue recurs. The pit requires carry, and the closed door blocks walking and jumping past it.
2. **Local recovery and finish.** A pit miss and frozen-blade contact each reload The Last Tick once with fresh authored state. A player who stops beneath the door can move clear without being pushed or killed by it. The exit shows the local overlay and stops the player and machinery. Fresh R replays the room once, including from the overlay.
3. **Four-room route.** The saved Editor route advances through each intermediate exit once in Single mode with no intermediate overlay. The Last Tick arrives at its safe spawn with fresh local state, and R reloads it. The four production scenes are enabled in order and SampleScene and MechanicsTest are excluded.

## Edge cases

- Holding right at a closed door keeps it closed. Back up to the wait mark and release input to let it open.
- Releasing input beneath the blade can restart rotation and cause lethal contact. Wait outside its sweep if a cue is missed.

## Examples

| Situation | Expected result |
|---|---|
| The rider waits with neutral input and jumps at the far cue | Idle carry advances all three machines. Takeoff holds their current poses while the player lands independently. |
| The player misses the full-open door cue | The next opening returns while the player waits on the mark. |

## Out of scope

Final ending and menu integration, HA04 art and audio, changes to shared mechanics or tuning, and Windows verification until final game verification.

