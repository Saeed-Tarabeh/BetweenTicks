# BetweenTicks project instructions

## Project

BetweenTicks is a Windows 2D puzzle platformer set in an abandoned mechanical city. HA02 ships The Awakening and its provisional ending. Keep SampleScene and MechanicsTest out of the build.

- Unity 6000.3.28f1, Universal 2D template 6.1.6, URP 17.3.0 with the 2D Renderer.
- Input System Package only (1.20.1). Use the project's Input Actions asset.
- Read `Docs/HLD.md` for gameplay rules, `Docs/Backlog.md` for scope, and `Docs/Specs/` for approved behavior and tuning.

## Architecture and conventions

- Preserve the fixed-step order: death, completion, player control and grounding, environmental time, platform and blade motion, then passenger transportation.
- The room owns one environmental time controller. Effective horizontal input or airborne movement freezes the machinery. Grounded idle starts the grace period and smoothstep ramp in Feature 08.5. Passive carry counts as idle. Keep player physics and hazard collision active during environmental freeze.
- Moving platforms and blades use the same current-tick multiplier and retain their progress during a hold. Passenger transportation uses the platform’s actual current-tick velocity.
- Death and completion stop the player through separate scene-local components. Automatic death restart and R share the room’s reload path. Reload the authored scene to reset it. Author the fixed camera in the scene.
- Group scripts by feature under `Assets/Scripts/`. Give each component one responsibility. Match script filenames to class names, use PascalCase for types and methods, and camelCase for private fields.
- Expose designer-tunable values such as speed, jump strength and travel distance as private serialized fields on the owning component. Use values from the approved spec.

## Workflow

1. Plan from the HLD, Backlog, relevant specs, and existing architecture. Resolve routine technical decisions independently and record the chosen approaches and reasoning in the spec. Ask the project owner one question at a time only for ambiguous or conflicting requirements, significant gameplay or scope changes, changes to existing architecture or approved behavior, or choices with meaningful trade-offs. Present the complete new or revised feature spec for approval before implementing it.
2. Implement one small working step at a time. Compile in Unity and check the Console before proceeding.
3. Provide Play Mode steps tied to the spec's acceptance criteria, with expected results and verification status.

The Unity CLI is at `%LOCALAPPDATA%\Unity\bin\unity.exe` and connects through Unity Pipeline 1.0.1. Use approved execution if the sandbox blocks it. Check `unity status`, `unity --help`, and `unity list` before driving the Editor.

## Lesson 7 hook usage

- Edit C# through the verified PowerShell path so the automatic compilation hook runs. The installed Codex version has an observed `apply_patch` hook coverage gap.
- Never use `apply_patch` or direct text editing on Unity scenes, prefabs, or serialized assets. Modify them through the Unity Editor or supported Unity CLI commands.
- Automatic hook execution was verified in the terminal Codex CLI. Automatic execution in the VS Code extension remains unverified.
- Record missing tests and unavailable verification tools as incomplete checks. A successful check requires the relevant tool to run and report a passing result.

## Never do

- Never use `Time.timeScale` to freeze the entire game for the core environmental freeze mechanic.
- Never use the legacy Input Manager.
- Never directly edit Unity scene, prefab or serialized asset YAML as text. Use the Unity Editor or supported Unity CLI commands.
- Never invent Unity CLI commands. Check the supported syntax before running them.
- Never implement unspecified features or expand the approved scope.
- Never commit or push changes. The project owner makes every commit.
