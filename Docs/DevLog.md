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

## 2026-11-30 · Session 4 · Horizontal Movement and Independent Player Physics

- Goal: Plan, implement, and verify HA02 Feature 02 in `MechanicsTest`, establishing horizontal traversal and player physics that can continue during future environmental freeze.
- Model: Codex (GPT-6).
- Key prompts (verbatim excerpts from the session):
  - "Before writing the specification, identify unresolved design decisions and interview me one question at a time. Recommend suitable prototype values when appropriate."
  - "Preserve the existing bindings in the shared Input Actions asset for potential future use, but restrict gameplay movement to the approved keyboard controls."
  - "Preserve vertical Rigidbody2D velocity when applying horizontal movement so gravity and future jumping remain unaffected."
  - "I approve Docs/Specs/PlayerMovement.md."
  - "Implement Feature 02 — Horizontal Movement and Independent Player Physics strictly according to the approved specification."
  - "Record only what actually happened and quote my key prompts accurately."
- What the AI produced: Read the project guidance, HLD, backlog, and Permanent Platforms spec, then inspected `Player/Move` and `MechanicsTest`. After the six design decisions were resolved, the AI wrote `Docs/Specs/PlayerMovement.md` and showed it for approval before implementation. After approval, it created `PlayerController.cs`, which owns movement input, exposes effective horizontal input independently of body velocity, and applies player-driven horizontal speed during `FixedUpdate`. It cloned and filtered the existing `Player/Move` action at runtime so the player could use the approved keys while preserving the shared action and its other bindings. The controller writes only the Rigidbody2D’s horizontal velocity, leaving gravity and vertical velocity under Unity physics with no dependency on environmental time. The AI configured and saved the player and its physics material through the Unity Editor. The existing geometry and camera were left in place.
  - The AI used virtual keyboard and gamepad input and stepped the controller and Unity 2D physics during Play Mode. It also observed idle settling during normal Play Mode. The final Unity checks passed all eight Player Movement criteria:
    1. The blue rectangle had the approved bounds, spawn and physics settings, and settled upright on the floor.
    2. All four approved keys moved at the expected speed, release stopped movement on the next physics step, and vertical keys and virtual gamepad input had no effect.
    3. Same-direction keys gave normal speed, opposite directions cancelled, and releasing either side restored the remaining direction on the next step.
    4. The floor supported the player, the wall stopped travel, and the player could reverse away from it. **Permanent Platforms criterion 4 passed.**
    5. The player walked beneath the full raised platform without sticking or leaving the floor.
    6. The player fell past the open ledge, could stop or steer horizontally in the air, and continued falling while opposing inputs cancelled. **Permanent Platforms criterion 5 passed.**
    7. Holding input toward the wall while airborne stopped horizontal travel while the player continued falling and landed upright.
    8. An Inspector speed of 3 produced 3 units per second in both directions, the Gravity Scale field was editable, and the saved speed stayed at 5.
  - Unity recompiled after the scene was saved. The Editor Console showed zero errors and zero warnings. The AI supplied manual Play Mode steps for physical input and visual review.
- Accepted: I approved all six design decisions, approved `Docs/Specs/PlayerMovement.md` before implementation, and accepted the Feature 02 implementation.
  1. Use A / Left Arrow and D / Right Arrow only, as defined in the HLD. Ignore vertical input and preserve the other shared bindings for future use.
  2. Opposing directions cancel, same-direction keys count as one, and releasing one side restores the other immediately. Gravity is unaffected. This keeps keyboard input predictable and lets a future environmental time controller read cancelled input as zero when the player is grounded and still.
  3. Start, stop, and reverse on the next physics step at the same speed on the ground and in the air. Immediate control helps position the player near ledges and steer while falling. Preserving vertical velocity supports gravity and future jumping, and keeping player-driven movement separate leaves room for future passive platform carry.
  4. Default to 5 Unity units per second in both directions, exposed as a private serialized field. This gives a roughly four-second crossing of a clear 20-unit floor and lets me tune the pace in the Inspector.
  5. Use a dynamic Rigidbody2D with Inspector-configurable Gravity Scale 1, frozen Z rotation, and a Physics Material 2D with zero friction and bounce. These settings keep the player upright and allow a clean fall against a wall, with gravity available for future jump tuning.
  6. Use an adjustable blue rectangle sized 0.75 × 0.9 units, with a matching BoxCollider2D, centered at (−4, 0.5). Blue distinguishes the player from the geometry. The spawn gives the player clear floor to start on, and the height fits beneath the raised platform’s 1-unit clearance.
- Changed (and why): The first automated alignment check compared 3D bounds and failed because the sprite renderer reports depth while the BoxCollider2D has none. The AI inspected the live bounds, corrected the check to compare X and Y, and reran the tests. The player setup required no change.
- Rejected (and why): No design proposal was rejected. Jumping, grounded state detection, environmental time, moving platforms, death, restart, and camera follow were deferred to keep Feature 02 within the approved scope.
- How I verified it:I reviewed PlayerController.cs and confirmed that horizontal movement preserves vertical physics and follows the approved specification. I tested the player in Unity Play Mode using all four movement keys, simultaneous and opposing inputs, direction changes, wall collisions, and movement underneath the raised platform. I verified gravity, airborne movement, falling against a wall without sticking, and configurable movement speed through the Inspector. All 12 manual checks passed, with no Console errors or warnings. Permanent Platforms acceptance criteria 4 and 5 were also verified successfully.
- Time spent: 30 mins

