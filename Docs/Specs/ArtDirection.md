# Feature 24 — Art Direction and Asset Production Foundation

## Goal

Give the complete HA04 route a consistent visual and sound direction. Phase 1 defines production rules only. The owner approved this scope and the five adjustments on 2026-12-22.

## Owner-approved baseline

This amendment records the owner's decisions, adjustments and production constraints approved on 2026-12-22. It introduces no new requirements.

### Eight creative decisions

1. **Visual style:** Hybrid atmospheric silhouettes and painterly industrial environments. Dark readable foregrounds, textured mechanical backgrounds, atmospheric depth and selective lighting. Mood: nostalgic, mysterious, melancholic.
2. **Colour palette:**
   - #151719 — silhouettes
   - #303536 — dark steel
   - #665043 — aged metal
   - #A67549 — rust
   - #E8B86D — active machinery and warm lighting
   - #E6DFCA — highlights and readable text
   - #80B8C9 — frozen time

   Warm amber represents flowing time; cold blue represents frozen time.
3. **Protagonist:** Hybrid Forgotten Automaton and Living Shadow. A small minimalist mechanical creature with a recognizable dark silhouette, aged metal shell, simple proportions and a glowing feature that changes from amber to blue during time freeze. Use the protagonist as the generated anchor. Exact appearance requires owner approval.
4. **World identity:** The Time Engine, an abandoned monumental clockwork-industrial machine.
   - The Awakening: dormant maintenance chamber.
   - The Crossing: mechanical transportation shaft.
   - The Trap: hazardous processing chamber.
   - The Last Tick: central engine chamber.

   Reuse environmental assets and differentiate rooms through backgrounds, composition and lighting. Preserve existing gameplay geometry.
5. **Time-freeze effects:** Warm-to-cold cinematic transition, subtle highlights on affected mechanisms, brief activation pulse, suspended ambient particles and protagonist glow change. Implement the simplest effective versions. No literal ice, snow, excessive bloom or disruptive camera shake.
6. **UI:** Cinematic minimalism with subtle clockwork motifs. Elegant serif title, readable sans-serif interface text, amber selection accents, translucent pause overlay and a small clock-inspired time-state HUD. Preserve existing functionality and code-generate functional UI assets.
7. **Audio:** Melancholic piano with subtle mechanical rhythm and ambient textures. Use one properly licensed gameplay music track across all rooms. Affected machinery and ticking fall silent during time freeze while player sounds remain audible. Code-generate required sound effects and win/lose jingles. Advanced adaptive music is optional.
8. **Technical art:** Mixed-resolution pipeline.
   - Character source: 1024 × 1024 px.
   - Gameplay character: 256–512 px.
   - Structural tiles: 256 × 256 px.
   - Mechanical props: 256–512 px.
   - Backgrounds: 2048–4096 px wide.
   - Initially proposed UI reference: 1920 × 1080, superseded by adjustment 1 below.
   - UI icons: 128–256 px.
   - Bilinear filtering.
   - Provisional 256 PPU.

   Validate specifications against existing gameplay dimensions, camera coverage and course requirements.

### Five approved adjustments

1. Retain the existing 1280 × 720 UI reference resolution.
2. Combine Phase 1 documentation into one cohesive task, branch and PR.
3. Target five accepted generated images with a maximum planned budget of twelve outputs: five initial generations and seven reserved corrections.
4. Include seeded structural variations alongside palette swaps and procedural motion/effects.
5. Use ChatGPT Images, subject to free-plan eligibility, generation allowance and publication licence verification.

### Approved production constraints

- Total production budget: 12 hours.
- Target mandatory completion within 10 hours.
- Protect two hours for contingency.
- Feature freeze at hour eight.
- Implement credits alongside UI.
- Record provenance continuously.
- Preserve existing gameplay.
- Avoid unnecessary tooling and architectural changes.
- No asset generation before relevant approvals and eligibility checks.

## Feature behavior

[ArtStyle](../ArtStyle.md) governs the Forgotten Automaton, the Time Engine, its four rooms and connecting corridors, menus and ending. [AssetLog](../AssetLog.md) records actual assets as they arrive. Keep the fixed cameras, colliders, controls, scene flow and 1280 × 720 UI reference.

The production budget is 12 hours. Freeze features at hour 8, target completion by hour 10 and reserve hours 10–12 for contingency. Mandatory work includes replacing every visible placeholder, all five planned subjects, three code variation categories, functional UI including credits, gameplay music, complete SFX and jingles, provenance, review and verification. Menu music, adaptive scoring and additional polish are optional. Add assets only for mandatory gaps. No general tooling or architectural redesign.

## Acceptance criteria

1. **Direction and scale.** Six versioned sections cover all eight decisions. Check room framing, player footprint and small-scale readability against all four saved scenes.
2. **Coverage and budget.** Every planned item has a filename, folder, size or duration, method and tool. Five Generate rows match five saved prompts with identical blocks. Seven corrections remain within twelve outputs.
3. **Production controls.** Empty six-column log, credit section, source preservation, import rules, owner checks and correction process agree with Lesson 10. Generation awaits owner verification and backgrounds await anchor approval.
4. **Scope.** Only the five specified documents change. Preserve root delegation, workflow, hooks, gameplay and historical records.

## Edge cases and later verification

- When carried without input, grounded idle still allows the grace period and smooth ramp. Moving against a wall or becoming airborne freezes machinery immediately. Read the shared multiplier without affecting fixed-step order, player physics or lethal collisions.
- Check the smallest player view in The Crossing. If details disappear, simplify the art while retaining geometry. If quota runs out, pause generation for an owner-approved eligible alternative and record any switch.
- Before submission, play MainMenu through The Last Tick and back in the Editor. Check keyboard and pointer navigation, pause, death, restart, replay, credits, frozen hazards and carry. Expect no placeholders or Console errors. Compare captures at 4:3 and 16:9 with the anchor, spot-check imports, reconcile all assets and credits, and confirm a clean pushed repository.

## Phase 2 — Generated Artwork and Procedural Asset Preparation

