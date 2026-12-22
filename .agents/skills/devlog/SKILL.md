---
name: devlog
description: Draft or update the current BetweenTicks work session in Docs/DevLog.md when the owner asks to log the session or invokes $devlog.
---

# Document the current work session

1. Read the root project instructions, the template in `Docs/DevLog.md`, and the latest entries. Gather evidence from the current conversation, tool results, and relevant Git diffs. Use the existing template and field order.
2. Log one genuine work session per entry. Keep related prompts, skill invocations, tasks, corrections and reviews from that session together, even when models or reasoning levels change. Use the owner's local date in `YYYY-MM-DD` format or the date they specify. For a new session, use the highest existing number plus one and a short title. Update a matching session in place, preserving its number and date. A shared date alone is insufficient. Ask the owner if session boundaries are unclear.
3. Draft the goal, key prompts and work produced. Quote prompt excerpts verbatim. Mark other uncertain facts with `[?]`. In **Model**, list each model, variant and reasoning effort used during the session, associating each with the relevant work. Use only verified session metadata or owner-supplied values. Mark missing details `[Unknown]`. Never infer them from defaults, subscriptions, previous sessions or task complexity. Record agent-run checks, observed results and limitations under **What the AI produced**.
4. Record contributions the owner explicitly accepted, changes and their reasons, and explicit rejections and their reasons. Label proposed acceptance as pending owner review. For any changes to skills, hooks, or workflow instructions such as `CLAUDE.md` or `AGENTS.md`, state what changed and why. Include hook outcomes only when supported by evidence.
5. Leave **How I verified it** as `[Owner to complete]` for the owner to write. Preserve existing owner-written text. Under **Time spent**, record total human work-session duration only from owner input or reliable session timing evidence. Otherwise use `[Owner to complete]`. List each verified or owner-supplied AI execution duration separately with its corresponding work and model when known. Never invent, extrapolate or assign default durations, substitute AI time for human time, or split a session by execution.
6. Append the entry to `Docs/DevLog.md` or update the matching entry in place. Preserve the template and other entries. Check the diff and present the complete entry for owner review and correction before the separate commit step.

## Don't

- Don't fabricate work, prompts, model details, approvals, verification, test results, rejected contributions, or reasons.
- Don't infer acceptance from silence or attribute agent-run checks to the owner.
- Don't modify files other than `Docs/DevLog.md` when running this skill.
- Don't commit, push, or merge.
