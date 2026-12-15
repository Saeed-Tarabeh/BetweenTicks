using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
[DefaultExecutionOrder(100)]
public sealed class MovingDoor : MonoBehaviour
{
    [SerializeField] private EnvironmentalTimeController environmentalTimeController;
    [SerializeField] private Collider2D playerCollider;
    [SerializeField] private RoomCompletion roomCompletion;
    [SerializeField, Min(0f)] private float liftDistance = 1.25f;
    [SerializeField, Min(0f)] private float speed = 1.5f;
    [SerializeField, Min(0f)] private float openHold = 0.50f;

    private enum Phase { Opening, OpenHold, Closing }

    private Rigidbody2D body;
    private BoxCollider2D panel;
    private float closedY;
    private float openY;
    private float arrivalTolerance;
    private bool capturedOpenPose;
    private Phase phase;
    private bool requestedArrival;
    private double elapsedOpenHold;
    private bool warnedAboutConfiguration;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        panel = GetComponent<BoxCollider2D>();
        closedY = body.position.y;
        CaptureOpenPose();
        StopMotion();
    }

    private void OnDisable() => StopMotion();

    private void FixedUpdate()
    {
        float multiplier = environmentalTimeController != null ? environmentalTimeController.SpeedMultiplier : 0f;
        StepMotion(Time.fixedDeltaTime, multiplier);
    }

    private void StepMotion(float timestep, float multiplier)
    {
        Rigidbody2D playerBody = playerCollider != null ? playerCollider.attachedRigidbody : null;
        // Death and completion suspend player physics before the room changes.
        bool playerStopped = playerBody != null && !playerBody.simulated &&
            playerBody.TryGetComponent(out EnvironmentalDeath death) &&
            (death.IsDead || (roomCompletion != null && roomCompletion.HasCompletedPlayer(death)));
        if (!HasValidConfiguration(playerBody, playerStopped))
        {
            StopMotion();
            if (!warnedAboutConfiguration)
            {
                Debug.LogWarning("MovingDoor requires a simulated kinematic panel with one solid box, an active room time controller with its assigned player collider, and finite travel and hold settings.", this);
                warnedAboutConfiguration = true;
            }
            return;
        }

        warnedAboutConfiguration = false;

        if (playerStopped)
        {
            StopMotion();
            return;
        }

        // Only the completed physics pose can confirm a requested arrival.
        float position = body.position.y;
        float target = phase == Phase.Opening ? openY : closedY;
        if (requestedArrival && Mathf.Abs(position - target) <= arrivalTolerance)
        {
            phase = phase == Phase.Opening ? Phase.OpenHold : Phase.Opening;
            elapsedOpenHold = 0d;
        }
        requestedArrival = false;

        if (multiplier <= 0f)
        {
            StopMotion();
            return;
        }

        double environmentalStep = (double)timestep * multiplier;
        if (phase == Phase.OpenHold)
        {
            // Allow for float representation error at fixed-step duration boundaries.
            if (elapsedOpenHold < openHold - 1e-6d * openHold)
            {
                elapsedOpenHold += environmentalStep;
                StopMotion();
                return;
            }
            phase = Phase.Closing;
        }

        target = phase == Phase.Opening ? openY : closedY;
        float remaining = target - position;
        float budget = (float)(speed * environmentalStep);
        float displacement = Mathf.Clamp(remaining, -budget, budget);
        if (PlayerMayMeetPanel(playerBody, displacement, timestep))
        {
            StopMotion();
            return;
        }

        requestedArrival = Mathf.Abs(remaining) <= budget;
        body.linearVelocity = new Vector2(0f, displacement / timestep);
    }

    private void CaptureOpenPose()
    {
        float candidate = closedY + liftDistance;
        if (float.IsFinite(candidate) && candidate > closedY)
        {
            openY = candidate;
            arrivalTolerance = Mathf.Min(0.00001f, (openY - closedY) * 0.01f);
            capturedOpenPose = true;
        }
    }

    private bool HasValidConfiguration(Rigidbody2D playerBody, bool playerStopped)
    {
        if (!capturedOpenPose)
            CaptureOpenPose();

        return capturedOpenPose && float.IsFinite(liftDistance) && liftDistance > 0f &&
            float.IsFinite(speed) && speed > 0f && float.IsFinite(openHold) && openHold >= 0f &&
            body != null && body.simulated && body.bodyType == RigidbodyType2D.Kinematic &&
            body.constraints == RigidbodyConstraints2D.FreezeRotation &&
            body.interpolation == RigidbodyInterpolation2D.None && body.attachedColliderCount == 1 &&
            panel != null && panel.enabled && !panel.isTrigger && panel.attachedRigidbody == body &&
            environmentalTimeController != null && environmentalTimeController.isActiveAndEnabled &&
            environmentalTimeController.gameObject.scene == gameObject.scene &&
            playerCollider != null && playerCollider.enabled && !playerCollider.isTrigger &&
            playerCollider.gameObject.activeInHierarchy && playerCollider.gameObject.scene == gameObject.scene &&
            playerBody != null && playerBody != body &&
            playerBody.bodyType == RigidbodyType2D.Dynamic && environmentalTimeController.ControlsPlayerBody(playerBody) &&
            HasUsableBounds(panel.bounds) &&
            (playerStopped || (playerBody.simulated && HasUsableBounds(playerCollider.bounds)));
    }

    private bool PlayerMayMeetPanel(Rigidbody2D playerBody, float displacement, float timestep)
    {
        Bounds panelBounds = panel.bounds;
        Bounds playerBounds = playerCollider.bounds;
        Vector2 velocityTravel = playerBody.linearVelocity * timestep;
        Vector2 gravityTravel = Physics2D.gravity * (playerBody.gravityScale * timestep * timestep);
        // Include interrupted travel (for example, the floor can cancel downward gravity).
        Vector2 playerMin = (Vector2)playerBounds.min + Vector2.Min(Vector2.zero, velocityTravel) +
            Vector2.Min(Vector2.zero, gravityTravel);
        Vector2 playerMax = (Vector2)playerBounds.max + Vector2.Max(Vector2.zero, velocityTravel) +
            Vector2.Max(Vector2.zero, gravityTravel);

        float clearance = 2f * Physics2D.defaultContactOffset;
        if ((playerBody.constraints & RigidbodyConstraints2D.FreezeRotation) == 0)
        {
            float radius = Vector2.Distance(playerBody.worldCenterOfMass, playerBounds.center) +
                ((Vector2)playerBounds.extents).magnitude;
            clearance += radius * Mathf.Abs(playerBody.angularVelocity) * Mathf.Deg2Rad * timestep;
        }

        // Use the full swept bounds in both directions, including existing overlap and edge contact.
        if (!IsFinite(playerMin) || !IsFinite(playerMax) || !float.IsFinite(clearance))
            return true;

        return !(panelBounds.max.x + clearance < playerMin.x ||
            panelBounds.min.x - clearance > playerMax.x ||
            panelBounds.max.y + Mathf.Max(0f, displacement) + clearance < playerMin.y ||
            panelBounds.min.y + Mathf.Min(0f, displacement) - clearance > playerMax.y);
    }

    private static bool HasUsableBounds(Bounds bounds) =>
        IsFinite(bounds.min) && IsFinite(bounds.max) && bounds.size.x > 0f && bounds.size.y > 0f;

    private static bool IsFinite(Vector2 value) => float.IsFinite(value.x) && float.IsFinite(value.y);

    private void StopMotion()
    {
        if (body != null && body.bodyType == RigidbodyType2D.Kinematic)
            body.linearVelocity = Vector2.zero;
    }
}
