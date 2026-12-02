# BETWEEN TICKS · One-page HLD

*The world only moves when you don't.*

**One-line pitch:** A 2D puzzle platformer set in an abandoned mechanical city where the player controls the movement of the environment by moving or standing still.

**Genre · view · platform:** Puzzle platformer · 2D side view · Windows PC · Unity.

## Target experience

The player should feel isolated and curious while exploring a mysterious mechanical city. Solving puzzles should create satisfaction through manipulating time, understanding environmental patterns and carefully planning movement.

## Core loop

Observe → Plan → Manipulate → Traverse. Each completed puzzle brings the player closer to escaping the city.

**Core rule:** The environment freezes immediately on effective horizontal input, even against a wall, or when the player jumps or falls. Continuous grounded stillness starts a short grace period followed by a smooth return to full environmental speed. The player counts as still while carried by a platform with zero effective input. Player physics remain independent. Environmental objects resume from their retained positions and motion progress, and frozen hazards remain dangerous. The mechanic uses no dedicated time-control button, cooldown or energy meter.

## Win and lose conditions

- **HA02 win:** Reach the green doorway in The Awakening. The completion overlay appears, the player and machinery stop, and R replays the room.
- **Semester win target:** Complete four connected, handcrafted puzzle rooms and reach the final exit. Target playtime is 10–15 minutes.
- **Lose:** Contact with environmental hazards or falling into a deadly pit automatically restarts the current room. Retries are unlimited. Restart restores environmental objects to their initial state.

## Controls

- A / Left Arrow — Move left; D / Right Arrow — Move right.
- Space / W / Up Arrow — Jump.
- R — Restart the current room or replay after completion.
- Esc — Pause the game and environment, planned for HA03.

## Implemented in HA02

- Horizontal movement, jumping, movement state detection, environmental time controller and independent player physics.
- Permanent and moving platforms, passenger transportation, rotating blades, and environmental death detection.
- Automatic and manual room restart, a fixed room camera, The Awakening, and a provisional ending with replay.

## Future semester scope

Moving doors, three more puzzle rooms, connecting corridors, main and pause menus, and the final ending are planned for HA03. HA04 adds the final visual and audio treatment described below.

## Look and sound

Dark silhouette visuals, atmospheric lighting and abandoned mechanical environments. Subtle ambient music and machinery sound effects reinforce the contrast between a moving and frozen world.

## Out of scope this semester

Combat, AI-controlled enemies, health and limited lives, inventory and collectibles, additional abilities and upgrades, multiplayer, procedural generation, persistent save system, level selection, complex animations, and extensive dialogue and cutscenes.
