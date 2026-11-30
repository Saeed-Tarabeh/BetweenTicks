# AI Development Log

One entry per work session, newest at the bottom. From Lesson 3 on, commit it together with the work.
Claude may draft an entry from the session, but you check and correct it before you keep it.
It is judged on honesty and judgment, not length: what you kept, what you changed, what you rejected, and why.

## Template (copy it for each session)

```
## YYYY-MM-DD · Session N · [short title]
- Goal:
- Model:
- Key prompts:
- What the AI produced:
- Accepted:
- Changed (and why):
- Rejected (and why):
- How I verified it:
- Time spent:
```

## Entries

<!-- Add an honest entry for each earlier work session, starting with Lesson 2 class work. Dates, session numbers, prompts, outputs, verification and time spent must come from the developer's actual records. -->

## 2026-11-30 · Session [1] · Game pitch and scope planning

- Goal: Finalize the BETWEEN TICKS game pitch, one-page HLD, MoSCoW backlog and milestone scope plan for Home Assignment 01.
- Model: ChatGPT (GPT-6.2).
- Key prompts (verbatim excerpts from the session):
  - "use the MosCow table we did before."
  - "Don't fill in stuff randomly, make sure that every feature/important detail about the game is one that I give you, so ask me instead of filling them in yourself."
  - "yes, btw the claude.md file in the assignement make it as agent.md instead"
  - "wait I want between ticks not afterweight"
  - "ok for the rest fill in your recommendations"
  - "I approve"
- What the AI produced: Initially drafted an AFTERWEIGHT HLD, backlog and scope plan. After I corrected the project choice, it asked about the BETWEEN TICKS core mechanic, movement detection and failure rules, then drafted the replacement HLD, 50-entry MoSCoW backlog, room progression, milestone scope and risk fallback. It prepared the three Markdown files after I approved the replacement draft.
- Accepted: Movement-based environmental time control, hybrid movement detection (platform passengers do not freeze the world), environmental death and unlimited retries with manual restart. I delegated the remaining recommendations and approved the final BETWEEN TICKS draft, including four handcrafted rooms, essential moving platforms/blades/doors, silhouette visuals, ambient audio and the prioritized scope.
- Changed (and why): Replaced AFTERWEIGHT with BETWEEN TICKS because BETWEEN TICKS is the intended semester project. Changed the project instruction filename to `AGENTS.md` for the Codex workflow. The remaining design recommendations were proposed by AI and approved by me.
- Rejected (and why): The AFTERWEIGHT afterimage mechanic and related design documents were rejected because they describe the wrong game. Combat, additional abilities and other out-of-scope systems are excluded to keep the project focused and manageable.
- How I verified it: I reviewed the proposed HLD, MoSCoW backlog and scope plan to ensure they matched my intended game design. I identified that the AI was initially planning the wrong game (AFTERWEIGHT) and redirected it to BETWEEN TICKS. I reviewed and approved the core mechanics, movement rules, failure conditions, feature priorities and development milestones. Verification was performed through design review; no gameplay or implementation testing was conducted during this session.
- Time spent: 2 hrs
