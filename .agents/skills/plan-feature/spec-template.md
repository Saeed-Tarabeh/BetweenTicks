# Feature [number] — [Feature name]

## Goal

[Describe the player-facing outcome and the feature's role in the approved milestone.]

## Feature behavior

[Describe what happens from setup and initial state through player actions, state changes, and reset where applicable. Name the scene, objects, and owning components. Explain the chosen technical approach and why it fits the existing architecture.]

[Use a table like this when the feature has authored settings. Record approved values, units, and references.]

| Field or object | Configuration |
|---|---|
| [Inspector field or scene object] | [Value, units, or reference] |

[Describe relevant interactions with player control, environmental time, collisions, death, completion, and restart. Specify ordering or same-tick behavior where it affects the outcome.]

## Acceptance criteria

[Name the scene, setup, and measurement method for the checks below. Specify any temporary settings or fixtures to restore afterward.]

1. **[Setup and wiring].** [Inspect the required objects, references, and settings. State what should be present.]
2. **[Main behavior].** [Give the action and expected visible or measurable result, including tolerances where relevant.]
3. **[Edge case or regression].** [Give the setup and action. State the expected outcome and which existing behavior must still pass.]

## Edge cases

- [Boundary, conflicting event, or invalid setup and its expected behavior.]

## Examples

| Situation | Expected result |
|---|---|
| [Concrete player action or scene state] | [Observable outcome] |

## Out of scope

[List work deferred to other features or milestones. Name approved behavior this feature must preserve where relevant.]