## 2026-12-02 · Session 5 · Movement State Detection

- Goal: Specify, implement, and verify HA02 Feature 03 in `MechanicsTest` while preserving Feature 02 movement.
- Model: Codex (GPT-6).
- Key prompts (verbatim excerpts from the session):
  - “Ask me about them one at a time, recommending the simplest reliable approach.”
  - “I approve contact-based grounding for Feature 03.”
  - “I approve the proposed update timing and takeoff handoff.”
  - “I approve the fixed upward contact-normal threshold of 0.7 and the use of existing collision layers.”
  - “I approve Inspector-only movement state display.”
  - “I approve Docs/Specs/MovementState.md.”
  - “Implement Feature 03 — Movement State Detection strictly according to the approved specification.”
  - “All 11 manual Play Mode checks passed.”
  - “Confirm that IsGrounded updates on the first controller physics tick after supporting contacts appear or disappear.”
  - “Do not manually invoke FixedUpdate or manually step the physics simulation for this verification.”
- What the AI produced: Inspected the existing player physics and permanent geometry in `MechanicsTest`. After the four decisions below were approved, the AI created `Docs/Specs/MovementState.md` and showed the complete spec for review. I approved it before implementation. The AI extended `PlayerController.cs` to refresh `IsGrounded` before the existing horizontal velocity assignment and derive `HasHorizontalInput` directly from `EffectiveHorizontalInput`. It reused a contact list across physics ticks to avoid steady-state allocations and allow the list to grow if needed. It created `Editor/PlayerControllerEditor.cs` to show both gameplay properties as disabled toggles during Play Mode.
  - The AI checked compilation in Unity and ran scripted Play Mode checks for spawn and landing on the floor and raised platform, horizontal intent while walking and stopping, floor support while blocked by the wall, opposing inputs and release of one direction, loss of support at the ledge, wall-only descent and landing against the wall, underside contact, and a separate trigger overlap. Those checks passed. Source review and reflection confirmed the public read-only state contract, and an Inspector capture showed both disabled toggles. The first test run invoked the controller and stepped physics explicitly, so it left automatic-loop timing and physical-device input unverified.
  - Feature 02 regression checks passed for all four movement keys, 5-unit-per-second movement, same-side input and release, opposing inputs, stopping and reversing, ignored vertical and virtual gamepad input, a tuned speed of 3, wall blocking, raised-platform clearance, gravity, and horizontal control while falling.
  - The follow-up timing run observed Unity’s automatic 2D physics loop at a 0.02-second fixed timestep. Floor support appeared at physics tick 29 and `IsGrounded` became true on controller tick 30. The last ledge contact disappeared at physics tick 40 and `IsGrounded` became false on controller tick 41. Both updated on the first controller tick after the contact change. The timing run relied on Unity to invoke `FixedUpdate` and advance physics. Temporary horizontal velocity reproduced the ledge departure independently of keyboard focus, so that run measured contact timing rather than keyboard-driven traversal. The AI removed the probes and test files, exited Play Mode, and confirmed that `MechanicsTest` had no unsaved changes. The Console showed zero errors and warnings.
- Accepted: I approved the spec and accepted the implementation after reporting that all 11 manual Play Mode checks passed. I asked for the automatic physics timing check before finalizing the feature. I approved these four design decisions:
  1. Use solid contacts to determine ground support and derive horizontal intent from effective input. One qualifying contact is sufficient, including while touching a wall. Triggers, wall-only contact, and ceiling-only contact supply no support. The same contact rule can recognize a future moving platform, and passive passenger motion leaves intent false when effective input is zero.
  2. Start airborne and refresh grounding at the start of each `FixedUpdate` from the most recently completed physics step. This gives landing and ledge departure a defined update point. Future jumping must clear grounding immediately on accepted takeoff and prevent stale support contacts from restoring it. Future environmental time consumers must read the updated state after movement and jump processing through explicit sequencing.
  3. Use a named constant of `0.7` for the minimum upward component of the contact normal oriented toward the player. The threshold distinguishes supporting surfaces from walls and undersides using the existing collision layers and matrix. Future moving platforms qualify by the same rule.
  4. Show the actual `IsGrounded` and `HasHorizontalInput` properties as read-only values in the PlayerController Inspector. This makes both states visible during Play Mode with no duplicate state, Game view overlay, continuous logging, or external package. The custom Inspector is editor-only.
- Changed (and why): The follow-up used temporary horizontal velocity after keyboard injection failed to drive the player with the Editor unfocused. This isolated the timing check from input delivery. The timing check found no bug and required no production changes.
- Rejected (and why): The approved design used current contact normals. A downward probe would have added a distance to tune and could report support before contact. Jumping, environmental freeze, and moving platforms were deferred to their own features.
- How I verified it: I reviewed the updated PlayerController.cs and PlayerControllerEditor.cs to understand contact-based grounding and horizontal movement intent detection. I tested standing still, walking, stopping, blocked movement against a wall, opposing inputs, falling off a ledge, airborne input, wall-only contact, and landing. I confirmed that both runtime properties were visible and read-only in the Inspector. All 11 manual checks passed with no new Console errors or warnings. Underside and trigger contact verification was performed separately by the AI through scripted Play Mode tests.
- Time spent: 20 mins
