---
name: devlog
description: Draft or update the current BetweenTicks work session in Docs/DevLog.md when the owner asks to log the session or invokes $devlog.
---

# Document the current work session

1. Read the root project instructions, the template in `Docs/DevLog.md`, and the latest entries. Gather evidence from the current conversation, tool results, and relevant Git diffs. Use the existing template and field order.
2. Identify the session before writing. Use the owner's local date in `YYYY-MM-DD` format, or the session date the owner specifies. For a new entry, use the highest existing session number plus one and a short title. If the owner identifies an existing entry or the conversation clearly establishes that it describes this same work session, update it in place and keep its number and date. A shared date alone is insufficient. Ask the owner if the match is ambiguous.
3. Draft the goal, actual model and variant if known, key prompts, and work produced. Quote prompt excerpts verbatim from the available conversation. Mark uncertain facts with `[?]`. Record agent-run checks and their observed results under **What the AI produced**.
4. Record contributions the owner explicitly accepted, changes and their reasons, and explicit rejections and their reasons. Label proposed acceptance as pending owner review. For any changes to skills, hooks, or workflow instructions such as `CLAUDE.md` or `AGENTS.md`, state what changed and why. Include hook outcomes only when supported by evidence.
5. Always complete **How I verified it** in the owner's voice. Describe personal checks and observations only when the owner explicitly confirms them. Attribute agent-run checks and results to the AI, and identify relevant limitations and pending checks. If no personal verification is confirmed, state that and summarize the available AI evidence. If there is no verification evidence, record that verification is pending. Use 20 minutes as an estimate unless the owner specifies another duration.
6. Append the entry directly to the end of `Docs/DevLog.md` or update the matching entry in place. Preserve the template and other entries. Check the resulting diff and present the complete entry for owner review and correction before the owner commits it with the work.

## Don't

- Don't fabricate work, prompts, model details, approvals, verification, test results, rejected contributions, or reasons.
- Don't infer acceptance from silence or attribute agent-run checks to the owner.
- Don't modify files other than `Docs/DevLog.md` when running this skill.
- Don't commit, push, or merge.
