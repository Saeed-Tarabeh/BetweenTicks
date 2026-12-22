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