**Retrospective record, 2026-12-22.** The owner approved recording this specification and [Task 2](../Plans/ArtDirection.md#task-2--generated-artwork-and-procedural-asset-preparation) after implementation and the initial independent review. The owner made the production decisions during the work. The formal Phase 2 specification and numbered plan did not exist before implementation. Phase 1 retains its original scope and approval.

### Objective and scope

Prepare the Forgotten Automaton and four room backgrounds for later integration. Preserve the generated originals and produce readable copies outside Unity using the approved style v1 palette. The owner accepted the delivered resolutions below, including the deviations from the saved requests.

| Original | Requested px | Accepted px | Approved production treatment |
|---|---|---|---|
| Automaton.png | 1024 × 1024 | 1254 × 1254 | Two transparent 256 × 256 copies with strengthened edge lighting and an isolated amber or frozen-blue eye |
| Awakening.png | 2048 × 1152 | 1672 × 941 | Soften the rear walkways and decorative floor |
| Crossing.png | 2048 × 1152 | 1672 × 941 | Subdue the decorative lift and separate both shuttle routes from the scenery |
| Trap.png | 2048 × 1152 | 1671 × 941 | Reduce press contrast and amber warning-stripe prominence |
| LastTick.png | 2048 × 1152 | 1671 × 941 | Reduce contrast along the route while preserving the luminous core |

The owner approved Approach B, localized contrast and brightness adjustments with feathered masks. This keeps the backgrounds at native resolution and protects focal details outside the route. The owner visually accepted both Automaton variants and all four corrected backgrounds.

### Phase 2 acceptance criteria

1. **Originals and budget.** Preserve all five ChatGPT Images originals byte-for-byte and all five saved v1 prompts unchanged. Five of the twelve planned outputs were consumed. Seven remain reserved for corrections. Actual account allowance is unknown.
2. **Production copies.** Two scripts reproduce all six accepted PNGs byte-for-byte from their original sources. Preserve the Automaton silhouette across time states and the native background dimensions.
3. **Static readability.** Compare both time states at 1280 × 720 with the saved layouts and cameras. Check the 17 px character on both Crossing shuttles, decorative versus interactive surfaces, hazards and focal lighting. Verify centered coverage at 4:3, 16:10, 16:9 and 21:9. Record owner visual acceptance separately from in-engine testing.
4. **Provenance and rights.** Maintain eleven [asset records](../AssetLog.md) with source or versioned prompt, tool, date, dimensions, processing, hashes, licence basis and credit. Record lecturer approval of Plus usage and training opt-out as owner-reported. Publication remains subject to applicable terms, policies, law and third-party rights. Disclose AI generation, Codex assistance and human direction transparently.
5. **Review closure.** Independent review must confirm the approved scope and leave no mandatory findings unresolved.

### Phase 2 exclusions

Unity imports, gameplay and camera changes, procedural gameplay scenery, UI, credits implementation, audio and actual gameplay testing belong to later work. Static previews establish composition only.

## Phase 3 — Environment and Procedural Assets

**Owner approval — Approved on 2026-12-23** for the consolidated Phase 3 specification and Feature 24 [Task 3](../Plans/ArtDirection.md#task-3--environment-and-procedural-assets), including all eight mandatory acceptance criteria and both design decisions with their safeguards. Target 120 active minutes. If verification exceeds 30 minutes, report the overrun and use HA04 contingency time to complete every mandatory check.

Replace visible world placeholders in the four playable rooms with the six accepted copies and reusable v1 machinery. Retain the handcrafted puzzles and every existing gameplay cue. Phase 3 supersedes prototype colours only for world presentation.

### Crossing camera prototype

**Approved on 2026-12-25** by the owner for a 15-minute Approach B prototype in The Crossing only. The fixed overview puts the 0.9-unit character at 2.37% of screen height. Filtering did not resolve the scale problem, and a closer fixed view loses spawn and destination. Test one horizontal player-follow camera at size 6.4 (7.03%), fixed Y 0.75 and Z −10, with modest rightward lead and viewport edges bounded by the room. Follow actual player position during freeze and carry. Pause holds the view and reload starts at spawn. Keep the background centred on the original overview in world space.

This exception applies only to the fixed framing rules below and the camera comparison in criteria 2 and 5 for this prototype. Preserve all eight criteria, both prior decisions and safeguards, all gameplay and other cameras. No hybrid states. Retention and wider adoption await owner review.

**Prototype accepted on 2026-12-25.** The owner personally played The Crossing and accepted the character size, camera movement, shuttle visibility, jumps, background stability and gradual room discovery. Retain that configuration. This acceptance covers The Crossing alone.

### Camera adoption amendment

**Owner acceptance · 2026-12-25.** The owner personally tested and accepted the adopted cameras in all four gameplay rooms. Camera development is frozen. Preserve these settings during foreground integration.

**Foreground acceptance · 2026-12-27.** The owner personally reviewed and accepted The Awakening’s Step 4 procedural environment assets as the visual reference for Task 3.

**Time feedback acceptance · 2026-12-27.** The owner personally reviewed and accepted the Step 5 time-state feedback in The Awakening for reuse in the remaining rooms.

**Step 6 owner acceptance · 2026-12-27.** The owner personally reviewed and accepted the corrected shuttles and rotating blade bars and the complete visual treatment in all four gameplay rooms. Fitting one square design to unequal spans had distorted the details. The accepted generator uses proportional sprite rectangles and repeats panels and teeth to keep hubs circular, preserve ivory markings and match the existing collision envelopes. Gameplay, camera and puzzle settings remain unchanged.

**Approved on 2026-12-25** by the owner for all three configurations, verification and 30 minutes of HA04 contingency · [Task 3 amendment](../Plans/ArtDirection.md#camera-adoption-amendment). Extend the accepted follow behaviour to the three rooms below. The original overview sizes preserve the background compositions. The gameplay view uses size 6.4 throughout for a consistent 0.9 / 12.8 = 7.03% character height (about 51 px at 720p and 76 px at 1080p).

| Existing camera | Viewport edges X in world units | Fixed Y | Background centre XY / RoomArtwork.overviewSize |
|---|---|---:|---|
| The Awakening · Inspection Camera | −9.5 to 27.5 | 0.75 | (9, 0.75) / 14 |
| The Trap · Main Camera | −7 to 21 | 2 | (7, 2) / 10.5 |
| The Last Tick · Main Camera | −7 to 37 | 1 | (15, 1) / 17 |

Reuse one HorizontalRoomCamera per existing camera targeting the local Player transform. Keep Z −10, zero rotation and 0.12 s response. Use the accepted +3-unit rightward lead in The Trap and The Last Tick. Use +3.6 in The Awakening so a centred rider at the early X 13.5 dismount sees the full exit through X 25.3 even at 4:3 (estimated right edge 25.45 allowing 0.18 units of carry lag). The lead favours the next landing without flipping when the player backs up. The limits lie 0.5 units outside each outer wall. Clamp the centre by the viewport half-width (6.4 × aspect). At 21:9 The Trap's 29.87-unit view exceeds its 28-unit span, so the existing midpoint fallback holds X = 7. Keep Room Artwork independent of the camera and refit only for aspect changes.

This amendment replaces only fixed framing and simultaneous whole-room visibility requirements in the earlier room specifications and Phase 3 criteria 2, 3 and 5. The room table below remains the authored overview baseline. Preserve all eight criteria, applying visibility to the relevant approach, decision and traversal. No change to gameplay, artwork, import settings, time control, fixed-step order, physics, colliders or puzzle timing. No hybrid mode, extra camera, packages or transitions.

- **The Awakening.** At 4:3 spawn the horizontal span is approximately −9.5 to 7.57. Keep the full elevated blade sweep (X 4.79–7.21, top Y 6.21) and near dock visible. The distant shuttle and exit may begin offscreen. Waiting must reveal the approaching deck before its boarding window. Show the far dock, landing bank and exit by dismount.
- **The Trap.** Show the first blade from spawn. At X −0.25 and 7.75 show the respective full sweep around X 2 and 10, its floor clearance and safe onward route. Reveal the next wait mark before it is needed and the exit beyond the second blade.
- **The Last Tick.** From takeoff show the incoming shuttle and boarding zone. Reveal dismount and the landing bank before jumping. Show the full blade at X 23 from the X 20.75 mark. From X 28 show the moving door at X 29, pocket up to Y 5, clearance and final doorway at X 34.

Snap to the bounded spawn view on load. Follow actual X during airborne freeze and passive carry independently of environmental speed. Hold during pause and resume without a jump. Never follow a fall vertically. Death and R restore the authored room and a fresh camera target.

### Room coverage

| Room and background | Fixed camera XY / size | Required foreground and cues |
|---|---|---|
| The Awakening · Awakening | Inspection Camera (9, 0.75) / 14 | Banks, shuttle, near/far dock marks, high Blade Visual |
| The Crossing · Crossing | Main Camera (15.5, 0.75) / 19 | Banks, unequal A/B decks, two tracks, four endpoints and takeoff |
| The Trap · Trap | Main Camera (7, 2) / 10.5 | Continuous corridor floor, both rotating Bars and their two wait marks |
| The Last Tick · LastTick | Main Camera (15, 1) / 17 | Banks, track, takeoff, boarding and dismount, Shuttle Sprite, Bar, Moving Door Sprite, pocket and both wait marks |

Include both walls and the exit in every room and muted arrivals in rooms 2–4. Preserve all marker positions, spans and trigger roles. Fit the rotating **bar** through its centre, including the lethal hub, to the 2.4 × 0.25 unit Awakening rectangle or 3.6 × 0.25 elsewhere. Keep tooth detail inside that footprint and leave the open sweep clear. Match the final door's 0.5 × 1.5 body throughout travel. Never scale a gameplay transform.

### Character and framing

The existing Player uses a tinted sprite on a scaled root with no Animator. Replace its visible rectangle with a centred visual child, using the same foot registration for Amber and Frozen. Compensate for parent scale (0.75, 0.9). Fit the 139 × 240 visible pixels uniformly to 0.9 units tall (about 0.52 wide) inside the unchanged box. Mirror only the art on effective input and retain facing at idle. Use a small foot-anchored landing squash once per airborne-to-grounded transition, excluding initial placement.

Centre each native background on the fixed camera XY. For orthographic size S, aspect A and image W × H pixels, set uniform world scale to `max(2*S*A*256/W, 2*S*256/H)` at 256 PPU. Refit the artwork on aspect changes. Allow symmetric side or vertical crop, never stretching, bars, camera changes or gameplay reflow.

### Decision 1 — Cached runtime C# sprites

The owner approved Approach A on 2026-12-23. Generating few assets and multiplying them with code reduces production overhead, supports dynamic variations and lets repeated objects share artwork. The owner accepts that finished dressing appears during gameplay only. The standard edit-time Scene view retains the authoring layout.

Generate each required sprite and texture configuration once per room load. Cache by logical asset and pixel-changing configuration, including the deterministic structural variant. Identical configurations share references. Apply time colours through renderer tint. Never generate sprites or textures per frame. On teardown clear the cache and destroy only its owned sprites and textures, leaving imported assets intact. Preserve every gameplay component, physics setting and collider dimension.

### Shared presentation

Use [ArtStyle v1](../ArtStyle.md) items 6–27 at 256 PPU. Reuse C# rectangles, lines, circles and cutouts for 256² structural tiles, 512² mechanisms and 128² cues/effects. Repeat or clip steel sections to the authored span, preserving deck lips and end caps. A fixed room seed (1–4 in route order), stable object slot and tile index select interior rivet spacing and rust patches. Keep the rim constant. Never consume gameplay randomness.

Use existing Default sorting, Sprite-Lit-Default and each room's intensity-1 Global Light 2D. Suggested orders run from background (−30), dim recessed pipes, static round gears, lamps and dust (−20), tracks, arrivals and pocket (−10), terrain (0), route marks and bright exit arch (5), moving hardware (10), to player (20). Keep tint behind cues. Use charcoal and aged metal for scenery. Avoid apparent footholds in gaps. Keep exit bright and arrival muted regardless of time.

### Decision 2 — Persistent silhouettes with state accents

The owner approved Approach A on 2026-12-23 for consistent gameplay readability and restrained cinematic feedback aligned with ArtStyle v1. Keep blade teeth, platform edges and door bands ivory (#E6DFCA) through both states and the entire ramp. Only affected mechanical accents transition between amber (#E8B86D) and frozen blue (#80B8C9). Keep decorative gears and pipes subdued and free of interactive edge markings. Frozen blades remain visibly lethal and closed doors visibly solid. Preserve every collision and timing rule.

Read the room's `EnvironmentalTimeController.SpeedMultiplier` and `State` after simulation in LateUpdate. There is no freeze event. Derive the pulse from a positive-to-zero transition during live play. Keep all gameplay scripts and the fixed order (death → completion → control/grounding → time → machinery → passengers) untouched.

| Situation | Visible result |
|---|---|
| Spawn, reload or grace | Blue at zero, dust stationary, no startup pulse. Reset visual history on reload. |
| Input even against a wall, jump or fall | Frozen eye, blue mechanism accents and faint cool wash by the next rendered frame. One brief pulse on entry. No repeats while held. Player physics and lethal contact continue. |
| Grounded idle including passive carry | After 0.06 s grace, fade blue accents to amber and advance dust with the existing 0.50 s smooth ramp. Switch to Amber at the midpoint. Interrupted ramp returns immediately to blue. |
| Pause, death or completion | Hold animation during pause. Suppress spurious pulses and landings on disable, death or completion. Leave overlays and restart paths alone. |

### Phase 3 acceptance criteria

1. **Import integrity.** Six byte-identical copies with the [Inspector settings](../Plans/ArtDirection.md#owner-import-checklist-after-approval), all eleven prior hashes intact.
2. **Fit and readability.** All 16 room/aspect combinations covered at 4:3, 16:10, 16:9 and 21:9. No exposed borders or clipped route cues. Both states readable on both Crossing decks at 1280 × 720 (roughly 17 px tall). Feet register within one screen pixel of the grounded box base.
3. **World coverage.** Every listed cue visible, zero visible prototype rectangles in play. Four shuttles, four blade bars and one moving door align to their collision envelopes within one screen pixel at 720p. No decorative colliders or competing hazard shapes.
4. **Variation and response.** At least two distinct tile interiors repeat identically after R. Amber #E8B86D at full speed, blue #80B8C9 at zero, visible intermediate highlights, one entry pulse, suspended dust and one squash per landing. No repeated texture creation per frame.
5. **Playable route.** All four puzzles, carry, frozen danger, pause/resume, automatic and manual reload, progression and final replay still work. No altered gameplay, camera or build settings, failed existing tests or unexpected Console messages.
6. **Traceability.** Every import and reused source is traceable. Each logical procedural asset has its own AssetLog row identifying its C# generator, configuration and applicable seed rule. Independent review PASS and owner play evidence are required for closure.
7. **Runtime delivery.** Verify all four dressed rooms in Unity Play Mode and the final Windows standalone build. Matching configurations share one generated instance per room lifetime. No per-frame generation, accumulating generated resources after reload, missing visuals or differences in seeded layouts between runs.
8. **State readability.** During actual gameplay, verify both flowing and frozen views in every room (eight observations). All applicable ivory cues remain distinct from decoration and legible through the transition. Frozen hazards still read as lethal and the closed door as solid.

**Excluded** — Additional AI artwork, edits to ArtSource or ArtProduction, procedural level design, packages, custom shaders, gameplay changes, UI/HUD, credits implementation, music and SFX.

### Phase 3 verification record · 2026-12-27

Step 7 evidence, pending independent review. The owner accepted all four rooms including the proportional refinement. All eleven recorded hashes, six copies and live import settings matched. Items 6–27 are traced in AssetLog. All four scenes matched the refinement baseline. Sixteen native Game view spawn captures passed background coverage, with a minimum margin of 4.1 world units. The 6.4 camera amendment supersedes the historical 17 px estimate. At 720p the nominal body height is 50.625 px.

Step 6 input-driven traversals reached the ending at 720p and 1080p before the final proportion correction. Final-art probes verified alignment, palette masks, cache reuse and cleanup. Step 7 confirmed frozen Trap lethality by temporarily dropping the player from (2, 5) onto Blade A in Play Mode. Death fired at zero angular velocity and the room reloaded. This was a controlled contact test. The full final-art input traversal and replay remain unverified. A temporary camera lookup probe raised repeated exceptions in eval.cs. Corrected coverage checks completed. Compilation passed, 40/40 Edit Mode tests passed, with 13 expected validation warnings and no current Console errors.

Windows release build_f99fb7e691ee succeeded with no build errors or warnings. Builds/Phase3Final/BetweenTicks.exe launched and Start Game entered The Awakening. Automated keyboard taps did not establish movement, freeze or restart. Standalone progression, ending, replay and repeated-load resource stability remain open. Player.log reported Direct3D diagnostics. Review the post-build URP, volume and project settings diffs separately. Twelve inherited blank m_Name fields still fail git diff --check. No direct YAML edits. Local evidence is in Logs/Phase3Final, Logs/Dressed, Logs/Feedback and Logs/Proportions. These ignored files are local to the verification workspace.

Checkpoint status by criterion number is 1 PASS, 2 PARTIAL, 3 PASS, 4 PASS using combined evidence, 5 PARTIAL, 6 PARTIAL, 7 PARTIAL and 8 PARTIAL. No independent approval or task closure is recorded.

### Phase 3 verification update · 2026-12-27

This record supersedes the checkpoint above without changing the approved criteria. The owner personally accepted all four cameras, procedural art, time feedback and corrected platform and blade proportions. The owner also passed all 18 Windows checklist items, including transfers, frozen danger, door obstruction and clearance, pause, restart, completion, menu return and repeated play without observed rendering or performance problems.

The earlier implementation-session review completed a post-refinement Input System traversal through all four rooms, ending, menu return and replay. Its findings and runtime measurements provide technical evidence. Independent approval remains subject to a fresh-session review. All 40 Edit Mode tests passed. Across three settled Awakening restarts the reviewer measured 155 renderers, 22 generated sprites and 22 textures at 17,056,080 bytes, with shared references, repeatable layout and zero generated sprites or textures after Play Mode.

H1 resolved. The Bloom override, shader prefilters, runtime settings references and preload/batching changes matched the review. Only those four settings files were restored and verified byte-for-byte against a15f069. Compilation and 40/40 tests passed again with 13 expected negative-test warnings and a clean final live Console. Twelve empty scene m_Name fields still trigger git diff --check. No YAML edits or safeguard changes. Future dimension validation remains deferred.

The [correction evidence](../Plans/ArtDirection.md#correction-evidence) includes final flowing and frozen observations in every room, both Crossing decks at 720p and matched Editor and Windows spawn tiles. Standalone shutdown still reports a 65,536-byte D3D12 resource of unknown origin. Editor cleanup and owner observations cannot establish complete GPU cleanup.

#### Independent fresh-session review · 2026-12-27

**CONDITIONAL PASS.** Seven of eight criteria passed (1–5, 7 and 8). Criterion 6 remains conditional solely on accurate documentation of the earlier review. Final independent approval awaits reviewer confirmation of this correction.

The independent reviewer confirmed successful compilation, 40/40 passing Edit Mode tests and resolution of all unauthorized settings changes. The reviewer reproduced the exact RGB match between the Editor and Windows standalone captures in all three static regions.

On the initial Crossing load and each of three reloads, the reviewer measured 25 generated sprites, 25 generated textures and 18,238,008 bytes of generated texture memory. Zero generated sprites and textures remained after Play Mode teardown.

The reviewer classified the standalone graphics diagnostics as non-blocking. Ownership of the 65,536-byte D3D12 resource remains unresolved.

The reviewer found that the 72 expected Unity-generated whitespace findings do not block integration. The 12 scene findings are joined by 12 in folder metadata and 48 in texture metadata when untracked files are included.

## Phase 4 — UI, HUD and Credits

- **Milestone** — HA04 · Generative Assets · Feature 24, Task 4
- **Approval** — Approved on 2026-12-28 by the owner together with the [Task 4 plan](../Plans/ArtDirection.md#task-4--ui-hud-and-credits), all eight criteria, inventory, sources, distribution safeguards, file scope and 60-minute timebox.
- **Creative approval** — Typography, Main Menu composition and environmental clock approved on 2026-12-27. The inherited ArtStyle v2 direction and accepted Phase 3 presentation remain in force.

### Goal and visual language

Replace placeholder UI with a cinematic interface that keeps the Time Engine visible, makes actions and environmental motion easy to read and credits the actual contributors. Preserve existing uGUI, Screen Space Overlay, Scale With Screen Size at 1280 × 720, width/height match 0.5, one EventSystem per scene and the project's InputSystemUIInputModule actions for pointing, clicking, navigating and submitting.

Use ArtStyle v2 ink #151719 for gradients, steel #303536 for panels, aged metal #665043 and rust #A67549 sparingly, ivory #E6DFCA for readable text and highlights, amber #E8B86D for selection and flowing time, and blue #80B8C9 exclusively for environmental freeze. Use transparency and state interpolation. Keep ornament restrained so controls and machinery remain distinct.

### Decision 1 — Typography

Cinzel Regular gives the two-line uppercase title a monumental silhouette. Source Sans 3 Regular keeps interface copy and credits readable at gameplay resolutions. Source Sans 3 Semibold gives buttons and the completion heading hierarchy without elaborate ornament. Use the three unmodified static TTF faces directly with uGUI Text, without synthetic weights, conversion, subsetting or a new text package.

### Decision 2 — Main Menu and Credits

Replace the HA03 centered presentation in MainMenu with a left-aligned BETWEEN over TICKS and a vertical Start Game, Credits, Quit column. Use the accepted Assets/Art/Backgrounds/LastTick.png directly to connect the opening to the journey's destination. Cover the viewport uniformly and adjust framing to keep the illuminated engine clear. A restrained dark gradient supports the left column. A small amber clockwork accent identifies selection.

Start Game has initial focus. Preserve Up/Down, submit, pointer activation and MainMenuController's validated asynchronous Single load of The Awakening, duplicate activation guard and recovery on failure. Block Credits during loading. Quit stops Editor play or exits the Windows player. Escape retains its existing menu behaviour.

Open Credits within the same Canvas. Block underlying input, select Back and restore Credits focus on return. Match the shared typography and panels. Fit the current content without scrolling where possible and keep it extensible for later audio credits. Use verified authorship only. Copy this approved AssetLog disclosure verbatim.

> Automaton and environment artwork generated using OpenAI ChatGPT Images. AI-assisted asset processing and development using OpenAI Codex. Human-directed, reviewed and approved.

Name Cinzel and Source Sans 3, credit their verified authors, identify SIL Open Font License 1.1 and direct players to the accompanying full notices. Mirror wording in AssetLog. Do not credit future assets before acquisition.

### Inherited overlays

Keep room artwork visible behind dark translucent overlays for spatial context. Restyle the shared PauseMenu.prefab in all four rooms. Preserve Paused, Resume, Restart Room and Main Menu in order. PauseMenuController retains Escape toggling, Resume focus on every open, selection clearing, queued jump suppression, fresh jump and R requirements, transition guards and restoration of the captured time scale. Preserve sorting order 100 above completion.

In The Last Tick retain Game Complete, You escaped the city., Main Menu and Press R to replay. RoomCompletion must find the initially hidden panel's enabled Image with positive alpha and dimensions under an active root overlay Canvas. Keep its existing one-shot completion, held player and machines. FinalEndingController retains Main Menu focus, CanvasGroup blocking during pause and focus restoration on resume. R replays the room. RoomRestart owns dispatch, failure recovery and restart precedence. Preserve all intermediate exits.

### Decision 3 — Environmental clock

The clock reports machinery activity without implying a limited resource. Anchor a 44–48 px square approximately 24 px from the upper-left edges at 1280 × 720. Use a thin ivory face, four fixed hour marks, slender hand, central pivot and compact flow/freeze details within one assembly. Disable raycast targeting on all decorative graphics. Own the HUD on the active room UI root outside the inactive pause overlay.

| Authoritative condition | Visible result |
|---|---|
| Frozen or GracePeriod | Stationary blue at the retained angle, including wall input, jumping and falling |
| Accelerating | Interpolate blue to amber and scale angular speed by the current SpeedMultiplier. An interruption holds the current angle immediately. |
| FullSpeed | Continuous amber rotation at the presentation component's tunable full-speed rate |
| Pause | Hold appearance and angle. Resume without catching up elapsed pause time. |
| Completion | Hide, including during pause over completion |
| Room load or restart | Initialize fresh from the local controller, with no stale angle, state or references |

Read EnvironmentalTimeController.State and SpeedMultiplier. Accumulate only visual angle from simulation elapsed time times the full-speed rate and published multiplier, wrapping continuously. Resume from the held angle. Passive carry remains grounded idle. Do not duplicate grace or smoothstep calculations, add a gameplay timer, countdown, progress arc, depletion, cooldown or time-control input.

### Inventory and safeguards

| ID | Logical output | Production specification |
|---|---|---|
| 28 | MenuPanel | 256² nine-slice |
| 29 | PausePanel | 256² nine-slice |
| 30 | EndingPanel | 256² nine-slice |
| 31 | CreditsPanel | 256² nine-slice |
| 32 | Button | 256² nine-slice |
| 33 | Selection | 256² nine-slice |
| 34 | ClockFace | 128² |
| 35 | ClockHand | 128² |
| 36 | FlowIcon | 128² |
| 37 | FreezeIcon | 128² |
| 38 | TitleSerif | Cinzel-Regular.ttf |
| 39 | InterfaceSans | SourceSans3-Regular.ttf and SourceSans3-Semibold.ttf |

The ten PNG inventory names identify deterministic runtime C# graphics. Cache Bilinear textures and sprites within their owner lifetime, reuse them across controls and release them and subscriptions on teardown. Never regenerate per frame or per opening. Leave imported fonts, artwork and Phase 3 resources under their existing ownership. Record the mapping, three physical fonts, two notices and LastTick reuse per the plan.

### Acceptance criteria

1. **AC1 · Inventory and provenance.** Reconcile all 12 IDs, ten functional graphics, three verified static TTFs, two complete upstream notices and documented LastTick reuse. Zero undocumented assets or new image generations.
2. **AC2 · Visual quality.** Owner accepts Game view and Windows captures of menu, credits, pause, completion and HUD with approved hierarchy, palette and typography. No placeholders, missing glyphs, stretched artwork or obscured engine.
3. **AC3 · Navigation and interaction.** Activate every applicable control by keyboard and pointer. Verify initial and restored focus, Quit in both environments, one EventSystem per scene, no click-through, duplicate loads or leaked gameplay input.
4. **AC4 · HUD accuracy.** Measure size and margins at reference resolution. Compare all four states to published values, including proportional restoration, zero angular movement during holds, retained angle, pause, completion and fresh reload. Verify zero input interception.
5. **AC5 · Credits and licensing.** Compare disclosure verbatim with AssetLog and attribution with acquired fonts. Confirm both full notices are accessible in the Windows distribution and repeated Credits/Back cycles restore focus.
6. **AC6 · Aspect ratios.** Check all five presentations at 4:3, 16:10, 16:9 and 21:9, including all 16 room/aspect HUD combinations. No clipping, stretching, unintended overlap, exposed borders or obscured essential cues.
7. **AC7 · Gameplay preservation.** Complete the route in Editor and Windows with movement, jumps, environmental hold and resumption, passive carry, transfers, frozen hazards, door safety, death, restart, pause, progression, completion, replay and menu return intact. No unauthorized camera or gameplay changes.
8. **AC8 · Technical verification.** Successful Unity compilation and Windows build, no new unexpected Console diagnostics, all 40 existing Edit Mode cases and applicable new tests passing, stable resources across repeated cycles, teardown evidence, scoped diff, owner checks and genuine independent PASS.

### Boundaries

Observe the existing fixed-step order of death, completion, player control and grounding, environmental time, platform and blade motion, then passenger transportation. Preserve independent player physics, active frozen hazard collision and retained machinery progress. No changes to accepted cameras, environment art, geometry, puzzles, gameplay, input bindings, build list, packages or renderer. No new gameplay systems, persistent UI manager, artwork generation, audio, general framework or edits to ArtSource or ArtProduction.

## Phase 5 — Audio

**Status update · 2026-12-30.** The original approval and uncertainty below are historical. The lecturer permitted Lonely Echoes by Tsorthan Grove under CC BY 4.0 subject to AssetLog documentation. [ID 40](../AssetLog.md#phase-5--gameplay-music--step-2) satisfies the condition. The approved 76.8-second exception stands. The owner accepted the original Editor and Windows mix on December 29. F01 exposed a rejected activation playing Confirm. The correction uses acceptance notifications under Decision 5. The owner accepted corrected Windows build `build_5b9a0721a90c` after six checks. Independent re-review passed AC7 and AC10, bringing the final result to **PASS, 10/10**. Task 5 is technically complete and accepted. Git publication and integration are pending. No changes to the approved decisions or criteria.

**Approved on 2026-12-29** by the owner for Feature 24, Task 5, Session 74, including the [eight-step plan](../Plans/ArtDirection.md#task-5--audio), six decisions, initial gains, ten criteria and provisional soundtrack. Lecturer confirmation was pending at approval.

### Goal and production inventory

Complete the HA04 sound for MainMenu, The Awakening, The Crossing, The Trap and The Last Tick. Keep the nostalgic, mysterious, melancholic piano and mechanical direction, player feedback and original procedural jingles. Preserve accepted Phase 1–4 work and visual presentation.

[ArtStyle](../ArtStyle.md) IDs 40–60 require 21 physical outputs, one Pack and 20 Code, with zero external AI audio generations. Log each separately.

| ID | File | Method | Seconds | Trigger |
|---:|---|---|---|---|
| 40 | TimeEngine.ogg | Pack | 76.8 | Shared gameplay soundtrack |
| 41 | Footstep.wav | Code | 0.1–0.5 | Active grounded walking |
| 42 | Jump.wav | Code | 0.1–0.5 | Successful jump |
| 43 | Landing.wav | Code | 0.1–0.5 | Genuine landing |
| 44 | ShuttleLoop.wav | Code | 1–4 | Moving platform travel |
| 45 | BladeLoop.wav | Code | 1–4 | Blade rotation |
| 46 | DoorLoop.wav | Code | 1–4 | Door travel |
| 47 | TickingLoop.wav | Code | 1–4 | Environmental time movement |
| 48 | AmbienceLoop.wav | Code | 1–4 | Gameplay atmosphere |
| 49 | Freeze.wav | Code | 0.2–0.8 | Genuine freeze transition |
| 50 | Resume.wav | Code | 0.2–0.8 | First positive speed after a hold |
| 51 | Death.wav | Code | 0.2–1 | Environmental death |
| 52 | Restart.wav | Code | 0.2–1 | Successful retry or replay |
| 53 | RoomComplete.wav | Code | 0.2–1 | Intermediate completion |
| 54 | GameStart.wav | Code | 0.2–1 | Accepted Start Game |
| 55 | Navigate.wav | Code | 0.05–0.3 | Deliberate UI navigation |
| 56 | Confirm.wav | Code | 0.05–0.3 | Ordinary accepted UI activation |
| 57 | Pause.wav | Code | 0.05–0.3 | Enter pause |
| 58 | Unpause.wav | Code | 0.05–0.3 | Resume gameplay |
| 59 | Win.wav | Code | 1–4 | Final completion |
| 60 | Lose.wav | Code | 1–4 | Loss following death impact |

### Decision 1 — Reproducible production

Preserve the offline deterministic C# generator, fixed parameters and seeds. Generate IDs 41–60 as mono 48 kHz 16-bit PCM WAVs for independent audition, import and hash comparison. Use original oscillators, noise, envelopes and filtering, controlled peaks, short click-preventing envelopes and seamless loops. Compose original win and lose jingles. No external samples, copied melodies or additional generation services.

### Conditional soundtrack and replacement

The owner selected [Lonely Echoes by Tsorthan Grove](https://opengameart.org/content/lonely-echoes) at 100 BPM. The owner accepts [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) attribution instead of CC0 and the 76.8-second loop instead of the 90–180-second target. HA04 explicitly mentions CC0 packs for acquired music. The owner contacted the lecturer and authorized provisional integration and verification. The approval required withholding any compliance claim while the response was pending. See the dated status above.

Preserve the untouched owner download `lonely_echoes_loop.flac` in `ArtSource/Audio/`. Verified metadata is stereo 48 kHz, 24-bit FLAC, 3,686,400 frames, 7,659,147 bytes. Original SHA-256 is `DE4308060DB1832E3F8D08D0CA73E95D6B772F20E9FC9C2362A0E8A89259D747`. Produce `Assets/Audio/Music/TimeEngine.ogg` via the approved offline method in Step 2, subject to usage terms and successful validation.

Use a replaceable serialized AudioClip with no runtime reliance on title, duration, tempo or creator. If rejected, obtain an eligible owner-selected alternative, preserve and verify its source and licence, produce and import its derivative, replace the clip and reconcile ArtStyle, AssetLog, Credits and distribution notices. Repeat music, continuity, mixing, Windows and affected independent-review checks.

### Decision 2 — Hybrid ownership

One narrowly scoped persistent controller owns music, transitions, restart, death, loss and completion feedback so scene replacement cannot truncate these cues. Scene-local components own player movement, machinery, ticking, ambience, freeze/resume and UI. Keep each scene’s existing AudioListener. Support direct Editor gameplay entry without MainMenu. Prevent duplicate initialization, listeners, sources and subscriptions. Reuse bounded sources, retain no destroyed room references, release local playback and subscriptions at teardown and clean up persistent ownership on Play Mode exit.

### Decision 3 — Music continuity

| Situation | Expected playback |
|---|---|
| MainMenu and Credits | No music |
| Accepted Start Game | Begin at the start and loop continuously |
| Freeze, grace, acceleration, progression, death or ordinary restart | Continue unchanged without restarting |
| Pause | Suspend at current position |
| Resume or restart from pause | Continue from retained position |
| Final completion | Fade out for Win independently of environmental time, initially over 0.5 seconds subject to listening acceptance |
| Replay after final completion | Restart from the beginning |
| Return to MainMenu | Stop and reset music and terminate lingering gameplay jingles |

Never delay gameplay, restart or scene loading for audio.

### Decision 4 — Player and environmental synchronization

Observe PlayerController grounding, effective input and actual movement. Exclude passive carry, stationary obstruction and airborne footsteps. Play Jump once on successful application, using a minimal success notification if needed. Play Landing once after genuine airborne movement. Suppress spawn, disable, death, completion and teardown artifacts. Player sounds and music remain unaffected by environmental freeze.

EnvironmentalTimeController remains the sole timing authority. Retain 0.06 s idle grace and 0.50 s smoothstep acceleration. For moving machinery and ticking use current SpeedMultiplier m, volume = configured base gain × m and pitch = 0.65 + 0.35 × m.

| State | Expected output |
|---|---|
| Frozen or GracePeriod | Zero affected gain, retaining loop progress where practical |
| Accelerating | Scale gain and pitch with m |
| FullSpeed | Configured gain and normal pitch |

Require actual platform travel, blade rotation or door vertical movement. Dwell and obstruction silence the door independently of other machinery. Faint suspended ambience may remain. Play one restrained Freeze on genuine positive-to-zero movement and one mechanical Resume on the first positive speed after a hold. Suppress false cues on initialization, pause, death, completion and teardown.

Observe completed gameplay calculations. Preserve fixed order −200 death → −150 completion → −100 player control and grounding → 0 environmental time → +100 machinery → +200 passenger transport. Preserve retained motion progress, passive carry, independent player physics and active frozen hazard collision. Do not use global time scaling for environmental freeze.

### Decision 5 — Priorities, UI and pause

Reuse Died, Completed and accepted transition paths with minimal notifications. Immediate Death precedes Lose. A repeated death replaces the previous loss jingle. Give automatic retries a subtle Restart. Manual restart produces no false Death or Lose. Play Room Complete once in rooms 1–3, Win once with the final fade and Game Start once per accepted start. Preserve immediate asynchronous loading. Separate bounded channels protect critical feedback from accumulating routine sounds.

Keep Phase 4 uGUI and Input System behavior. Play quiet Navigate ticks for deliberate selection changes and distinct Confirm clicks for ordinary accepted buttons. Suppress initial selection, automatic focus restoration and redundant confirmation with dedicated Pause or Unpause. Escape and Resume restore playback. Pause scene-local gameplay audio with position retained while UI sounds remain available. Avoid teardown Unpause. Preserve menu, Credits, pause, completion, replay and navigation behavior.

### Decision 6 — Mixing

Use private serialized category gains, bounded concurrency and source-level control. Reserve generation headroom and test combined output under maximum expected overlap. Document owner listening acceptance of final tuning.

| Category | Initial gain |
|---|---:|
| Gameplay music | 0.40 |
| Player movement | 0.65 |
| Environmental machinery | 0.30 |
| Atmospheric ambience | 0.15 |
| Freeze/resume | 0.55 |
| Gameplay events | 0.75 |
| UI interaction | 0.25 |
| Win/lose jingles | 0.65 |

### Imports, provenance and Credits

The owner copies accepted files and manually configures Music under `Assets/Audio/Music/` as Streaming · Vorbis and SFX under `Assets/Audio/SFX/` as mono · Decompress On Load · PCM. The agent verifies and reports differences without changing settings.

Record source or generator, tool and plan, parameters, processing, hashes, date, licence, credit and acceptance status per entry. Mirror the following credit in [AssetLog](../AssetLog.md), MainMenu Credits and `Assets/StreamingAssets/Licenses/LonelyEchoes.txt`. Include applicable supplied notices and update the conversion disclosure for any actual additional changes. Preserve artwork disclosures and font credits. Keep academic status in project documentation.

> Lonely Echoes by Tsorthan Grove - CC BY 4.0 - https://opengameart.org/content/lonely-echoes
>
> https://creativecommons.org/licenses/by/4.0/
>
> Original FLAC converted to OGG/Vorbis for gameplay.

### Acceptance criteria

1. **AC1 · Inventory and provenance.** Exactly 21 audio entries, 20 WAVs and one OGG. Every entry reconciled with AssetLog. Original and derivative evidence retained.
2. **AC2 · Generation and imports.** All 20 WAVs reproduce from recorded parameters, meet duration and format requirements and pass import checks. Music uses Streaming/Vorbis.
3. **AC3 · Ownership and music.** Exactly one active persistent audio controller and one active listener. Music follows every state in Decision 3 without unintended restart or duplicate playback.
4. **AC4 · Player feedback.** Footstep, Jump and Landing each trigger correctly. No passive-carry footsteps, rejected-jump sounds or spawn landings.
5. **AC5 · Environmental synchronization.** Zero affected gain during Frozen and GracePeriod. Active-loop gain and pitch match the formulas within 0.001. Stationary or obstructed mechanisms remain silent.
6. **AC6 · Events and transitions.** Death, Lose, Restart, Room Complete, Game Start and Win remain distinct. Repeated losses replace previous playback. No audio-induced load delay.
7. **AC7 · UI and pause.** Navigation, confirmation, pause and unpause work without duplicate cues. Gameplay playback suspends and resumes correctly. Existing controls and focus behavior remain intact.
8. **AC8 · Mixing and listening.** Initial gains verified. No detected clipping in representative captured stress playback. Owner accepts clarity, balance, loop seams and emotional fit in Editor and Windows.
9. **AC9 · Lifecycle and regression.** Repeated reload and menu cycles produce no duplicate listeners, persistent controllers, growing source counts or stale subscriptions. Existing Edit Mode suite passes. Full route remains playable.
10. **AC10 · Windows, Credits and review.** Windows build succeeds. Music and SFX play correctly. Notices are packaged and readable. Credits match provenance. Genuine independent review passes all technical criteria.

Instrumented checks cover formats, durations, hashes, imports, playback state, trigger counts, multiplier calculations, resource counts, peaks and continuity. Owner listening establishes musical suitability, audible seams, mechanical character, clarity, perceived balance and jingle emotion. Both are required. Academic compliance remains separate.

### Out of scope

No new gameplay systems, puzzles, collision or physics changes, timing changes, visual redesign, additional tracks, menu music, extra inventory, settings UI, AudioMixer, adaptive soundtrack, advanced middleware, third-party packages, software installation, unrelated refactoring or configuration changes. Preserve existing artwork, fonts, build list and renderer. Keep SampleScene and MechanicsTest excluded.

## Phase 6 and Phase 7 — Final Asset Reconciliation and Submission Verification

**Feature 24, Task 6 — Approved on 2026-12-30.** The owner approved both documents and accepted the Phase 6 reconciliation. One task, branch and PR combine administrative closure and final verification.

**AC7 and P3 amendment — Approved on 2026-12-30.** The owner approved both amended documents to continue technical closure and prepare independently for the required explanation. The owner confirmed visual direction, palette and anchor. Generation strategy and budget, procedural variations, audio synthesis, licensing and provenance locations remain unconfirmed. No educational assessment was performed.

### Goal and baseline

Complete the HA04 final checklist through owner verification and independent review. Preserve Tasks 1–5 (merged PRs [#16](https://github.com/Saeed-Tarabeh/BetweenTicks/pull/16) through [#20](https://github.com/Saeed-Tarabeh/BetweenTicks/pull/20)). The audited remote main is `3373750ae34a7c2772bfc6b804d03fda85d34b78`, tree `e9b9789eaed49afd260c63c90f09b72690555984`. The historical 41/41 regression pass and owner-accepted Windows build `build_5b9a0721a90c` apply while the relevant production files remain unchanged.

### Required outcome and evidence

Use one normal Editor playthrough and the [Task 6 checks](../Plans/ArtDirection.md#task-6--final-asset-reconciliation-and-submission-verification). Preserve the approved controls, presentation, scene wiring, tuning, room progression, death, restart and ending. Preserve fixed-step order, immediate freeze on effective input or airborne motion, grounded idle grace and ramp, passive carry, independent player physics and hazard collision, shared machinery multiplier and retained motion progress.

Distinguish direct inspection, dated historical verification, owner observations, independent review and unverified limitations. Preserve the owner-reported Plus exception and training opt-out, and the lecturer's conditional CC BY 4.0 exception documented under ID 40 in [AssetLog](../AssetLog.md). Do not infer actual historical account allowance, private approvals or internal generator prompt and reference handling. Retain the previously documented graphics and cleanup diagnostics, landing-tail interruptions, limited audio automation, probe and capture limitations and Unity whitespace findings.

### Task 6 acceptance criteria

1. **AC1 — Integrated repository baseline.** Record clean starting status, remote and synchronized local main IDs, branch, merge base, tree and merged dependencies. Inspect intervening changes and establish applicability of reused evidence.
2. **AC2 — Asset reconciliation and provenance.** Reference the accepted audit and existing AssetLog. All 60 logical entries, 30 imports, five generated originals and three third-party assets are accounted for. These include 22 environment assets, ten UI graphics and twenty procedural sounds. Palette changes, motion/effects and procedural textures exceed the two-category minimum. Record zero undocumented imports, missing mandatory notices or mandatory production corrections, preserving qualifications and exceptions.
3. **AC3 — Complete owner Editor playthrough.** Obtain personal confirmation of MainMenu → The Awakening → The Crossing → The Trap → The Last Tick → final completion and usable ending controls. Use normal movement, jumping, time control, traversal, hazards and progression without debug placement or direct room loading. Ordinary deaths and retries are allowed. No unintended regression.
4. **AC4 — Production presentation and Console.** Record observations of MainMenu, Credits, pause, HUD, all rooms and ending, including machinery, artwork, gameplay music and event feedback. Require zero unintended visible placeholders and zero Console errors throughout the route. Record counts and classify warnings.
5. **AC5 — Generated artwork consistency.** Owner compares the original Automaton and four room images side by side against [ArtStyle](../ArtStyle.md) for palette, silhouette, perspective, light, mood and cohesion. Confirm the production copies retain that identity.
6. **AC6 — Representative Inspector verification.** Owner records five personal Inspector observations against the plan table. All five must match. Reuse the complete metadata audit for other imports.
7. **AC7 — Credits and provenance accessibility.** Confirm readable Credits and Back navigation, ChatGPT Images and Codex disclosure, both font acknowledgements, Lonely Echoes title, author, source, licence and conversion, and original SFX and jingle disclosure. Confirm the approved [style guide and asset plan](../ArtStyle.md), procedural production sources and [licence records](../AssetLog.md) remain accessible. Record the owner’s actual understanding confirmations and any deferred subjects accurately. Track personal explanation readiness separately under P3.
8. **AC8 — Final homework compliance and independent review.** Map HA04 and template obligations to evidence and outcomes, separating limitations and pending publication. Check the actual diff for unintended changes. Require PASS in a separate conversation with no mandatory technical or homework findings unresolved.
9. **AC9 — Session documentation and technical closure.** Session 75 records the audit, combination decision and rationale, significant AI work, owner-authored or explicitly confirmed personal verification, independent review and corrections, measured effort and limitations. Review AC1–AC8 and available AC9 evidence independently before appending. Check the completed entry and obtain owner diff review before commit.

Technical acceptance requires AC1–AC9. Publication and submission remain separate.

### Subsequent publication and submission conditions

- **P1 — Git publication.** Obtain specific owner approval for changes and commit, publish the dedicated branch through the permitted workflow and prepare one PR using the repository template. Only the owner reviews and manually merges.
- **P2 — Final repository verification.** Verify merged remote main, expected documentation, preserved production files except approved corrections, clean status, all required work pushed and repository accessibility.
- **P3 — Owner readiness and actual submission.** Before submission, the owner confirms the ability to explain the style guide, asset plan and where every asset came from, as required by HA04. Keep this requirement unverified until personally confirmed. A separate detailed educational walkthrough may occur later. The owner submits [the repository link](https://github.com/Saeed-Tarabeh/BetweenTicks) before Lesson 12 and confirms submission separately. If private, add the lecturer as collaborator. The assignment deducts five points per late week.

### Edge cases and exclusions

Stop on a mandatory gameplay, asset or Console defect. Preserve reproduction evidence and report it for approved correction. Record import mismatches for owner handling. Leave missing checks unverified. Reassess changed baselines and repeat only invalidated checks. Resolve mandatory review failures and obtain independent re-review. Check documentation-only fixes against affected references.

Exclude generation, acquisition, optional polish, refactoring, tuning, duplicate provenance, full audit repetition, routine builds, extra tests without concrete need, backup video production, automatic merging and assumed submission.

### Task 6 technical verification · 2026-12-30

The owner reported the independent result for the reviewed snapshot on `3373750`. Initial review was **BLOCKED** solely by F01 because the handoff omitted initial working-tree evidence. The contemporaneous Step A report recorded “Clean”. Targeted independent re-review passed **AC1–AC8 (8/8)** on the unchanged snapshot. No mandatory findings or production corrections remain.

| Criteria | Acceptance evidence |
|---|---|
| AC1–AC2 | Verified branch ancestry and clean start. Owner accepted the 60/60 inventory and 30/30 import reconciliation. |
| AC3–AC4 | Owner completed the normal Editor route including final controls, with no unintended placeholders, zero Console errors and zero warnings. |
| AC5–AC6 | Owner confirmed consistency across all five original artworks and all five representative Inspector checks. |
| AC7–AC8 | Owner verified Credits and Back. Provenance sources were accessible. The independent reviewer passed the amended technical checklist. |
| AC9 | Session 75 appended with the approved personal statement. Eligible for closure after owner review of the final documentation diff. |

P1–P3 remain pending. Personal explanation readiness is unverified. The independent verdict predates these Step F documentation additions.

### Latest P3 status · 2026-12-30

**Personal explanation readiness: PASS (owner-confirmed).** The owner confirmed the ability to explain the style guide, asset plan, production methods and origins of every asset, including licensing and exceptions. This supersedes the earlier unverified status. No independent educational assessment occurred. Actual assignment submission remains pending.
