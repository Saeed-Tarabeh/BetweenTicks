# Feature 08.5 — Environmental Time Smoothing

## Goal

Keep brief direction changes from nudging environmental objects. Resume environmental motion gradually during intentional grounded stillness, while preserving immediate freezes and independent player physics.

## Feature behavior

`EnvironmentalTimeController` owns all resumption progress and publishes one public read-only `SpeedMultiplier` from 0 to 1 for each fixed tick. Zero holds motion, intermediate values scale it proportionally, and one applies full configured speed. Remove `IsRunning` and migrate all gameplay and Editor callers.

Eligibility requires an available, active and enabled player with qualifying grounded support and zero effective horizontal input. Use the existing player state. Blocked input still counts, opposing directions cancel, and passive carry adds no movement intent. On the tick that detects nonzero effective input, accepted takeoff or airborne state, clear all resumption progress and publish zero.

Expose two private serialized fields in seconds: **Idle Grace Period** (0.06) and **Acceleration Duration** (0.50). The first qualifying evaluation counts as eligible tick 1. For positive grace, publish zero for whole eligible steps until their cumulative duration reaches or exceeds the setting. Start the ramp on the next eligible tick and discard any excess grace time from rounding up. At the end of each ramp step, sample smoothstep `u² × (3 − 2u)`, where `u` is cumulative ramp time divided by Acceleration Duration, clamped to [0, 1]. Publish exactly 1 at the acceleration boundary and thereafter while eligible. Use seconds and a small boundary tolerance for floating-point representation of intended step boundaries. A positive duration shorter than one physics step still occupies one step in its phase. Zero grace starts acceleration on eligible tick 1. Zero acceleration publishes 1 on the first eligible step after grace. Both zero publish 1 on eligible tick 1.

Startup, landing, and environmental controller re-enablement use the same sequence. Expose zero immediately while the controller or player dependency is unavailable or disabled. Reset progress on player disablement, deactivation, destruction or reference change, including disable/re-enable and removal/restoration between fixed ticks. Use simple lifecycle notification or tracking to detect these transitions and release any subscriptions when no longer needed. Keep the time decision inside the environmental controller. Runtime changes to either timing value invalidate progress and restart the sequence at the next eligible tick. Negative, NaN and infinite values hold motion at zero and produce descriptive diagnostics without repeated logging. Preserve invalid authored values and restart after correction. Retain the existing warning for a missing player reference on enable and keep intentional disablement quiet.

| Order | Work |
|---|---|
| −100 | Player refreshes completed-step support, applies horizontal input and processes takeoff. |
| 0 | Environmental controller evaluates the resulting state and publishes the shared multiplier. |
| +100 | Platform and blade consume that tick's multiplier and set velocities. |
| +200 | Passenger transportation uses the platform's actual current-tick velocity once. Unity then simulates both bodies and resolves contacts. |

The moving platform caps travel toward its retained target at Speed × fixed timestep × multiplier, then clamps to the remaining distance. Divide the resulting displacement by the fixed timestep to obtain the velocity command. A zero multiplier commands zero velocity and preserves position. Confirm endpoint arrival from the completed body pose and retain the reversal even if the following tick is held. Depart toward the opposite endpoint on the next positive tick at its scaled step size. Discard unused travel and preserve the captured path.

The blade commands configured signed Angular Speed × multiplier. The actual body angle supplies the phase for the next step. Zero commands zero angular velocity and holds the pose while the tagged trigger remains active. Neither motion component accumulates missed motion. An unavailable controller causes a hold. Disabling an individual motion component clears its velocity immediately. Re-enabling it uses the shared multiplier on its next motion evaluation without resetting the controller.

Preserve completed-step contact-relative grounding, current-tick vertical carry, shortened arrival velocity, ordinary collision response, and departure without inherited platform momentum. Player input, movement, takeoff and gravity stay independent of the multiplier. Keep Unity's normal automatic physics simulation and leave `Time.timeScale` untouched.

The Editor-only custom Inspector keeps the serialized fields visible and shows the actual read-only runtime multiplier and status in Play Mode. Use controller state to display **Frozen** when unavailable, invalid or ineligible, **Grace Period** during eligible stationary grace, **Accelerating** while the multiplier is between zero and one, and **Full Speed** at one. The Inspector uses no separate timing or gameplay evaluation.

## Acceptance criteria

Measure in `MechanicsTest` using Unity's automatic 2D physics loop at the saved 0.02-second fixed timestep. Match tick-labelled pre-simulation state and velocity commands to actual post-simulation `Rigidbody2D` positions, rotations and velocities sampled before the next command. Report measured maxima and failures.

