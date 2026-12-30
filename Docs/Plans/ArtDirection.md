# Feature 24 — Art Direction and Asset Production Foundation

- **Specification** — [ArtDirection](../Specs/ArtDirection.md)
- **Milestone** — HA04 · Generative Assets · Phase 1
- **Approval** — Approved on 2026-12-22
- [Owner-approved baseline](../Specs/ArtDirection.md#owner-approved-baseline) covers all eight creative decisions, five adjustments and production constraints.

## Task 1 — Establish the art direction and asset production rules

- **Outcome** — One documentation task on `docs/ha04-art-direction` for one eventual PR. Leave the playable game unchanged.
- **Dependencies** — PR #15 merged into synchronized main, clean starting tree, approved session plan with all five adjustments, HA04 assignment and Lesson 10 kit.
- **Scope** — This plan, linked specification, `Docs/ArtStyle.md`, `Docs/AssetLog.md` and root `CLAUDE.md` through existing AGENTS delegation.

### Acceptance criteria and verification checks

| Criterion | Action | Expected result |
|---|---|---|
| 1 · Direction and scale | Compare six sections with owner decisions, camera sizes, player scales and UI canvases. | All eight decisions covered, 0.75 × 0.9 player and 1280 × 720 reference retained. |
| 2 · Coverage and budget | Audit inventory against assignment and compare each prompt body with both literal blocks. | Whole route covered, five matching prompts, 5 + 7 = 12 outputs. |
| 3 · Production controls | Compare guide, log and instructions with all three kit templates. | No fabricated provenance, explicit owner gates, import and credits rules present. |
| 4 · Scope | Inspect Git status including untracked files, review diff and run `git diff --check`. | Only listed documents changed, no whitespace errors or workflow regressions. |

Hand off for independent review. Unity compilation, Play Mode and asset production are outside this documentation task.

## Task 2 — Generated Artwork and Procedural Asset Preparation

- **Milestone** — HA04 · Generative Assets · Phase 2
- **Approval** — Approved on 2026-12-22 for retrospective documentation of the [Phase 2 specification](../Specs/ArtDirection.md#phase-2--generated-artwork-and-procedural-asset-preparation) and this task. The formal record was created after implementation in response to the independent review. The Phase 1 approval above applies only to Task 1.
- **Outcome** — Preserve five originals and prepare six reproducible, owner-accepted production copies outside Unity. The playable game remains unchanged.
- **Dependencies** — Task 1 merged through PR #16 at `4847bfc`. The owner approved the Automaton anchor before background generation and approved Approach B for the four backgrounds.
- **Scope** — Branch `ha04/phase-2-automaton-anchor`. Five PNGs in `ArtSource/<subject>_Attempt01/`, two PNGs and `prepare.py` in `ArtProduction/Automaton/`, four PNGs and `prepare.py` in `ArtProduction/Backgrounds/`, `Docs/ArtStyle.md`, `Docs/AssetLog.md` and the retrospective additions to this plan and specification. Temporary comparisons stay outside the repository.
- **Exclusions** — No Unity imports, gameplay or camera changes, procedural gameplay scenery, UI, credits implementation, audio or actual gameplay tests.

### Task 2 verification

The numbers and names below correspond to the [Phase 2 acceptance criteria](../Specs/ArtDirection.md#phase-2-acceptance-criteria). Run commands from the repository root.

| Criterion | Check | Expected result |
|---|---|---|
| 1 · Originals and budget | Compare SHA-256 values with the asset log and the five prompt blocks with `4847bfc:Docs/ArtStyle.md`. Reconcile attempts with the budget. | Five matching originals, five unchanged prompts, five consumed and seven reserved. |
| 2 · Production copies | Run `python ArtProduction/Automaton/prepare.py` and `python ArtProduction/Backgrounds/prepare.py` without options. Check dimensions against the specification. | Both exit 0 in memory-only verification mode. Two sprite variants and four native-size backgrounds match their accepted files exactly. |
| 3 · Static readability | Review [static comparisons and measurements](../ArtStyle.md#background-production-copies) against criterion 3 and owner feedback. | Both time states separate from the scenery, all four aspect ratios are covered and all six derivatives have owner visual acceptance. Unity verification remains deferred. |
| 4 · Provenance and rights | Trace all eleven files through [AssetLog](../AssetLog.md), including the reviewed terms and proposed UI credit. | Each file has a traceable source, hash and processing history. Rights remain qualified and AI involvement is disclosed. |
| 5 · Review closure | Inspect tracked and untracked changes against the scope above, run `git diff --check` and independently recheck the retrospective record. | No unrelated changes, whitespace errors or unresolved mandatory findings. |

### Independent review follow-up

The initial review returned CONDITIONAL PASS because Phase 2 lacked a formal specification and numbered task. This record and the corrected Automaton size guidance await targeted independent recheck. The original review evidence remains applicable to unchanged files.

**Deferred recommendation.** Atomic background rebuild writes remain optional. An interrupted explicit `--write` run could leave incomplete copies. The originals are separate, verification is read-only and all four derivatives are reproducible. Revisit atomic replacement if rebuilds become routine.

## Task 3 — Environment and Procedural Assets

- **Milestone** — HA04 · Generative Assets · Phase 3
- **Specification** — [Feature 24, Phase 3](../Specs/ArtDirection.md#phase-3--environment-and-procedural-assets)
- **Original approval** — Approved on 2026-12-23 by the owner for the consolidated Phase 3 specification and Task 3 plan, including all eight mandatory acceptance criteria and both design decisions with their safeguards.
- **Approval** — Approved on 2026-12-25 for the amended specification and Task 3 plan
- **Outcome** — One playable four-room visual pass on one dedicated branch and PR. Preserve Tasks 1–2 and their approvals.
- **Dependencies** — PR #17 merged at `a15f069`, targeted recheck PASS per Dev Log, six accepted derivatives and owner availability for Inspector and play checks. Unity 6000.3.28f1, Pipeline 1.0.1 and URP 17.3.0 with Renderer2D. Renew owner approval if either approved section changes.

### Owner import checklist after approval

1. In the Project window create missing folders. Copy from `ArtProduction/Automaton/` into `Assets/Art/Sprites/` as `Amber.png` and `Frozen.png`. Keep both names to distinguish the two approved variants of inventory item 1. Do not import the original or processing scripts.
2. Multi-select the two textures. In Inspector choose Texture Type **Sprite (2D and UI)**, Sprite Mode **Single**, Pixels Per Unit **256**, Mesh Type **Full Rect**, Pivot **Center**, sRGB on, Alpha Source **Input Texture Alpha**, Alpha Is Transparency on, Generate Mip Maps off, Wrap **Clamp**, Filter **Bilinear**. In Default set Max Size **256**, Compression **None**, no Standalone override. Click **Apply** and confirm 256 × 256 with transparent margins.
3. Separately copy `Awakening.png`, `Crossing.png`, `Trap.png` and `LastTick.png` from `ArtProduction/Backgrounds/` into `Assets/Art/Backgrounds/`. Select all four, repeat the settings with Alpha Source **None**, Alpha Is Transparency off and Max Size **2048**. Keep NPOT scaling **None** if exposed. Apply. Confirm 1672 × 941 for the first two and 1671 × 941 for the others.
4. Owner corrects any discrepancies. Agent compares imported files against the accepted hashes and inspects settings read-only on request. Record actual results and show the owner Game view captures after integration.

### Decision 1 — Cached runtime C# sprites

Owner approved Approach A on 2026-12-23. Six imports plus shared runtime sprites reduce production overhead, enable efficient reuse and dynamic variation, and follow HA04’s “generate few, multiply with code” principle. The owner accepts gameplay-only dressing with no standard edit-time Scene view preview.

At step 4, generate once per required configuration during room setup. Use deterministic room, slot and tile seeds to select variants. Share identical results, avoid all per-frame sprite and texture generation, and destroy owned sprites and textures on room teardown. Preserve imported references, gameplay components, physics and collider dimensions. Treat items 6–27 as logical IDs in ArtStyle and AssetLog. Log each logical output as it is added, including generator path, configuration, size and seed rule.

### Decision 2 — Persistent silhouettes with state accents

Owner approved Approach A on 2026-12-23 for consistent gameplay readability, restrained cinematic feedback and alignment with ArtStyle v1. In steps 4–5 keep ivory (#E6DFCA) blade teeth, platform edges and door bands separate from the amber (#E8B86D) to frozen blue (#80B8C9) accent tint. Keep decorative machinery subdued without interactive markings. Preserve gameplay behaviour, including frozen blade lethality and door solidity.

### Crossing camera prototype before Step 4

**Approved on 2026-12-25** by the owner for The Crossing only. The 2.37% overview character remained too small after filtering trials. Closer fixed framing cuts off the route. Timebox Approach B to 15 minutes on the current branch. Preserve both earlier decisions and all eight criteria. For criteria 2 and 5 compare this camera with the prototype specification and all other scene settings with baseline.

1. Check course coverage and character imports. Add a reusable bounded horizontal follower and retain the world-anchored overview background. Wire only The Crossing through Unity CLI.
2. Check coverage at four aspects. At native 1080p and 720p test boarding, both rides, transfer, jumps, landing and destination. Capture spawn, A, B and exit approach. Check freeze, resumption, pause, death, R, compilation and Console.
3. Stop at significant issues or the time limit and report gaps. Await owner gameplay review before retention or expansion. No hybrid transitions or Step 4.

**Prototype acceptance · 2026-12-25.** The owner personally tested and accepted The Crossing's character size, camera movement, shuttle visibility, jumping, background stability and gradual discovery. Keep its saved configuration unchanged.

### Camera adoption amendment

**Owner acceptance · 2026-12-25.** The owner personally tested and accepted the adopted cameras in all four gameplay rooms. Camera development is frozen. Preserve these settings during foreground integration.

**Foreground acceptance · 2026-12-27.** The owner personally reviewed and accepted The Awakening’s Step 4 procedural environment assets as the visual reference for Task 3.

**Time feedback acceptance · 2026-12-27.** The owner personally reviewed and accepted the Step 5 time-state feedback in The Awakening for reuse in the remaining rooms.

**Step 6 owner acceptance · 2026-12-27.** The owner personally reviewed and accepted the corrected shuttles and rotating blade bars and the complete visual treatment in all four gameplay rooms. Fitting one square design to unequal spans had distorted the details. The accepted generator uses proportional sprite rectangles and repeats panels and teeth to keep hubs circular, preserve ivory markings and match the existing collision envelopes. Gameplay, camera and puzzle settings remain unchanged.

**Approved on 2026-12-25** by the owner for both [specification amendment](../Specs/ArtDirection.md#camera-adoption-amendment) and this plan. Same Feature 24 Task 3 branch and PR. After dated approval, use 30 minutes of HA04 contingency before Step 4, separate from the original 120-minute target. The remaining contingency balance is unverified. Preserve all eight checks and both earlier design decisions.

1. **Baseline · 3 min.** Verify branch, approved documents, Unity connection, clean Editor state and existing task changes. Snapshot all four current scenes and Console counts. Check the existing follower, Player references and RoomArtwork overview field. Keep The Crossing as the accepted reference.
2. **Wire · 6 min.** Through verified Unity CLI commands apply the spec table to the existing cameras and Room Artwork in Assets/Scenes/TheAwakening.unity, TheTrap.unity and TheLastTick.unity only. Save each with `unity command scene save`, reopen and inspect values. Expect no script, prefab, artwork, package or settings changes. Check compilation and Console after each room.
3. **Traverse · 12 min.** Use normal gameplay inputs in Play Mode at native 1920 × 1080. Capture spawn, decision points and destinations. Record results against criteria 2–5 and 8 using the checks below. Repeat the most constrained boarding and hazard views at 1280 × 720.
4. **Coverage and regression · 9 min.** Check all three rooms at 4:3, 16:10, 16:9 and 21:9 at both ends and during traversal. Recheck The Crossing as part of the existing 16-view matrix. Restore Game view settings. Run Edit Mode tests, compare scenes and Console, and report actual evidence for owner review. Retain the later full-route, standalone, provenance and independent review gates.

| Check | Action and expected evidence |
|---|---|
| Awakening | Wait for the near dock, board, ride through reversal, dismount and enter the exit. Verify the blade and dock at spawn, deck visible before X 5.25 inbound, landing and exit visible before dismount. Miss a jump to verify pit reload. |
| Trap | Observe both full blade sweeps from their wait marks. Freeze each near horizontal, pass and exit. Separately touch a frozen blade and confirm death and fresh spawn framing. Check midpoint behaviour at 21:9. |
| Last Tick | Board at X 3–4.5, ride, jump at X 14–15, land and clear the blade. Verify a frozen closed door blocks passage, then wait for clearance, freeze it open, cross and reach completion. Check the ending and replay. |
| All three | Walk, reverse, jump and land. Verify smooth X tracking at zero multiplier, unchanged Y/Z, idle grace and ramp, and passive carry in both shuttle rooms. Esc holds the camera and machinery, resume continues smoothly, R and death restore the spawn view without a sweep from the old centre. |
| Coverage | At each aspect record camera bounds, background world centre and Game view evidence. Expect no exposed borders, background drift or clipped decision cues. Check 0.9-unit visible height within one screen pixel of 7.03%. Compare gameplay components, colliders, transforms and input to the pre-amendment snapshot. |
| Diagnostics | Run `unity recompile` and check `unity command script recompile_status` plus Console. If the hook times out, record the timeout and verify directly before proceeding. Run `unity command test run --mode EditMode` against the 40-test baseline. Compare warnings to the prior test-only diagnostics. Require zero unexpected errors or warnings. Run `git diff --check`, distinguish existing Unity empty m_Name whitespace from new findings and report both. Never hand-edit YAML or change hooks, Git rules or test infrastructure. |

**Schedule risk.** Repeated timing windows, aspect changes, Editor reloads and Pipeline timeouts may exceed 30 minutes. Report elapsed time, remaining checks and contingency needs at the limit. Leave incomplete checks open and stop for owner review instead of expanding scope.

### Numbered implementation sequence · 120 active minutes

These are checkpoints within Task 3. Keep the existing presentation usable until replacement references validate. Use the verified PowerShell C# workflow, recompile and inspect Console after each step. Use supported Unity CLI operations for scene changes and `unity command scene save` for the active room. Recheck available syntax before use. Never edit serialized files as text.

1. **Plan and baseline · 15 min.** Planning and approval complete. At implementation, branch from synchronized main carrying both approved documents and no unrelated changes. Record starting camera, collider, transform, component and build settings. Protect unrelated dirty scenes.
2. **Owner imports · 10 min.** Follow the checklist above. Include Unity metadata. Log additions immediately in `Docs/AssetLog.md` and reconcile actual names and production sizes in `Docs/ArtStyle.md` without changing saved prompts.
3. **First room · 15 min.** Under `Assets/Scripts/Art/` separate room presentation, sprite construction and state feedback. In The Awakening bind camera, time, player, both variants, room background and existing renderer targets through local references. Verify aspect fit and parent compensation before reuse.
4. **Reusable foreground · 25 min.** Build the shared shapes and seeded variants. Dress Awakening first. Reuse track sections for dock/end marks and takeoff/dismount motifs for boarding zones. Fit visuals to existing renderers and children. Hide replaced renderers only after successful binding. Report missing references and retain a playable fallback.
5. **State feedback · 10 min.** Drive accents, eye, wash, pulse, dust and landing from existing observations. Reuse sprites, change tint and transforms only during play, and use scaled frame time for animation. Check freeze and passive carry in Awakening.
6. **Remaining rooms · 15 min.** Apply the same setup in `Assets/Scenes/TheCrossing.unity`, `TheTrap.unity` and `TheLastTick.unity` using the spec matrix. Bind duplicate Bar names by parent. Check each save and reopen. No PauseMenu prefab, MainMenu, gameplay script or project settings edits.
7. **Verification and review · 30 min.** Run the checks below, including a Windows standalone run. Share captures, reconcile provenance and record results for independent review and owner verification. Follow the separate Dev Log workflow. Owner writes “How I verified it”.

### Task 3 verification

| Phase 3 criterion | Unity procedure and expected evidence |
|---|---|
| 1 · Import integrity | Compare SHA-256 with the eleven records and six source copies. Inspect both folders after Apply, including native dimensions, alpha and platform overrides. Record all six results. |
| 2 · Fit and readability | In Play Mode change Game view to 960 × 720, 1152 × 720, 1280 × 720 and 1680 × 720 per room. Record 16 results, compare camera values to baseline and share Game view captures at 4:3 and 16:9 plus both states on A and B. Check the rear bridge, lift, press and core against live routes. Restore the starting view. |
| 3 · World coverage | Compare saved hierarchies and Physics 2D collider outlines in Play Mode at both deck limits, horizontal and vertical blades and open/closed door. Check the full cue matrix against Game view with gizmos off. Compare gameplay fields and transforms to baseline. |
| 4 · Variation and response | Compare two adjacent sections before/after R. Watch controller Inspector while walking into a wall, jumping, landing, waiting, riding and interrupting acceleration. Pause during motion. Check the spec table, pulse count and unchanged dust positions while frozen. Inspect texture counts across repeated holds and reloads for growth. |
| 5 · Playable route | Recompile and run all existing Edit Mode suites in Test Runner (resumption, door, completion, restart). Record counts and Console. Start from MainMenu, ride Awakening, transfer A→B, wait and pass both Trap bars, then ride, pass blade and door and finish Last Tick. Test Esc/resume, R, pit restart, deliberate contact with a frozen blade, blocked door, ending replay and return to menu. Expect unchanged resets and progression. |
| 6 · Traceability | Reconcile imports and items 6–27 with one row per asset, tool/plan, exact v1 prompt link and original→derivative chain or C# source and seed recipe, changes, date, licence and credit. Preserve qualified rights and AI attribution. Flag unknowns with `[?]` for owner resolution. Check status, diff and `git diff --check`. Attach actual evidence to review. |
| 7 · Runtime delivery | In Play Mode inspect shared references and Profiler allocations after setup. Expect no generator calls during steady play or state changes. Compare generated sprite and texture counts after three settled reloads of the same room. Expect no growth. Launch the final Windows standalone from MainMenu, visit all four rooms, freeze/resume and restart. Compare captures at the same resolution and tile locations with Play Mode. Record build ID, captures and Player log findings. Repeat on the final deliverable if the tested build is replaced. |
| 8 · State readability | In each room wait for full speed, move to freeze, then stop and watch the ramp. Record paired live Game view captures and owner observations for Awakening’s deck and blade, both Crossing decks, both Trap blades and Last Tick’s deck, blade and door. Expect eight readable views, constant ivory markings and changing accents. Confirm frozen blade contact kills in Trap and a frozen closed door blocks passage in Last Tick. |

**Risks and contingency.** Thin marks at 720p, cropped focal points, stretched inherited scales, repeated binding work and Windows build time are the main risks. Simplify decorative density first. Keep the 120-minute target. If verification exceeds 30 minutes, report the overrun and use HA04 contingency time to complete all mandatory checks. Never waive a failed or missing check. Static previews establish composition only.

### Phase 3 verification record · 2026-12-27

Step 7 evidence, pending independent review. The owner accepted all four rooms including the proportional refinement. All eleven recorded hashes, six copies and live import settings matched. Items 6–27 are traced in AssetLog. All four scenes matched the refinement baseline. Sixteen native Game view spawn captures passed background coverage, with a minimum margin of 4.1 world units. The 6.4 camera amendment supersedes the historical 17 px estimate. At 720p the nominal body height is 50.625 px.

Step 6 input-driven traversals reached the ending at 720p and 1080p before the final proportion correction. Final-art probes verified alignment, palette masks, cache reuse and cleanup. Step 7 confirmed frozen Trap lethality by temporarily dropping the player from (2, 5) onto Blade A in Play Mode. Death fired at zero angular velocity and the room reloaded. This was a controlled contact test. The full final-art input traversal and replay remain unverified. A temporary camera lookup probe raised repeated exceptions in eval.cs. Corrected coverage checks completed. Compilation passed, 40/40 Edit Mode tests passed, with 13 expected validation warnings and no current Console errors.

Windows release build_f99fb7e691ee succeeded with no build errors or warnings. Builds/Phase3Final/BetweenTicks.exe launched and Start Game entered The Awakening. Automated keyboard taps did not establish movement, freeze or restart. Standalone progression, ending, replay and repeated-load resource stability remain open. Player.log reported Direct3D diagnostics. Review the post-build URP, volume and project settings diffs separately. Twelve inherited blank m_Name fields still fail git diff --check. No direct YAML edits. Local evidence is in Logs/Phase3Final, Logs/Dressed, Logs/Feedback and Logs/Proportions. These ignored files are local to the verification workspace.

Checkpoint status by criterion number is 1 PASS, 2 PARTIAL, 3 PASS, 4 PASS using combined evidence, 5 PARTIAL, 6 PARTIAL, 7 PARTIAL and 8 PARTIAL. No independent approval or task closure is recorded.

### Phase 3 verification update · 2026-12-27

This record supersedes the checkpoint above without changing the approved criteria. The owner personally accepted all four cameras, procedural art, time feedback and corrected platform and blade proportions. The owner also passed all 18 Windows checklist items, including transfers, frozen danger, door obstruction and clearance, pause, restart, completion, menu return and repeated play without observed rendering or performance problems.

The earlier implementation-session review completed a post-refinement Input System traversal through all four rooms, ending, menu return and replay. Its findings and runtime measurements provide technical evidence. Independent approval remains subject to a fresh-session review. All 40 Edit Mode tests passed. Across three settled Awakening restarts the reviewer measured 155 renderers, 22 generated sprites and 22 textures at 17,056,080 bytes, with shared references, repeatable layout and zero generated sprites or textures after Play Mode.

H1 resolved. The Bloom override, shader prefilters, runtime settings references and preload/batching changes matched the review. Only those four settings files were restored and verified byte-for-byte against a15f069. Compilation and 40/40 tests passed again with 13 expected negative-test warnings and a clean final live Console. Twelve empty scene m_Name fields still trigger git diff --check. No YAML edits or safeguard changes. Future dimension validation remains deferred.

#### Correction evidence

Local ignored gallery and traces are in `Logs/ScopeCheck/index.html` and `The*-720-trace.txt`. Native 1280 × 720 Play Mode captures used temporary Input System key simulation. The Awakening was loaded separately for the focused ride. A first Trap attempt restarted after the first blade. The retry completed. The Crossing deck A repeat is in TheCrossing-720-Repeattrace.txt. Existing coverage and controlled frozen Trap contact remain in `Logs/Phase3Final/Coverage.html` and `Impact.txt`.

| Room | Flowing / frozen frame suffixes | Observation |
|---|---|---|
| Awakening | Carry / Hold, Resume | Ivory edge and overhead teeth persist. Blue accents return to amber on passive carry. |
| Crossing | RepeatCarryA / RepeatHoldA, CarryB / HoldB | Both grounded rides show deck edges and route marks at 720p. The first HoldA trace sampled the eye early. Repeattrace confirms Amber, Frozen and Amber again while grounded at speeds 1, 0 and 1. |
| Trap | FlowA / FrozenA, FlowB / FrozenB | Both bars retain ivory teeth over the route while their hubs change colour. |
| Last Tick | Carry / Hold, BladeFlow / BladeFrozen, Open / Blocked | The lowered frozen door stops the player at x 28.36. The raised band leaves a visible gap and Clear records x 29.06. |

The owner-tested release `build_f99fb7e691ee` was relaunched without rebuilding. `Standalone.png` and `TheAwakening-720-Spawn.png` match exactly in RGB at three starting-bank and support rectangles (left, top, width, height) of (90,409,410,45), (110,510,50,180) and (25,230,45,155). Moving machinery differs in phase.

Crossing freeze and resumption retained 25 sprites and 25 textures. Measured bytes rose from 18,289,108 to 18,289,828 and stayed there on repetition. `Profiler.txt` and `ProfilerRepeat.txt` contain aggregate Editor allocation samples, which cannot isolate generator allocations. Zero generated sprites and textures remained after exit. See `EditMode.tsv` for regression results.

`Comparison.log`, the original build log and owner Player.log show a D3D12 info queue query failure and CPU timestamp fallback. ComputeBuffer disposal also appears in the older Player-prev.log. The 65,536-byte shutdown warning reproduced even on the short launch. No exact baseline player was established for comparison. Its cause and standalone GPU cleanup remain unverified.

#### Independent fresh-session review · 2026-12-27

**CONDITIONAL PASS.** Seven of eight criteria passed (1–5, 7 and 8). Criterion 6 remains conditional solely on accurate documentation of the earlier review. Final independent approval awaits reviewer confirmation of this correction.

The independent reviewer confirmed successful compilation, 40/40 passing Edit Mode tests and resolution of all unauthorized settings changes. The reviewer reproduced the exact RGB match between the Editor and Windows standalone captures in all three static regions.

On the initial Crossing load and each of three reloads, the reviewer measured 25 generated sprites, 25 generated textures and 18,238,008 bytes of generated texture memory. Zero generated sprites and textures remained after Play Mode teardown.

The reviewer classified the standalone graphics diagnostics as non-blocking. Ownership of the 65,536-byte D3D12 resource remains unresolved.

The reviewer found that the 72 expected Unity-generated whitespace findings do not block integration. The 12 scene findings are joined by 12 in folder metadata and 48 in texture metadata when untracked files are included.

## Task 4 — UI, HUD and Credits

- **Specification** — [Feature 24, Phase 4](../Specs/ArtDirection.md#phase-4--ui-hud-and-credits)
- **Milestone** — HA04 · Generative Assets · Phase 4
- **Approval** — Approved on 2026-12-28 by the owner for both documents, eight criteria, inventory, font sources, distribution safeguards, scope and 60 active minutes. Typography, left-aligned Main Menu and environmental clock decisions retain approval on 2026-12-27.
- **Outcome** — One playable task, branch and PR. Preserve all earlier approvals, verification history and Phase 3 assets. Each step leaves the existing playable route available.
- **Dependencies** — PR #18 merged at 9adee6497dc735b72190ff3856c191d12b39b5e0 including 7405999, Session 72 independent PASS and owner verification, Unity 6000.3.28f1, Pipeline 1.0.1 and existing uGUI/Input System. Owner acquisition, Inspector checks and validation gate Step 2.

### Expected scope

- Append Docs/Specs/ArtDirection.md and Docs/Plans/ArtDirection.md. Leave ArtStyle v2 unchanged in Step 1. During production reconcile inventory mappings in Docs/ArtStyle.md without changing style version, update Docs/AssetLog.md as assets arrive and close with Docs/DevLog.md after verification.
- Under Assets/Scripts/UI/ expect ClockworkUISprites.cs for generation and ownership, ClockworkUIStyle.cs for shared presentation, CreditsController.cs for modal interaction and EnvironmentalClockHUD.cs for time display. Reuse MainMenuController.cs, PauseMenuController.cs and FinalEndingController.cs with minimal integration edits only if necessary.
- Assets/Scenes/MainMenu.unity, Assets/Scripts/UI/PauseMenu.prefab and Assets/Scenes/TheLastTick.unity own presentation. Only necessary scene-local HUD references may touch TheAwakening.unity, TheCrossing.unity and TheTrap.unity under Assets/Scenes/. Use verified Unity commands and Editor saves, never serialized text edits. Show Game view captures after setup.
- Include the three TTFs and two notices below with Unity-generated metadata for new assets and folders. Reuse Assets/Art/Backgrounds/LastTick.png unchanged. The ten procedural definitions require no exported PNGs.
- Target applicable deterministic tests under Assets/Tests/EditMode/ using the existing assembly structure. Use reproducible runtime probes where assembly changes would be disproportionate. Remove temporary fixtures before review and exclude them from builds. No changes outside the specification boundaries.

### Pinned font inputs and owner import checklist

| Source | Exact destination |
|---|---|
| [Cinzel Regular](https://raw.githubusercontent.com/NDISCOVER/Cinzel/dd598495b0fb2ad84270d5cc75d642d2f1e8eabf/fonts/ttf/Cinzel-Regular.ttf) | Assets/Art/UI/Fonts/Cinzel-Regular.ttf |
| [Source Sans 3 Regular](https://raw.githubusercontent.com/adobe-fonts/source-sans/3.052R/TTF/SourceSans3-Regular.ttf) | Assets/Art/UI/Fonts/SourceSans3-Regular.ttf |
| [Source Sans 3 Semibold](https://raw.githubusercontent.com/adobe-fonts/source-sans/3.052R/TTF/SourceSans3-Semibold.ttf) | Assets/Art/UI/Fonts/SourceSans3-Semibold.ttf |
| [Cinzel OFL.txt](https://raw.githubusercontent.com/NDISCOVER/Cinzel/dd598495b0fb2ad84270d5cc75d642d2f1e8eabf/OFL.txt) | Assets/StreamingAssets/Licenses/Cinzel-OFL.txt |
| [Adobe LICENSE.md](https://raw.githubusercontent.com/adobe-fonts/source-sans/3.052R/LICENSE.md) | Assets/StreamingAssets/Licenses/SourceSans3-OFL.txt |

1. Owner reviews both SIL OFL 1.1 texts before acquisition. Copy unmodified static faces and complete notices verbatim to the listed paths. Preserve Cinzel Project Authors (2020), Natanael Gama (2012) and reserved name Cinzel Decorative, plus Adobe (2010–2022), trademark and reserved name Source. Keep both full notices in the repository and accessible in the Windows distribution in addition to in-game attribution.
2. Owner selects the TTFs in Unity's Inspector, uses Dynamic character rendering with Include Font Data enabled for existing uGUI Text, applies settings and checks each face. No generated TMP assets or synthetic weights.
3. Codex independently checks source identity, hashes, physical faces, settings and complete notices before integration. Record inventory ID, actual source or generator, revision, tool and plan, date, changes, licence, credit and status for every procedural output, each physical font and LastTick reuse. Preserve v1 artwork prompt history. Verify packaged notices and embedded fonts in Step 6.

### Numbered implementation sequence

Use the verified PowerShell editing workflow for C#, recompile and inspect the Console after every meaningful change. Record observed results separately from the expected checks below.

1. **Planning, baseline and font preparation · 7 min · AC1, AC5, AC8.** From a clean checkout fetch, fast-forward main only, verify Phase 3 ancestry and create ha04/phase-4-ui-hud-credits at synchronized main. Stop on unexpected divergence or unrelated changes. Append both approved sections. Check Unity connectivity, compilation, Console and scoped diff. Stop at the manual acquisition gate until all five files and imports pass the checklist above. Expect an unchanged playable baseline and verified fonts before Step 2.
2. **Shared procedural UI and typography · 9 min · after 1 · AC1, AC2, AC8.** Build the ten definitions and shared typography in the UI scripts. Inspect sizes, Bilinear filtering, nine-slice borders, physical weights and glyphs. Confirm shared references, bounded caching and teardown. Log each output. Expect reusable styling with gameplay intact.
3. **Main Menu and Credits · 9 min · after 2 · AC2, AC3, AC5, AC6.** Integrate LastTick, gradient, title, column, focus accent and modal Credits in MainMenu. Compare disclosure and attribution. Cycle Credits and Back with pointer and keyboard, verify initial and restored focus, rapid activation protection, Start Game and Quit. Expect one load and no underlying interaction.
4. **Pause and completion · 7 min · after 2–3 · AC2, AC3, AC6, AC7.** Style the shared prefab and Last Tick panel. Pause in each room and check Escape, Resume, Restart Room and Main Menu. Complete, pause over the ending, return focus and replay with R. Expect valid completion detection, held machinery and no queued input leakage.
5. **Environmental HUD · 6 min · after 2 and 4 · AC2, AC4, AC6, AC7.** Bind the active UI root to local time, pause and completion state. Record angle, colour, multiplier and state during wall input, movement, jumping, grace, acceleration, interrupted acceleration, passive carry, pause, completion and reload. Compare angular change with elapsed simulation time scaled by published speed. Expect zero held advance, smooth resumption and no raycast interception.
6. **Runtime, regression and Windows verification · 10 min · after 1–5 · AC1–AC8.** Execute the matrix below. Deliver actual logs, captures, measurements, Windows results and a scoped implementation snapshot.
7. **Genuine independent review · 9 min · after 6 · AC1–AC8.** Use $review-task in a fresh independent session against the exact baseline and snapshot. Independently inspect ancestry, diff, provenance, licences and owner evidence. Test compilation, regressions, navigation, HUD accuracy, aspect coverage, gameplay, resources and standalone evidence. Record each criterion and overall verdict. Same-session technical assessment is supporting evidence only.
8. **Targeted corrections and closure · 3 min · after 7 · affected criteria.** Return findings to $implement-task. Recompile, repeat affected checks and obtain independent re-review of the corrected snapshot. Complete owner visual and Windows checks and reconcile provenance. Require all eight criteria and unconditional independent PASS. Renew explicit approval of both documents if approved requirements change.

### Step 6 verification matrix

| Criteria | Repeatable action and expected evidence |
|---|---|
| AC1, AC5 | Reconcile IDs 28–39, source hashes, three faces, two verbatim notices, LastTick reuse and in-game credit wording. Inspect accessible packaged licences and font rendering on Windows. |
| AC2, AC3, AC6 | Capture MainMenu, Credits, HUD, pause and completion at 1024 × 768, 1280 × 800, 1280 × 720, 1920 × 1080 and 1680 × 720. Cover all 16 room/aspect HUD combinations. Compare representative Editor and Windows captures. Check legibility, focus, engine visibility, margins and all controls without clipping. |
| AC3, AC4, AC7 | Run Editor and Windows through Credits, Back, Start Game, Awakening movement, jumping, freeze, carry, pause, resume and restart, Crossing transfers, Trap frozen hazard death and automatic restart, Last Tick blade, blocked door and clearance, completion, pause over ending, R replay, menu return, another run and Quit. Verify unchanged behaviour, held angles and fresh initialization. |
| AC7, AC8 | Compile, inspect Console and run resumption, moving door, completion and restart suites. Expect 40 existing passes plus applicable new tests. Record actual counts, skips, failures and expected warnings. Build and launch only the five existing production scenes in order. Check clean exit, diff, untracked files and build-generated settings against baseline. |
| AC8 | Measure settled Phase 4 sprites, textures and memory initially and across at least three reload/navigation cycles. Repeat Credits and pause cycles. Expect stable counts, no duplicate HUD or subscriptions and zero surviving owned generated resources after Editor teardown. Investigate new or increased diagnostics. Session 72's unattributed 65,536-byte D3D12 shutdown warning remains a limitation. Editor evidence cannot establish absolute standalone GPU cleanup. |

### Time and owner workflow

The 60 active minutes have cumulative targets of 7, 16, 25, 32, 38, 48, 57 and 60 minutes. Preserve the earlier measured AI planning execution of 2m 35s excluding subsequent prompts. Track later execution separately from actual evidence. Cut optional fades, decorative complexity, nonessential variations and unnecessary refactoring first. Prefer simple static panels where appropriate.

**Owner clarifications approved on 2026-12-28.** Report timebox overruns, preserve mandatory verification and mark incomplete checks as incomplete. The owner personally commits and manually merges. Codex may push the owner-approved commit to the task branch and create the PR only when separately authorized for those actions.

After independent PASS and owner verification, use $devlog to record significant AI contributions, decisions, corrections, measured time and limitations. The owner supplies “How I verified it” for imports, scenes and play. Present the complete diff and DevLog for explicit approval before the owner's commit. Prepare one PR using .github/pull_request_template.md from the actual diff, eight criteria, evidence, independent verdict, limitations and AI disclosure. Only the owner reviews and manually merges. No direct push to main, automatic merge or inferred authorization. Phase 5 remains separate.

## Task 5 — Audio

**Step 8 update · 2026-12-30.** Retain the original plan and approval below as history. The original 60-minute allocation and two approved 15-minute contingencies total **90m00s**. Owner-reported AI execution through final independent re-review was 85m02s, leaving 4m58s at that cutoff. Administrative closure and subsequent Git operations are excluded. The pre-correction cumulative total was 70m06s. The 6m20s same-session technical check was separate from the 4m42s independent FAIL (8/10, F01 under AC7 and consequent AC10 gap).

Conversion and provenance checks are complete. The lecturer's documentation condition is satisfied by [AssetLog ID 40](../AssetLog.md#phase-5--gameplay-music--step-2). The owner accepted all 21 assets, performed the manual imports and passed ten Editor and ten original Windows checks on December 29. Step 8 reproduced rejected Start Game confirmation across consecutive frames and replaced raw click confirmation with controller acceptance notifications. The owner passed all six corrected Windows checks on `build_5b9a0721a90c`. The 2m01s independent re-review on 2026-12-30 confirmed F01 resolved, 41/41 regression tests passed with no failures or skips, 13/13 focused runtime checks passed and **PASS for all ten criteria**. Task 5 is technically complete and accepted. No mandatory production corrections remain. Git publication and integration are pending.

- **Specification** — [Feature 24, Phase 5](../Specs/ArtDirection.md#phase-5--audio)
- **Milestone** — HA04 · Generative Assets · Phase 5 · Session 74
- **Approval** — Approved on 2026-12-29 by the owner for both documents, six decisions, eight initial gains, IDs 40–60, ten criteria, eight steps and the local conversion method subject to usage terms and validation. The owner approved provisional Lonely Echoes integration under CC BY 4.0 and the shorter 76.8-second loop. Lecturer confirmation was pending at approval.
- **Outcome** — One playable task, dedicated branch `ha04/phase-5-audio` and one PR. Preserve prior approvals, playable route and earlier verification history.
- **Dependencies** — PR #19 merged at `e7efa9f0cc2bd732a4f272ac8d3a7ad537f9f52b` including `5ef056debf8eae236687b82fc7eab049702fd62e`, Session 73 independent PASS and owner acceptance, synchronized clean base, Unity 6000.3.28f1, Pipeline 1.0.1, owner-provided soundtrack and availability for manual imports and listening.

### Expected scope

| Paths | Work |
|---|---|
| Docs/Specs/ArtDirection.md and Docs/Plans/ArtDirection.md | Append approved Phase 5 and Task 5 in Step 1 |
| Docs/ArtStyle.md, Docs/AssetLog.md and Docs/DevLog.md | Reconcile physical mappings, source and deviations during production, 21 records and attribution, Session 74 and subsequent session closure |
| ArtSource/Audio/ | Owner preserves untouched FLAC |
| ArtProduction/Audio/ | Offline conversion recipe, deterministic C# generator and accepted production outputs |
| Assets/Audio/Music/ and Assets/Audio/SFX/ | One OGG, 20 WAVs and Unity metadata |
| Assets/Scripts/Audio/ | Focused persistent and scene-local playback components |
| Assets/Scripts/Player/PlayerController.cs and Assets/Scripts/Environment/RoomRestart.cs | Minimal successful-jump and accepted-transition notifications only if needed |
| Assets/Scripts/UI/ and Assets/Scenes/ | Minimal UI integration, Credits and audio wiring in the five production scenes |
| Assets/StreamingAssets/Licenses/LonelyEchoes.txt | Distributed music notice |
| Assets/Tests/EditMode/ | Targeted deterministic tests where appropriate |

Use the verified PowerShell C# hook path. Check Unity status, help and supported commands before driving the Editor. Recompile and inspect the Console after each implementation increment. Use supported Unity Editor or Pipeline operations for scene wiring and saves. No direct Unity YAML edits. The owner handles copying and Inspector settings. Report discrepancies without changing those settings.

### Numbered implementation and owner checkpoints

1. **Approval and implementation preflight · 7 min · AC1, AC9.** Obtain approval of both documents and record all decisions, provisional status and approval date. Reconfirm remote main, PR #19 ancestry and clean status. Refresh cached Git information without rewriting ProjectSettings.asset. Verify identical content and investigate separately if the discrepancy persists. Synchronize main, create the authorized task branch and preserve both approved documents. Check workspace, stopped Play Mode, compilation and Console baseline. Expect only the approved documentation diff.
2. **Soundtrack preservation and licensing · 8 min · after 1 · AC1–AC3, AC10.** Owner copies the original FLAC to ArtSource/Audio/. Verify SHA-256 against the specification, listing, licence, attribution and provisional academic status. Check converter use terms before encoding. Preserve the recipe below, produce TimeEngine.ogg outside Unity, validate decoded format, duration, signal integrity and loop seam. Record evidence. Owner auditions the loop, copies the accepted derivative and sets Streaming/Vorbis. Independently inspect settings. Expect one traceable imported soundtrack and no runtime dependency.
3. **Procedural WAV production · 10 min · after 2 · AC1, AC2, AC8.** Implement the deterministic offline C# generator for all 20 IDs. Check sample format, duration, non-silence, peak amplitude and loop boundaries. Regenerate and compare hashes. Record parameters and provenance per output. Owner auditions representative sounds and both jingles, copies the accepted files and sets mono, Decompress On Load and PCM. Verify all 20 imports. Expect exactly 20 reproducible WAVs.
4. **Audio integration · 12 min · after 3 · AC3–AC7.** Implement the six increments below. Keep every increment compilable and the route playable. Inspect Game View captures after scene setup. Expect all 21 triggers connected without gameplay or presentation regression.
5. **Mixing, Credits and owner acceptance · 8 min · after 4 · AC1, AC7, AC8, AC10.** Apply all eight initial gains from Decision 6. Stress overlapping machinery, footsteps, time changes and critical events. Check combined output for clipping. Reconcile 21 AssetLog entries, the music notice and MainMenu Credits while preserving artwork and font disclosures. Inspect legibility, focus and navigation at representative 4:3, 16:9 and ultrawide resolutions. Record requested tuning and owner acceptance against the listening checks below.
6. **Runtime and Windows verification · 7 min · after 5 · AC1–AC10.** Execute the checks below, record actual evidence and distinguish normal traversal from controlled probes. Obtain owner Editor and standalone listening acceptance and personal verification notes.
7. **Genuine independent review · 6 min · after 6 · AC1–AC10.** Use $review-task in a fresh independent session against the exact snapshot. Inspect ancestry, complete diff, all inventory, reproducibility, conversion, hashes, licence, credits and provisional academic status. Independently check compilation, regressions, ownership, cleanup, synchronization, mechanism motion, player, gameplay and UI triggers, Windows evidence, owner listening and preservation of prior work. Record each criterion and overall verdict. Require evidence for all ten technical criteria. A technical PASS cannot establish lecturer approval.
8. **Corrections and closure · 2 min · after 7 · AC1–AC10.** Return failures to $implement-task, repeat affected checks and genuine independent review. Resolve blocked checks and require PASS before closure. Reconcile final inventory, hashes, credits and evidence. Use $devlog for Session 74 and subsequent sessions. Record significant AI contributions, owner decisions, corrections, measured time and limitations. The owner writes “How I verified it” for imports, scenes and play. Present the complete diff and DevLog for owner review. The owner controls commit approval and manual merge. Prepare one PR separately after commit using the repository template and actual evidence. No inferred commit, push or merge permission.

### Step 2 · Approved local conversion

Use existing Python 3.13 with standard-library ctypes and local libsndfile 1.2.2 at `C:\Program Files\Epic Games\UE_5.8\Engine\Binaries\ThirdParty\libsndfile\Win64\libsndfile-1.dll`. Library SHA-256 is `3B84C05DAD55EF53DF93D871AF64E12BF26E5A9EF6C38E77359B17AD885BA833`. The read-only probe opened the FLAC and confirmed format support. At planning time, successful encoding and bundled-library usage terms were unverified. Step 2 recorded both checks in AssetLog.

Preserve a small offline script in ArtProduction/Audio/. Decode the original and encode OGG/Vorbis at initial quality 0.70, retaining 48 kHz stereo and the full source duration without normalization, trimming, fades or resampling. Record tool version, library hash, parameters and accepted derivative SHA-256. Check decoded duration, channels, signal, boundary and listening quality. OGG container metadata can vary between encodes, so reproduce the recipe and verify decoded output separately. Keep the library outside Unity and the repository. Do not redistribute it or install dependencies without approval.

### Step 4 · Integration increments

| Increment | Expected result |
|---|---|
| 4.1 | Persistent music and transition ownership survives scene changes without duplicates or leaked references |
| 4.2 | Music follows Decision 3, including pause, retry, ending, replay and menu return |
| 4.3 | Player notifications and playback distinguish accepted jumps, actual footsteps and landings |
| 4.4 | Machinery, ticking, ambience and time cues follow Decision 4, including local stops |
| 4.5 | Death, loss, retry, progression and ending follow priorities without delaying loads |
| 4.6 | UI navigation, confirmation and pause feedback respect focus, input and teardown |

### Steps 5–6 · Acceptance and verification

Apply [AC1–AC10](../Specs/ArtDirection.md#phase-5--audio) individually. Save actual results, unexpected diagnostics and incomplete checks.

| Criteria | Setup and expected evidence |
|---|---|
| AC1, AC2 | Reconcile 21 files with provenance, source and derivative hashes, reproducible WAVs, durations, formats and Inspector settings. |
| AC3, AC6 | Trace source counts, cue counts and playback position through freeze, progression, death, ordinary retries, pause, final completion, replay and menu return. Confirm loss replacement and unchanged loading timing. |
| AC4, AC5 | Compare active walking with passive carry, blocked movement, accepted and rejected jumps, spawn and landing. Sample multiplier, gain and pitch across zero, grace, ramp, interrupted ramp and full speed. Require zero affected gain at zero and active values within 0.001. Check actual shuttle, blade and door velocity, dwell and obstruction. |
| AC7, AC8 | Exercise keyboard and pointer selection, Credits/Back, Pause, Escape and Resume. Confirm no duplicate feedback or automatic selection ticks. Verify eight gains, captured stress peaks and continuity. Record subjective acceptance separately. |
| AC9 | Verify current compilation and no new unexplained errors or warnings. Run all 40 existing Edit Mode tests and require 40 passes. Where appropriate use $write-feature-tests for focused deterministic synthesis, gain or transition tests without unrelated restructuring. Report additional counts separately. |
| AC9, AC10 | Complete normal traversal, lifecycle stress and Windows checks below. Compare packaged credits to the log and require genuine independent PASS. |

**Normal route.** MainMenu → Credits → Back → Start Game → The Awakening → The Crossing → The Trap → The Last Tick → Game Complete → Replay → MainMenu. Include successful jumps, landings, grounded movement, passive carry, frozen blade death, pit death, automatic retry, R restart, pause, resume, pause-menu restart, door movement, dwell, obstruction and intermediate progression. Record controlled runtime probes separately.

**Lifecycle.** Run ten room reloads, five gameplay-to-menu cycles, repeated pause/resume, repeated deaths before loss finishes, direct room startup and Play Mode exit/re-entry. Compare equivalent settled scenes. Expect stable source counts, one persistent controller, one listener, no stale subscriptions and clean teardown.

**Windows.** Build a dedicated Phase 5 Windows player with zero build errors. Record build identifier, executable SHA-256, logs and owner results. Verify the five-scene route, music decoding and looping, freeze/resume, pause and restart continuity, death and completion, UI, Credits, packaged notices, repeated transitions and shutdown diagnostics. Track the existing D3D12 shutdown warning separately.

**Owner listening in Editor and Windows.** Confirm piano clarity without masking, distinct freeze and restrained resume, clear player feedback during freeze, mechanical loops without intrusive repetition, door silence during dwell and obstruction, distinct Death/Restart/Lose, appropriate win and lose jingles, subtle menu and pause cues and no objectionable soundtrack or environmental seams. Instrumented verification cannot replace listening acceptance.

### Timebox, risks and fallback

Retain **60 active minutes** with cumulative targets of 7, 15, 25, 37, 45, 52, 58 and 60 minutes. Session 74 measured AI execution before the Step 1 request was 6m 26s. Account for actual planning and implementation time without inventing durations. Report overruns. Protect inventory, licensing, provenance, tests, listening, Windows evidence and independent review. Cut optional polish first.

**At approval, no additional contingency was authorized.** The Step 8 update above records subsequent authorizations. Potential extra time is 5 minutes for conversion and procedural corrections, 8 for cross-scene playback, 5 for mixing and owner adjustments, 7 for runtime and Windows verification and 5 for review and corrections, totaling 30 minutes. Obtain separate approval before using additional time.

The original risk list covered pending lecturer confirmation and the specification’s replacement procedure, converter permission and validation, cached Git status, immediate reload truncation, duplicate ownership, clipping, loop seams, subjective quality, prior D3D12 diagnostics and schedule pressure. Preserve technical and academic status separately.

## Task 6 — Final Asset Reconciliation and Submission Verification

- **Specification** — [Combined Phase 6 and Phase 7](../Specs/ArtDirection.md#phase-6-and-phase-7--final-asset-reconciliation-and-submission-verification)
- **Milestone** — HA04 · Generative Assets
- **Approval** — Approved on 2026-12-30 for both documents, including owner acceptance of the Phase 6 reconciliation. Approved on 2026-12-30 for the AC7 and P3 amendment to both documents. The owner chose independent preparation for the explanation required before submission.
- **Branch** — `ha04/final-verification` for one PR.
- **Dependencies** — Tasks 1–5 merged and accepted, Phase 6 audit complete.
- **Outcome** — Verify the finished game and prepare submission while preserving the accepted playable production tree. Combining the audit closeout and final checks avoids a redundant audit and review cycle.
- **Expected change scope** — Append Task 6 to both ArtDirection documents and later Session 75 to [DevLog](../DevLog.md). No production changes or gameplay fixtures. Use only temporary ignored comparison material.

### Execution and evidence

Estimates are planning references. Each step depends on the preceding one unless stated otherwise.

1. **A — Establish the approved baseline (3–5 min).** After explicit owner approval, check status and remote main, fast-forward local main only, compare the specification commit and tree, and inspect intervening changes. Stop on invalidated evidence or unresolved decisions. Create the branch from verified main and record both approved additions and date. Finish AC1 with clean initial status, matching IDs, branch ancestry, merged PRs and scoped diff.
2. **B — Prepare consolidated owner verification (3–5 min).** After A, confirm the connected Editor project, import and compile state, Console baseline and starting scene. Prepare the five-image comparison, Inspector paths, Credits reference and single checklist below. Owner receives the checklist. Finish when AC3–AC7 can be checked without generation or production changes.
3. **C — Complete owner verification (20–30 min).** After B, the owner verifies gameplay and Credits in one integrated run and completes the artwork and Inspector checks. Verify access to the provenance sources below. Record observations separately from historical results. Finish when AC3–AC7 pass. Stop and report mandatory failures with reproduction evidence.
4. **D — Reconcile final homework compliance (4–6 min).** After C, map the assignment and templates to the accepted audit, AssetLog and new owner results. Confirm unchanged production scope and classify remaining limitations and publication actions. Record the owner’s confirmed observations and deferred topics from the specification amendment. Keep P3 explanation readiness unverified until the owner confirms it. No educational assessment is required for technical closure. Finish AC2 and prepare AC8 handoff with checklist, actual diff, historical regression and build references.
5. **E — Genuine independent review (5–10 min).** After D, owner initiates or authorizes a separate conversation using `$review-task`. Supply the approved baseline, documents, diff, checklist and owner evidence including observations held only in chat. Assess AC1–AC8 and available AC9 evidence, reusing applicable verification. Review technical Credits and source access under AC7 and verify that the separate pre-submission obligation remains explicit under P3. Owner reviews the verdict. Resolve only confirmed mandatory deficiencies through approved correction and independent re-review. FAIL or BLOCKED prevents progression. Finish AC8 on independent PASS.
6. **F — Documentation and normal publication workflow (7–12 min).** After E passes, obtain owner-authored or explicitly confirmed personal verification. Use `$devlog` for Session 75 covering the audit, combined task rationale, planning, implementation, verification, review, corrections and limitations. Measured AI execution before Step A was 3m05s (audit 2m46s plus planning 19s). The owner reported a cumulative 6m50s before the AC7 amendment, including the earlier 3m05s. Add only subsequent measured work. Check the append and final diff with the owner for AC9. Obtain separate specific commit approval. Record commit and publication evidence, prepare one PR from `.github/pull_request_template.md` and leave review and manual merge to the owner. Finish P1 on confirmed merge.
7. **G — Verify final repository and submission readiness (2–4 min).** After owner merge, verify the remote merge ID, published documents, production scope, clean local status, pushed work and visibility. Report P2 and provide [the repository link](https://github.com/Saeed-Tarabeh/BetweenTicks). Report personal explanation readiness separately from P2. Before submission, obtain owner confirmation of the ability to explain the style guide, asset plan and origins of every asset. The owner adds the lecturer if private and submits before Lesson 12. Track actual submission separately and leave P3 pending until both confirmations are recorded.

### Owner verification checks for Step C

Record PASS with observations, FAIL with location, expected and actual results, or UNVERIFIED with reason. Keep the Console history available throughout play.

| Criterion | Setup and owner action | Expected evidence |
|---|---|---|
| AC3–AC4 | Start in MainMenu after compilation and imports finish. Record Console baseline. Open Credits, return and start normally. | Finished screens, functional navigation and no errors. |
| AC3–AC4 | Play Awakening, Crossing, Trap and Last Tick in order. Observe jumping, moving platforms, idle carry, freeze, resumption, blades, door, death/retry, pause/resume and final controls. | Normal uninterrupted progression including ordinary retries. Working HUD, artwork, music and event feedback. No unintended placeholders. Record final Console counts and any warnings. |
| AC5 | Compare Automaton alongside Awakening, Crossing, Trap and LastTick originals and relate them to production copies. | Coherent silhouettes, palette, perspective, lighting and mood. Readable production artwork. |
| AC6 | Inspect the five files below without changing settings. | Record actual values for each. All five match. |
| AC7 | During the menu visit compare Credits with AssetLog and use Back. Check [ArtStyle and inventory](../ArtStyle.md), [AssetLog and licences](../AssetLog.md), [environment](../../Assets/Scripts/Art/ClockworkSprites.cs), [UI](../../Assets/Scripts/UI/ClockworkUISprites.cs) and [audio](../../ArtProduction/Audio/ClockworkAudio.cs) sources. | Required credits readable and complete, Back works and provenance sources are accessible. Record deferred understanding topics under P3. |

| Unity asset path | Expected Inspector settings |
|---|---|
| `Assets/Art/Sprites/Amber.png` | Sprite, Single, 256 PPU, Bilinear, no compression, Max Size 256 |
| `Assets/Art/Backgrounds/Awakening.png` | Sprite, Single, 256 PPU, Bilinear, no compression, Max Size 2048, source 1672 × 941 retained |
| `Assets/Art/UI/Fonts/Cinzel-Regular.ttf` | Dynamic, Include Font Data enabled, Rendering Mode OS Default |
| `Assets/Audio/SFX/Jump.wav` | Force To Mono enabled, Decompress On Load, PCM |
| `Assets/Audio/Music/TimeEngine.ogg` | Stereo retained, Force To Mono disabled, Streaming, Vorbis |

Reuse the accepted historical results while applicable. Do not repeat the audit, add tests without a concrete deficiency or rebuild Windows unless evidence is invalidated or a mandatory correction requires it.

### Task 6 progress · 2026-12-30

- **A–B complete.** Main fast-forwarded to `3373750`. The branch started clean at that commit. MainMenu, the original artwork comparison and the Inspector checklist were ready for the owner.
- **C–D complete.** Owner verification and reconciliation passed AC1–AC7 under the approved amendment. Historical regression and build evidence remains applicable to unchanged production files.
- **E complete.** Owner reported initial BLOCKED solely for missing clean-start evidence in the handoff (F01). The Step A report resolved F01 without changing the reviewed snapshot. Targeted independent re-review passed 8/8 with zero mandatory findings.
- **F in progress.** [Session 75](../DevLog.md#2026-12-30--session-75--ha04-final-asset-reconciliation-and-verification) records 9m10s cumulative AI execution through re-review. AC9 is eligible for closure after owner diff review. P1 awaits specific commit approval, commit, publication, one PR and manual owner merge.
- **G pending.** P2 requires post-merge verification of remote main, scope, clean status and accessibility. P3 requires owner explanation readiness before submission and separate confirmation of actual submission.

### Step G follow-up · 2026-12-30

**P3 personal explanation readiness: PASS (owner-confirmed).** The [Session 75 confirmation](../DevLog.md#2026-12-30--session-75--ha04-final-asset-reconciliation-and-verification) supersedes earlier readiness checkpoints. No independent educational assessment occurred. Actual assignment submission remains pending. Keep P3 open until the owner confirms submission.
