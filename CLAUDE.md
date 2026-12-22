# BetweenTicks project instructions

## Project

BetweenTicks is a Windows 2D puzzle platformer set in an abandoned mechanical city. HA04 covers the main menu, four connected rooms and final ending. Keep SampleScene and MechanicsTest out of the build.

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

Follow this sequence for project feature work, including HA04.

1. Select one feature from `Docs/Backlog.md`.
2. Use `$plan-feature` to write its specification and numbered implementation plan. Record routine technical decisions and their rationale. Ask the owner one question at a time about unresolved requirements or design trade-offs.
3. Obtain and record explicit owner approval of both documents before implementation. Obtain renewed approval if either changes.
4. Create a dedicated branch from the intended base for one approved task whose dependencies are complete. Preserve the approved specification and plan when creating the first task branch. Both files belong in that branch and its pull request. They count as in-scope changes, and the owner may commit them separately on that branch before implementation.
5. Use `$implement-task` to implement only that task in small steps. Recompile in Unity and check the Console after each step.
6. Use `$write-feature-tests` when new automated tests are appropriate.
7. Use `$review-task` for independent verification against the approved acceptance criteria.
8. Return failed reviews to `$implement-task` for correction and repeat independent review.
9. Complete required owner verification. Provide Play Mode steps, expected results, and verification status tied to the acceptance criteria. Return verification failures for correction and re-review. Resolve blocked checks and obtain a review PASS before proceeding.
10. Use `$devlog` to document the session.
11. Every commit requires explicit owner approval of the specific changes. After reviewing the diff and any Dev Log updates, the owner may commit personally or explicitly authorize the agent to execute that specific commit as a separate step if course requirements permit. Never infer commit approval from task or plan approval. Owner-only commit rules in individual skills apply within those skills.
12. Once the task is committed, open one pull request for its dedicated branch as a separate step. Use `.github/pull_request_template.md` to prepare the full description from the actual diff and verification evidence before opening the PR.
13. Only the owner reviews and manually merges the pull request.
14. Begin the next task only after its dependencies are complete.

Never skip required stages, make unauthorized design changes, combine tasks, push directly to `main`, or merge pull requests as the agent or through automation.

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
- Never commit outside the approval process in workflow step 11. Never push changes.

## Assets
- The style guide is `Docs/ArtStyle.md`. Anything you make as code (SVG, shaders, textures, sounds) uses only its
  palette's hex codes and its sizes: sprites 128 x 128 to 512 x 512 px by category, 256 pixels per world unit.
- You write every prompt for an image, sound or 3D tool, from `Docs/ArtStyle.md`: the subject, then the style block
  and the tech block word for word, and which reference image to attach. Save it under Prompts in ArtStyle.md with
  the style version before I use it. I paste it as it is.
- When I tell you what's wrong with a result, change one thing in the saved prompt and add a line to Prompt notes
  saying what fixed it. Don't write a whole new prompt.
- Every asset in the asset list says how it's made: generate (only what needs detail), code or pack. Before I
  generate anything, tell me how many generations the list needs.
- `ArtSource/` holds the originals from image and sound tools. It is committed and sits outside `Assets`, so Unity
  never imports it. Never edit, move or delete a file there.
- I copy the files I keep from `ArtSource/` into the folders below, under their names from the asset list, and set
  their import settings by hand in the Inspector, one folder at a time. When I ask, check the new files' import
  settings against this table and tell me what differs. Don't change import settings yourself.

  | Folder | Settings |
  |---|---|
  | `Assets/Art/Sprites/` | Sprite · 256 PPU · Bilinear · no compression |
  | `Assets/Art/UI/` | Sprite · Bilinear · borders for 9-slice |
  | `Assets/Audio/SFX/` | mono · Decompress On Load · PCM |
  | `Assets/Audio/Music/` | Streaming · Vorbis |
  | `Assets/Art/Backgrounds/` | Sprite · 256 PPU · Bilinear · no compression · retain source width |

- Scene and prefab changes go through Unity CLI commands, then `scene save`. Never edit `.unity` or `.prefab` files
  as text.
- After you set up assets in a scene, show me a capture of the Game view.
- Every new file in `Assets/Art`, `Assets/Audio` or `Assets/Models` gets a line in `Docs/AssetLog.md`. For a
  generated asset, copy the prompt and its style version from ArtStyle.md. Don't guess the tool, the prompt or the
  licence: write `[?]` and ask me.
- Don't add assets from a site, pack or tool I haven't named, and don't tell me a licence lets me ship unless I've
  shown you its terms.

### HA04 production checks

- See `Docs/ArtStyle.md` for per-category dimensions, UI, sound and generation limits. Before generation, the owner verifies ChatGPT Images free-plan eligibility, remaining allowance and publication terms, and disables training on prompts and uploads where available. Require owner acceptance of the Automaton before room images.
- Keep same-named originals in separate attempt folders under `ArtSource/`. Apply adjustments only to copies. Use verified Unity CLI syntax for scene saves. These rules grant no commit or push permission.
- Log each asset when added, including fonts, reused work and procedural outputs. Record tool and plan, exact versioned prompt or source, licence and credit, changes and date. Mirror all required wording in the log's credits section and the in-game credits built alongside UI.
- Record significant AI contributions in each session's Dev Log entry. The owner writes “How I verified it” covering scenes, imports and play. Follow the existing review and approval workflow.
