# BetweenTicks project instructions

## Project

BetweenTicks is a Windows 2D puzzle platformer set in an abandoned mechanical city. The world only moves when the player stands still.

- Unity 6000.3.28f1, Universal 2D template 6.1.6, URP 17.3.0 with the 2D Renderer.
- Input System Package only (1.20.1). Use the project's Input Actions asset.
- Read `Docs/HLD.md` for gameplay rules and `Docs/Backlog.md` for scope. HA02 targets one complete playable puzzle with a provisional ending.

## Proposed architecture and conventions

The project currently has no gameplay scripts. Use these conventions as the starting point for approved feature specs.

- A player controller owns input, grounding, jumping and `Rigidbody2D` movement. Player physics keep running during environmental freeze.
- One environmental time controller reads player state and owns the normalized speed multiplier. Freeze on effective horizontal input, including against a wall, or when airborne. Continuous grounded idle starts the grace period and smoothstep ramp defined in Feature 08.5. Passive platform carry with zero effective input counts as idle.
- Moving platforms and blades own their motion and use the shared current-tick multiplier. Hold motion at zero, retain motion progress, and keep hazard collision active. Apply passenger transport using the platform’s actual current-tick velocity. Keep passenger transport and room reset separate from the environmental time decision.
- Group scripts by feature under `Assets/Scripts/`. Give each component one responsibility. Match script filenames to class names, use PascalCase for types and methods, and camelCase for private fields.
- Expose designer-tunable values such as speed, jump strength and travel distance as private serialized fields on the owning component. Use values from the approved spec.

## Workflow

1. Plan from the HLD, Backlog, relevant specs, and existing architecture. Resolve routine technical decisions independently and record the chosen approaches and reasoning in the spec. Ask the project owner one question at a time only for ambiguous or conflicting requirements, significant gameplay or scope changes, changes to existing architecture or approved behavior, or choices with meaningful trade-offs. Present the complete new or revised feature spec for approval before implementing it.
2. Implement one small working step at a time. Compile in Unity and check the Console before proceeding.
3. Provide Play Mode steps tied to the spec's acceptance criteria, with expected results and verification status.

Unity CLI is already on Windows PATH at `%LOCALAPPDATA%\Unity\bin\unity.exe`. The Codex sandbox blocks access to it. Use approved execution outside the sandbox. `unity status` verified the Editor connection through Unity Pipeline 1.0.1. Check `unity --help` and `unity list` for supported CLI and Editor commands.

## Never do

- Never use `Time.timeScale` to freeze the entire game for the core environmental freeze mechanic.
- Never use the legacy Input Manager.
- Never directly edit Unity scene, prefab or serialized asset YAML as text. Use the Unity Editor or supported Unity CLI commands.
- Never invent Unity CLI commands. Check the supported syntax before running them.
- Never implement unspecified features or expand the approved scope.
- Never commit or push changes. The project owner makes every commit.
