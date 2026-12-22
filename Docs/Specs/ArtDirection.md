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