1. **Ownership and order.** Check −100 → 0 → +100 → +200 and verify no project overrides. Verify both motion consumers use the same current-tick read-only multiplier, always in [0, 1]. Confirm no `IsRunning` references remain in gameplay or Editor scripts. Verify the Inspector mirrors the multiplier and all four controller statuses.
2. **Default sequence.** Verify eligible ticks 1–3 publish zero and issue exact zero motion commands. Verify tick 4 publishes 0.004672 and tick 28 publishes 1. Compare every ramp sample with the smoothstep formula. Repeat after startup, qualifying landing, and environmental controller re-enablement.
3. **Tuning and boundaries.** Verify a 0.05-second grace occupies three stationary ticks and a 0.05-second ramp produces 0.352, 0.896 and 1. Test exact boundaries, positive durations below one step, each zero setting separately, both set to zero, and other non-default durations. Change each field during Play Mode and verify the next eligible evaluation starts a fresh sequence. Test negative, NaN and infinite values, bounded diagnostics, preserved authored values and fresh resumption after correction.
4. **Immediate freezes.** Interrupt grace, early and late acceleration, and full speed with effective input and accepted takeoff. Verify zero commands on the affected tick and a fresh sequence after eligibility returns. Include blocked input, airborne input cancellation, ledge support loss, and landing with input held. Test direction-switch gaps and opposing-input overlaps spanning at most three eligible ticks, then sustain opposing input and verify normal resumption.
5. **Availability.** Exercise missing or destroyed references, disabled or inactive player objects, and controller disable/re-enable. Verify immediate zero while unavailable and a fresh sequence on recovery. Exercise player interruptions and reference replacements during grace, acceleration and full speed, including disable/re-enable and removal/restoration wholly between fixed ticks. Verify uninterrupted operation reaches and maintains full speed. Disable and re-enable each motion component during grace, acceleration and full speed and verify the next motion evaluation uses the shared multiplier without restarting it. Preserve existing collision, hazard and diagnostic behavior.
6. **Platform displacement and reversal.** Compare actual per-step displacement to the scaled and clamped vector with error at most **0.00001 units per axis**. Away from endpoints at 1.5 units/s, expect **0.00014016 units** on tick 4 and **0.03 units** on tick 28. Verify zero commands and stationary poses on held steps. Exercise shortened arrivals during acceleration, holds before and after arrival, and reversals in both directions. Verify no overshoot, phase loss, dwell on a positive tick after confirmed arrival, or catch-up.
7. **Blade rotation.** At +90°/s expect **0.0084096°** on tick 4 and **1.8°** on tick 28. Retain at least **1,000 full-speed ticks per direction** at ±90°/s and include ramps, interrupted ramps and a hold of at least **100 consecutive ticks**. Check signed angular velocity and use wraparound-aware angle differences. Compute expected accumulated rotation as signed configured speed × fixed timestep × the sum of actual tick multipliers while the blade can move. Preserve **0.01°** maximum per-step error, **0.1°** maximum accumulated error per direction, **0.001°** maximum held-angle deviation, and **0.001 units per axis** maximum pivot displacement. Verify no catch-up and continued tagged trigger overlap at the occupied pose when held.
8. **Passenger and player regressions.** Complete at least five round trips each at 1.5 units/s on offsets (2.5, 0), (0, 1.5) and (2.5, 1.5), including repeated grace periods, interrupted acceleration and holds around reversals. Verify stable grounding and a single carry contribution from the actual platform velocity. After settling, require relative offset within **0.02 units per axis** and accumulated drift at equivalent endpoint and travel-direction samples of at most **0.01 units per axis**. Compare takeoff and support-loss trajectories with equivalent independent player trajectories to verify no inherited momentum. Confirm unchanged horizontal response, jump height, gravity, grounding, solid collision and permanent geometry. Use the previously approved verification tolerances throughout.
9. **Manual feel and cleanup.** Rapidly alternate A and D with short release gaps and short opposing-input overlaps. Observe stationary environmental objects through brief gaps, normal resumption during sustained opposing input or deliberate idle, and an immediate stop when movement or takeoff returns. Repeat while riding a platform. Restore approved scene settings and remove temporary instrumentation and fixtures.

## Edge cases

- A player spawning above support starts frozen. A rejected jump leaves eligibility governed by the published support and input.
- Qualifying landing with effective horizontal input held stays frozen. A new single direction during grace clears all elapsed idle time.
- A zero-speed or zero-offset platform remains solid with zero carry. A zero-speed blade retains its enabled tagged trigger.
- A platform that arrives just before a hold keeps the confirmed reversal. Passenger support uses completed-step velocities even when the upcoming step is held or reverses.

## Examples

| Situation | Expected result |
|---|---|
| Default timing at 0.02 seconds per tick | Eligible ticks 1–3 hold. Ticks 4–28 sample smoothstep at `u = (tick − 3) / 25`. Tick 4 publishes 0.004672 and tick 28 publishes 1. |
| Two eligible ticks between A release and D detection | The environment remains stationary and D clears the elapsed grace. |
| A and D stay held while grounded | Effective input is zero and the normal sequence reaches full speed. |
| Accepted jump while the platform is accelerating | Both motion commands become zero on that tick and the jump uses the normal takeoff speed. |
| Blade motion is re-enabled while the controller is at full speed | The next blade evaluation commands its configured signed speed from the held angle. |

## Out of scope

Player control retuning, changes to grounding or carry rules, per-object easing, endpoint easing or delays, scene layout changes, global time scaling, player-facing time feedback, death, restart, and moving doors.
