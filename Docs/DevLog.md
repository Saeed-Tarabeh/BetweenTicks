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

## 2026-11-30 · Session 2 · HA02 project preparation

- Goal: Inspect BetweenTicks, verify the Unity CLI connection, and establish project instructions for HA02.
- Model: Codex (exact model variant [?]).
- Key prompts (verbatim excerpts from the session):
  - "Inspect the current project without modifying anything."
  - "Resolve the Unity CLI connectivity issue identified in the project inspection."
  - "We are now completing the project instructions requirement of HA02 for BetweenTicks."
  - "Document the verified Unity CLI sandbox access constraint."
  - "I accept the two project instruction files and the proposed architecture conventions. The exact passenger transport and room reset implementations remain undecided until feature planning."
- What the AI produced: Inspected the HLD, backlog, Dev Log, Unity settings, assets, saved scenes, and Git history. It found a Universal 2D starter scene with no gameplay scripts or prefabs and mapped the missing features against HA02 scope. It initially could not run the Unity CLI from the sandbox. Approved execution outside the sandbox confirmed that the CLI was already installed and on PATH, Unity Pipeline 1.0.1 was installed, and `unity status` reported the BetweenTicks Editor as ready. The live hierarchy showed `Main Camera` and `Global Light 2D`. It created root `CLAUDE.md` and `AGENTS.md` using the Lesson 4 slide example.
- Accepted: I accepted both instruction files and the proposed conventions. The player controller owns player physics, an environmental time controller decides when the world freezes, and each moving platform or blade retains its own motion progress. Scripts are grouped by feature, components have focused responsibilities, and approved tuning values are exposed on their owning components. Exact passenger transport and room reset implementations remain undecided until feature planning.
- Changed (and why): The AI corrected its initial CLI command names from `scene_get_hierarchy`, `console_status`, and `console_get` to `scene get_hierarchy`, `console status`, and `console get` after the server reported the supported syntax. The corrected queries succeeded. The three failed attempts appeared in the Console, which showed no compilation failures or warnings.
- Rejected (and why): No project instruction or architecture proposal was rejected in this session.
- How I verified it:I reviewed CLAUDE.md and AGENTS.md and confirmed that the proposed architecture matches the intended game mechanics. I inspected the staged Git diff to ensure that only the intended documentation files were changed. I reviewed the Unity CLI connectivity report. No gameplay testing was performed because no gameplay features have been implemented yet.
- Time spent: 1 hrs

## 2026-11-30 · Session 3 · HA02 planning and Permanent Platforms

- Goal: Set the HA02 implementation order and specify, implement, and verify Feature 01 — Permanent Platforms.
- Model: Codex (GPT-6).
- Key prompts (verbatim excerpts from the session):
  - "Arrange the features in implementation order, prioritizing early verification of the central environmental freeze mechanic and the moving platform passenger problem."
  - "I approve the proposed HA02 feature breakdown with one change: move Player Jumping immediately after Movement State Detection, before the Environmental Time Controller."
  - "Use a dedicated test scene named MechanicsTest.unity under Assets/Scenes/."
  - "Use simple rectangular placeholder sprites and solid 2D colliders. Leave enough unobstructed floor space for horizontal movement tests."
  - "I approve Docs/Specs/PermanentPlatforms.md."
  - "Implement Feature 01 strictly according to the approved specification."
- What the AI produced: The approved HA02 order was permanent platforms, horizontal movement with independent player physics, movement state detection, player jumping, environmental time controller, moving platforms, passenger handling, rotating blades, environmental death detection, automatic restart, manual restart, basic camera, The Awakening, and a provisional ending. The AI wrote `Docs/Specs/PermanentPlatforms.md` for approval before implementation. After approval, it created and saved `Assets/Scenes/MechanicsTest.unity` through the Unity Editor CLI. The approved layout used rectangular placeholder sprites and solid BoxCollider2D components. The floor is 20 × 1 at (0, −0.5), the left wall is 1 × 4 at (−10.5, 2), and the adjustable raised platform is 3 × 0.5 at (4, 1.25). Positions are centers in Unity units. The layout leaves clear floor space for movement and an open ledge on the right. A stationary orthographic camera frames the geometry. The AI reported that criteria 1–3 passed for layout, solid and stationary geometry, and Windows build exclusion. Play Mode produced no new Console errors. Criteria 4–7 remain pending the player controller for ground, wall, and ledge tests, jumping for the raised platform test, and the environmental time controller for collision across time states.
- Accepted: I approved the revised order, test layout, and feature spec. I accepted the Feature 01 implementation.
- Changed (and why): I moved jumping immediately after movement state detection so it comes before environmental time. I chose a dedicated MechanicsTest scene so later HA02 features can reuse the same test layout independently of The Awakening.
- Rejected (and why): I passed on using SampleScene for mechanics tests and kept it unchanged. MechanicsTest is excluded from the Windows build scene list.
- How I verified it: - How I verified it: I opened MechanicsTest in Unity and verified the geometry layout, the connection between the floor and wall, the open ledge, and the collider configurations. I entered Play Mode and confirmed that all three objects remained stationary and no new Console errors appeared. I checked the Windows build scene list and confirmed that MechanicsTest was excluded. All seven manual checks passed. Acceptance criteria 4–7 remain pending the implementation of the required gameplay systems.
- Time spent: 30 mins
