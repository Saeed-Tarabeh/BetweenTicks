---
name: plan-feature
description: Plan one BetweenTicks feature when the project owner requests feature planning. Clarify design decisions, write the feature specification and task plan, and obtain approval before implementation.
---

# Plan one BetweenTicks feature

1. Confirm the feature and its milestone in `Docs/Backlog.md`. Read `AGENTS.md`, `CLAUDE.md`, `Docs/HLD.md`, the relevant approved specs in `Docs/Specs/`, and the affected scripts in `Assets/Scripts/` before proposing behavior or technical approaches. Check relevant scene wiring or input settings when the feature depends on them. Ask the owner to choose one feature if the request spans several.
2. Identify decisions the sources leave open. Interview the owner about unresolved gameplay, tuning, scope, or architectural trade-offs. Ask one question at a time under `CLAUDE.md`, within the limit of five questions per round. Explain concrete options when useful and wait for the owner's decisions. Record routine technical choices and their rationale when they follow the approved behavior and architecture.
3. Use [spec-template.md](spec-template.md) to write the feature specification in `Docs/Specs/<FeatureName>.md`. Follow neighboring specs for naming and numbering. Define observable behavior, agreed settings and units, relevant scene or component ownership, edge cases, and named acceptance criteria. Check the design against the shared environmental time multiplier, grounded idle and passive carry, independent player physics and hazard collision, and the fixed-step order described in `CLAUDE.md`.
4. Use [plan-template.md](plan-template.md) to write the implementation plan in `Docs/Plans/<FeatureName>.md`. Order small tasks by dependency. Each task must leave the game playable and define its expected file or asset scope, dependencies, acceptance criteria linked to the spec, and repeatable checks with expected results. Include relevant regression checks and enough evidence for an independent task review.
5. Present the completed spec and plan together and request the owner's explicit approval before implementation. Keep the plan's Approval field as `Pending owner approval` until the owner explicitly approves both documents. Then record `Approved on YYYY-MM-DD` in that field using the date approval was given. If the owner requests revisions, update the affected documents and present the revised versions for approval. If either approved document is revised, reset the field to `Pending owner approval` and present both documents for renewed explicit approval before implementation. End the planning invocation at the approval handoff.

## Don't

- Do not decide unresolved design questions or treat silence or a recommendation as approval.
- Do not expand beyond the selected feature or silently change approved rules, tuning, or architecture.
- Do not use global time scaling for the core environmental freeze or propose direct edits to Unity scene, prefab, or serialized asset YAML.
- Do not write implementation code, alter Unity assets or settings, or start implementation from this skill.
- Do not create or modify files other than the selected feature's specification in `Docs/Specs/` and implementation plan in `Docs/Plans/`.
