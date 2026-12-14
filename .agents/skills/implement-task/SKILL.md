---
name: implement-task
description: Implement and verify one BetweenTicks task when the owner requests implementation from an approved feature plan. Hand the task and verification evidence over for independent review.
---

# Implement one BetweenTicks task

1. Read `AGENTS.md` and `CLAUDE.md`, then the feature plan in `Docs/Plans/` and its linked specification in `Docs/Specs/`. Verify that the plan's Approval field records `Approved on YYYY-MM-DD` for the current versions of both documents. Stop if either document is missing, approval is absent or pending, or either document changed after approval without renewed approval. Leave approval and design changes to the owner and the planning workflow.
2. Identify exactly one task by number and title. If the request leaves multiple candidates, ask the owner to choose. Read that task's outcome, dependencies, expected change scope, acceptance criteria, and verification checks. Confirm each prerequisite is present and complete, including prior tasks on the intended base and required systems or assets. Stop on an unmet or unverified dependency, a conflict between documents, or any open design decision.
3. Run `git status --short --branch` before editing or switching branches. Start from a clean working tree and the intended base, or resume the task's dedicated branch with only known changes from that task. Preserve existing work and stop if the working tree contains unrelated or unexplained changes. Create or switch to the branch dedicated to this task and verify it with `git status --short --branch`. Stop if branch setup is blocked.
4. Inspect only the relevant scripts, tests, assets, scene wiring, and applicable excerpts of the HLD, Backlog, or other specs. Trace the existing callers and component ownership. Implement the smallest working change inside the expected scope. Preserve existing behavior, the fixed-step order, the shared environmental time multiplier, and Input System conventions in `CLAUDE.md`. Ask the owner to resolve gaps that require changes to approved behavior, tuning, scope, or architecture.
5. Before driving Unity, check `unity status`, `unity --help`, and `unity list` using the project CLI in `CLAUDE.md`. Confirm the connected Editor is for BetweenTicks and verify the supported syntax. Make and save authorized scene, prefab, and serialized asset changes through the Unity Editor or supported Editor commands. Check the saved references and Inspector values affected by the task.
6. Recompile in Unity after each small implementation step, wait for compilation to finish, and read the Unity Console before proceeding. Run the plan's relevant Edit Mode and regression tests. When tests are in scope, derive assertions from the spec and observe the expected failure before applying the implementation or fix. Diagnose failures from the observed output, correct in-scope causes, and rerun affected checks. Record any remaining failures, missing tests, skipped tests, or unavailable tools and which criteria they leave unverified.
7. Check the final Git status and diff against the task's expected scope, including untracked files. Hand over the task and branch, changed files and their purpose, and any unresolved issues. For each task acceptance criterion, give its linked spec criterion, expected result, and actual status (pass, fail, or unverified). Include the exact commands run and their actual outputs, including errors and exit codes when available. For Editor checks performed without a command, record the exact action and observed result. List required manual Play Mode checks with scene, steps, and expected results, including a smoke check of the existing playable route.
8. Stop at the handoff for independent review. Leave the task on its branch and identify any blockers or unverified criteria for the reviewer.

## Don't

- Do not expand scope, start another task, make unauthorized design decisions, or revise the approved spec or plan during implementation.
- Do not directly edit Unity scene, prefab, or serialized asset YAML, or invent Unity CLI commands.
- Do not weaken assertions, disable or remove tests to make them pass, fabricate verification results, or skip or conceal failed checks.
- Do not commit or push. The project owner makes every commit. Never push to main, open a pull request from this skill, or merge.
