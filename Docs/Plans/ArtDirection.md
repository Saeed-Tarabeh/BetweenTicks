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
