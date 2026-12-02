# Feature 14 — Provisional Ending

## Goal

Give the HA02 prototype a clear end when the living player reaches The Awakening's green doorway, then let the player replay the room with R.

## Feature behavior

Add one scene-local `RoomCompletion` component to the existing `Exit Marker` GameObject in The Awakening. Add an enabled, centered `BoxCollider2D` trigger matching the reserved world-space rectangle **1.6 × 2.2** centered at **(24.5, 1.1, 0)**. Use local size **(1, 1)** and zero offset with the marker's existing scale. Keep the marker's visual, transform, and the rest of the room layout as authored. The trigger supplies no support or obstruction.

Assign the room's `EnvironmentalDeath` and completion panel as explicit Inspector references. Resolve `PlayerController`, the dynamic `Rigidbody2D`, and the player's solid collider on that assigned player. Check overlap between the actual exit trigger and that exact collider in the normal fixed loop. The explicit pair excludes other colliders and also handles initial or persistent overlap. A living player may qualify on the ground or in the air.

Evaluate at order **−150**, after `EnvironmentalDeath` at −200 and before `PlayerController` at −100. The first eligible sample of overlap commits completion before any further player movement or physics simulation. Death reported by the preceding simulation or fixed-step death check takes precedence over completion. A dead player, disabled player controller, or unsimulated player body cannot complete. Completion does not call the death or restart transition.

Latch public read-only `IsCompleted` once for the room instance. Disable `PlayerController` to clear movement, jumping, and carry. Clear the player's linear and angular velocity and suspend its Rigidbody2D simulation, leaving the living player visible at the completion pose. The existing environmental time controller immediately publishes zero when the player controller becomes unavailable. The platform and blade hold their retained poses from the next physics simulation. Keep the camera and `Time.timeScale` unchanged.

Show the completion panel, then invoke a public cause-free `Completed` notification once. A later consumer can read `IsCompleted`. This gives future room progression a signal while keeping Feature 14's ending local to The Awakening.

Use Unity's existing uGUI on one screen-space overlay Canvas. Center a compact, high-contrast panel over the room view, initially hidden. Use a Canvas Scaler and centered anchors to keep both lines readable at 4:3 and 16:9. Show exactly these lines, with the title larger than the instruction:

**Prototype Complete**

Press R to replay

The panel has no buttons or input handlers. It stays visible until the room unloads. R continues through `ManualRoomRestartInput` and `RoomRestart.RequestRestart()`, including the existing release-before-rearm and duplicate-request handling. A room reload restores the authored player and environment, clears completion, and hides the panel. A coincident R request retains Feature 10's reload behavior and is independent of whether the exit was sampled first.

A missing or invalid scene-local reference, non-trigger exit collider, or invalid player collider disables completion and gives a descriptive, bounded diagnostic. Never stop the player if the configured panel cannot be shown. Intentional disablement is quiet. After correction and re-enablement, check any existing overlap on the next eligible fixed tick. Disabling and re-enabling after completion preserves the latch and visible panel for that room instance.

## Acceptance criteria

1. **Scene wiring and baseline.** Confirm one completion component at the existing doorway, the exact trigger footprint, assigned scene-local references, and an initially hidden overlay. Verify it supplies no support or blocking collision. Compare the remaining geometry, gameplay tuning and camera with Feature 13.
2. **Full traversal and feedback.** Complete the intended start-to-exit route using normal controls. Confirm exactly one completion on the first eligible fixed evaluation of living player overlap. Observe the centered title **Prototype Complete** and instruction **Press R to replay** on the next rendered frame. Check both lines are readable and unclipped at **1920 × 1080** and **1024 × 768**.
3. **Filtering and one-shot behavior.** Verify a player passing above the doorway without collider overlap, an unrelated body or collider inside the doorway, and a dead player cannot complete. Test living initial or persistent overlap and airborne entry. Continue stepping physics and toggle the completion component after a valid completion. Check one notification, a latched state, and a visible panel.
4. **Completion hold and arbitration.** At notification time, check that the player is alive, visible at the detected pose, stationary, and unsimulated with its movement controller disabled. Hold movement and jump for at least one second and verify no position, angle, or input-driven movement changes. After completion from moving environmental states, verify zero multiplier immediately and no subsequent platform or blade displacement. Check fixed camera framing and unchanged `Time.timeScale`. Use a temporary exit-plus-hazard fixture to confirm death takes precedence and only automatic restart follows.
5. **Replay and lifecycle.** Press R after completion and verify one room reload, alive player at authored spawn, enabled controls and simulation, hidden panel, cleared completion latch, and fresh environment timing. Reach the exit again and verify one new notification. Exercise R on the same frame as an eligible overlap and verify only one reload and no completion carried to the replacement room. Exercise missing references and a disabled or misconfigured trigger, then correct them and verify recovery.
6. **Windows standalone.** Build and run a temporary Windows executable using the normal scene list. Complete the shuttle crossing, observe the overlay and stopped state, replay with R, and complete again. Record actual runtime results and remove the temporary build and verification fixtures.
7. **Features 01–13 regressions.** Verify ordinary movement, jumping, passive carry, immediate freezing and smooth resumption, blade behavior, death, automatic restart, manual restart, fixed framing and the intended shuttle route before completion. Confirm `MechanicsTest` is unchanged and excluded from the normal Windows build. Finish with zero unexpected Console errors or warnings.

## Edge cases

- An unrelated collider can overlap the doorway while the player is elsewhere. Only overlap with the assigned player's solid collider qualifies.
- An exit overlap and hazard contact observed for the same simulation step result in death if the −200 death evaluation reports it.
- Holding R across a reload still requires release and a fresh press. Completion introduces no additional replay binding.
- The completion state belongs to the current room instance. A new instance can complete independently.

## Examples

| Situation | Expected result |
|---|---|
| The living player walks into the green doorway | The player and machinery hold, and the completion overlay appears once. |
| A foreign collider passes through the doorway | The room remains in play. |
| The player reaches a test exit overlapping an active hazard | Death and automatic restart take precedence. |
| The player presses R from the completion overlay | The room reloads at spawn with its normal controls and the overlay hidden. |

## Out of scope

Future room progression, additional rooms, final ending narrative, main and pause menus, UI buttons, animations and transitions, final artwork, audio, persistent completion, and unrelated gameplay systems.
