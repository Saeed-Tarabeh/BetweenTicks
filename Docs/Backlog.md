# BETWEEN TICKS · Feature backlog and scope plan

## Backlog (MoSCoW)

- **Must:** without it the game isn't finished. Together, the Musts make a complete game from main menu to ending, and nothing more.
- **Should:** important, and planned, but the game still works without it.
- **Could:** nice to have, only if there is time left.
- **Won't (this semester):** a decision, written down, so it doesn't creep back in.

Effort: S = Small, M = Medium, L = Large. Estimates are relative, not measured durations. Excluded features have no implementation effort scheduled.

| Feature | MoSCoW | Why | Effort (S/M/L) |
|---|---|---|---|
| Horizontal movement | Must | Basic traversal | S |
| Player jumping | Must | Essential platforming | S |
| Movement state detection | Must | Determines environmental time | M |
| Environmental time controller | Must | Core mechanic with immediate freeze and smooth resumption after continuous grounded idle | M |
| Independent player physics | Must | Player moves while the world is frozen | M |
| Permanent platforms | Must | Basic level geometry | S |
| Moving platforms | Must | Core timing puzzles | M |
| Moving platform passenger handling | Must | Player can ride platforms while stationary | M |
| Rotating blades | Must | Introduces moving hazards | M |
| Moving doors | Must | Creates timing-based obstacles | M |
| Environmental death detection | Must | Creates consequences for mistakes | S |
| Automatic room restart | Must | Allows immediate retries | M |
| Manual room restart | Must | Prevents softlocks | S |
| Four handcrafted puzzle rooms | Must | Complete gameplay experience | L |
| Connecting corridors | Must | Connects the puzzle rooms | S |
| Basic camera system | Must | Provides visibility during traversal | S |
| Main menu | Must | Starts and exits the game | S |
| Pause menu | Must | Resume, restart and return to menu | S |
| Game ending | Must | Provides a completion condition | S |
| Coyote time | Should | Makes jumping more forgiving | S |
| Jump input buffering | Should | Improves movement responsiveness | S |
| Crushing machinery | Should | Adds timing-based puzzle variety | M |
| Pressure plates and switches | Should | Enables environmental interactions | M |
| Hybrid camera | Should | Fixed puzzle views and following corridor views | M |
| Silhouette art style | Should | Establishes visual identity | M |
| Mechanical city environments | Should | Establishes atmosphere | M |
| Atmospheric lighting | Should | Reinforces isolation | M |
| Ambient soundtrack | Should | Supports the target experience | S |
| Machinery and movement SFX | Should | Provides atmosphere and feedback | S |
| World-state visual feedback | Should | Communicates whether time is frozen | S |
| Audio settings | Should | Allows volume adjustment | S |
| Conveyor belts | Could | Additional traversal puzzles | M |
| Falling platforms | Could | Additional timing challenges | M |
| Projectiles | Could | More complex hazard puzzles | M |
| Environmental storytelling | Could | Adds narrative depth | S |
| Scattered written clues | Could | Adds context to the abandoned city | S |
| Additional puzzle rooms | Could | Extends the experience | L |
| Graphics settings | Could | Allows visual customization | M |
| Cinematic ending | Could | Creates a more memorable conclusion | M |
| Combat | Won't | Distracts from puzzle solving | — |
| AI-controlled enemies | Won't | Unnecessary system complexity | — |
| Health and limited lives | Won't | Unlimited retries encourage experimentation | — |
| Inventory and collectibles | Won't | Unrelated to the core mechanic | — |
| Additional abilities and upgrades | Won't | Preserves the single-mechanic identity | — |
| Multiplayer | Won't | Significantly increases complexity | — |
| Procedural generation | Won't | Puzzles require deliberate design | — |
| Persistent save system | Won't | Unnecessary for a short experience | — |
| Level selection | Won't | Unnecessary for linear progression | — |
| Complex animations | Won't | Prioritizes gameplay over animation work | — |
| Extensive dialogue and cutscenes | Won't | Preserves mystery and limits scope | — |

## Scope plan

The MoSCoW priorities describe the semester game. The HA02 row records the implemented prototype. The later rows describe planned work.

| Deadline | What must be playable | Backlog items |
|---|---|---|
| Home Assignment 02 · Prototype · Lesson 7 | Implemented. The Awakening is playable from spawn to provisional completion, with R replay and placeholder presentation. | Horizontal movement, jumping, movement state detection, environmental time controller with Feature 08.5 environmental time smoothing, independent player physics, permanent and moving platforms, passenger handling, rotating blades, environmental death detection, automatic and manual room restart, fixed camera, The Awakening and provisional ending. |
| Home Assignment 03 · Agentic Workflow · Lesson 10 | All four connected puzzle rooms and complete gameplay flow from menu to ending. | Moving doors, remaining puzzle rooms, connecting corridors, main menu, pause menu and final gameplay ending; stabilize existing Musts. |
| Home Assignment 04 · Generative Assets · Lesson 12 | AI-made visuals, music, SFX and UI integrated into the playable game. | Silhouette art, mechanical city environments, atmospheric lighting, ambient soundtrack, machinery and movement SFX, UI assets and world-state visual feedback. |
| Final Project · 3 days before Lesson 14 | Every Must done. A finished, tested Windows game. | All 19 Musts complete and verified; remaining Shoulds and Coulds only as time permits. |

HA02 implementation order places Feature 08.5 — Environmental Time Smoothing after Feature 08 — Rotating Blades and before Feature 09 — Environmental Death Detection.

**Course deliverables.** HA02 requires root `CLAUDE.md`, feature specifications, a Windows build, and the updated Dev Log. The repository also keeps `AGENTS.md` to direct Codex to `CLAUDE.md`. HA03 includes the agentic workflow, planning/implementation/review skills and an additional custom skill or Editor tool. HA04 includes asset provenance. The final project includes a tested build and a backup demonstration video.

Lesson 6 lists tests for one core system in its class checklist. Whether HA02 requires a committed automated suite remains unconfirmed.

## Puzzle room progression

| Room | Purpose |
|---|---|
| 1 — The Awakening | Introduce movement, jumping and time-freezing using simple machinery and moving platforms. |
| 2 — The Crossing | Use stillness to reposition platforms before crossing gaps. |
| 3 — The Trap | Freeze dangerous moving machinery at safe positions to traverse the room. |
| 4 — The Last Tick | Combine previously learned mechanics to reach the final exit. |

The Awakening is implemented in HA02. Rooms 2–4 and the short connecting corridors are planned for HA03. The semester target is 10–15 minutes total.

**Riskiest Must, and my plan B:** The environmental time controller and its interaction with independent player physics and moving-platform passengers are the greatest risk. The player must remain controllable when the environment freezes, be carried by platforms without freezing them, and see moving objects resume from the same state. Avoid freezing Unity's entire physics simulation; use a centralized environmental time controller with individually controlled objects. If complex physics interactions are unreliable, simplify them to predictable scripted movement and simplify puzzle layouts, preserving the core time-control rules and a complete playable game.
