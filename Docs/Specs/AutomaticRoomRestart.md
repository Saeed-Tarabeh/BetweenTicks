# Feature 10 — Automatic Room Restart

## Goal

Restart the current room after environmental death so the player can retry from the authored spawn with the room restored to its initial state.

## Feature behavior

Add one scene-owned `RoomRestart` component on a dedicated root in `MechanicsTest`. Assign the scene player's `EnvironmentalDeath` explicitly in the Inspector. Subscribe to `Died` on enable, then check `IsDead` so a death that already happened queues the same request. Unsubscribe from the exact bound instance on disable. Re-enabling binds once and checks the latch again. Each reloaded room owns a fresh restart component and player reference.

Expose a parameterless `RequestRestart()` entry point for `Died` and future manual restart callers. An enabled component accepts at most one request while a restart is queued or loading. The request only queues work, so a death reported during a physics callback cannot start a scene load inside that callback. Start the load in the next available `Update`, with no intentional delay, to match the HLD's immediate retry. Disabling the component before dispatch clears the queue. A dispatched load continues if the component is disabled, and its in-flight guard remains set.

Reload the restart component's own saved scene with a single-scene async load. Resolve the exact scene by its saved path. For scenes included in the effective build scene list, use Unity's runtime scene loader. In Editor Play Mode, use the Editor-only async scene loader for a saved scene excluded from that list. This lets `MechanicsTest` stay excluded and keeps UnityEditor APIs out of Windows builds. This feature assumes one gameplay room scene loaded at a time.

Scene reload restores the authored room through normal component initialization. In `MechanicsTest`, the player starts at (−4, 0.5), the moving platform starts at (−8, 1.3) heading toward its authored destination, and the blade starts horizontal at (8, 4.8). Sample these before the first simulated step when verifying. Death, movement, queued jump, and passenger state start fresh. Held keys follow ordinary startup input behavior. The player has its authored input, movement, gravity, simulation, and collision settings. Environmental time starts at zero and runs the existing grace and ramp sequence from the first eligible grounded idle tick. `Time.timeScale` stays unchanged.

Warn once per enable for a missing or invalid same-room death reference. Automatic detection resumes when correctly wired and re-enabled. A direct restart request can still reload a valid room. If the scene cannot be resolved or the load cannot start, issue a descriptive diagnostic, release the request guard, and leave the room in its current state. A failed automatic restart therefore leaves the Feature 09 stopped state intact. A later explicit request may retry. Do not retry automatically each frame.

## Acceptance criteria

1. **Wiring and baseline.** Confirm one scene-owned restart component with the assigned death reference. Enter `MechanicsTest` with the existing scene list and verify that a safe spawn does not request a restart.
2. **Automatic restart and timing.** Die by hazard and by falling at or below the boundary. Observe one request and one async load per death. Confirm the load starts in `Update` after the death callback has completed and has no added delay. Include a physics-trigger callback and a fall detected in the fixed loop.
3. **Late subscription and duplicate requests.** Temporarily disable the restart component, let the player die, then re-enable it. Confirm one reload from `IsDead`. Combine simultaneous hazards and explicit calls to `RequestRestart()` before dispatch and during loading. Confirm one load. Exercise disablement before dispatch and re-enable after death. Also call the entry point on a living player without adding an input binding.
4. **Fresh player.** Sample the replacement player's authored pose and configuration before simulation. Verify an alive state, ordinary grounding, walking and reversal, opposing input, jumping and landing, gravity, and solid collision response. Include a previous death during passive carry and verify the replacement has no inherited carrier, velocity, or queued jump.
5. **Fresh environment.** Restart after the platform has reversed and the blade has rotated away from its authored angle. Verify their initial poses and the platform's initial direction. On the replacement room's default idle sequence, confirm multiplier zero at startup and on eligible ticks 1–3, approximately 0.004672 on tick 4, and 1 on tick 28.
6. **Repeatability and failure handling.** Complete at least five consecutive retries across hazard and fall cases. Confirm fresh scene references, one load per death, and no stale subscriptions. Exercise a missing death reference and a controlled load-start failure. Verify bounded diagnostics, no automatic retry loop, and a successful request after correction.
7. **Editor and Windows.** Verify Editor Play Mode with `MechanicsTest` excluded from the shared scene list. Build a temporary Windows test player with `MechanicsTest` included in a test-only scene list, and verify both hazard and fall restart using the runtime loader. Restore the original build configuration and remove temporary fixtures and verification instrumentation.
8. **Features 01–09 regressions.** Verify solid geometry, movement, jumping, grounding, independent physics, immediate environmental freeze and smooth resumption, platform motion and carry, blade rotation, and one-shot death detection before restart. Confirm the saved spawn, geometry, camera, hazard authoring, and physics settings are preserved. Finish with zero unexpected Console errors or warnings.

## Edge cases

- The player may already be dead when the listener binds. Checking the latch after subscribing covers that case.
- A held key remains physical input across a reload. Pending actions from the old room are discarded with that room.
- The authored spawn must clear active hazards and sit above the fall boundary. An invalid spawn can die again on every reload. Catch it in the safe-spawn check and correct the scene setup.
- A room without a saved scene path cannot be reloaded by this feature.

## Examples

| Situation | Expected result |
|---|---|
| The player touches a frozen blade | Death stops the player, then the current room reloads as soon as Unity can load it. |
| The player dies before the restart component subscribes | The listener reads `IsDead` and queues one restart. |
| Multiple restart requests arrive during one load | One room load completes and the new room can accept a future request. |
| `MechanicsTest` is excluded from the Windows scene list | It reloads in Editor Play Mode through the Editor-only scene loader. |

## Out of scope

Manual restart input or UI, configurable delay, death animation, transitions, audio, checkpoints, additive loading, multi-room scene management, persistent restart services, and manual per-object reset.
