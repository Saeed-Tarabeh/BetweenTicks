# Feature 20 — Connecting Corridors

## Goal

Make the three handoffs between the four HA03 puzzle rooms read as short corridors. The Backlog lists Connecting corridors as a Must.

## Feature behavior

Use each source room's existing exit approach and each destination's safe approach from spawn as the two sides of a corridor. Keep the existing green exit markers and triggers. On arrival, a matching muted doorway silhouette just behind the player suggests where they came from. The player can walk right toward the next puzzle on the existing floor. This keeps the connections short and uses the room boundary behavior from Feature 16.

| Link | Source approach and exit center | Destination approach, spawn and arrival marker center |
|---|---|---|
| The Awakening → The Crossing | Exit Bank to (24.5, 1.1) | Start Bank, spawn (−6, 0.5), marker (−7, 1.1) |
| The Crossing → The Trap | Exit Bank to (37.5, 1.1) | Corridor Floor, spawn (−4, 0.5), marker (−5, 1.1) |
| The Trap → The Last Tick | Corridor Floor beyond blade B to (17.5, 1.1) | Start Bank, spawn (−4, 0.5), marker (−5, 1.1) |

Positions are world-space XY in Unity units on the gameplay plane. Each destination owns one scene-local `Arrival Marker`. Reuse the existing doorway sprite and material at 1.6 × 2.2 units with its base at Y = 0. Use a muted neutral tint that stays readable against the backdrop and sort it behind the player. Give it only a Transform and SpriteRenderer. The existing floors, walls, puzzle geometry and fixed cameras provide support, boundaries and framing.

Each living-player exit overlap advances once through the local `RoomCompletion` and `RoomRestart` to the exact existing destination scene path, using the current asynchronous Single load. Arrival starts at the authored spawn with fresh local player and machinery state. Keep one player, camera and environmental time controller per loaded room. The Last Tick retains its provisional completion and R replay.

Preserve the fixed-step order of death, completion, player control and grounding, environmental time, machinery and passenger transportation. Machinery uses the shared current-tick multiplier, holds on effective horizontal input or airborne movement, and resumes after grounded idle (including passive carry) with the existing 0.06 s grace and 0.50 s smoothstep ramp. Player physics and hazard collision stay active during the hold. Death and R reload the current room through the existing dispatcher.

## Acceptance criteria

1. **Readable corridor approaches.** In the three destination scenes, inspect marker placement and components against the table. At 4:3 and 16:9, the fixed view shows the marker and spawn clearly. Walk from each arrival toward the first puzzle cue on the existing floor. Each approach is walkable with ordinary input and the marker produces no collision or transition.
2. **Three handoffs on the playable route.** In Editor Play Mode, start in The Awakening and follow all four puzzles. Each intermediate doorway loads its expected destination once without a completion panel. The player begins at the authored spawn with responsive controls. The Last Tick still shows its completion panel at the final doorway and fresh R replays it.
3. **Local recovery and existing mechanics.** In a destination, press R on the arrival approach and confirm one local restart at its own spawn. In the route, observe idle shuttle carry and movement freezing the machinery. In The Trap, touch a frozen blade to verify one local reload and fresh machinery poses. Confirm the four enabled gameplay scenes remain in order and SampleScene and MechanicsTest are excluded.

## Edge cases

- Walking left through an arrival marker keeps the player in the current scene. The existing end wall bounds the route.
- A pending restart before advancement dispatch takes priority under Feature 16. After dispatch, the existing load guard prevents a second load.

## Examples

| Situation | Expected result |
|---|---|
| Walk through The Crossing's green doorway after the shuttles | The Trap loads at its safe spawn beside the muted arrival marker. Walk right toward its first waiting mark. |
| Press R beside The Last Tick's arrival marker | The Last Tick reloads at its own spawn with its puzzle reset. |

## Out of scope

New scenes, additional passage geometry or puzzles, backtracking, transition effects, hybrid cameras, new mechanics, final ending and final art.
