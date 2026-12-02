using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
[DefaultExecutionOrder(100)]
public sealed class MovingPlatform : MonoBehaviour
{
    [SerializeField] private EnvironmentalTimeController environmentalTimeController;
    [SerializeField] private Vector2 travelOffset;
    [SerializeField, Min(0f)] private float speed = 1.5f;

    private Rigidbody2D body;
    private BoxCollider2D solidCollider;
    private Vector2 start;
    private Vector2 destination;
    private float arrivalTolerance;
    private bool headingToDestination = true;
    private bool arrivalStepRequested;
    private bool warnedAboutConfiguration;

    internal bool CanCarryPassengers => isActiveAndEnabled && HasValidMotionConfiguration();

    internal Vector2 PassengerVelocity => body.linearVelocity;

    internal Rigidbody2D PassengerBody => body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        solidCollider = GetComponent<BoxCollider2D>();
        start = body != null ? body.position : (Vector2)transform.position;
        destination = start + travelOffset;
        arrivalTolerance = Mathf.Min(0.00001f, Vector2.Distance(start, destination) * 0.01f);
    }

    private void OnEnable()
    {
        warnedAboutConfiguration = false;
        if (!HasValidMotionConfiguration() || environmentalTimeController == null)
        {
            WarnOnce("Assign the scene's Environmental Time Controller before enabling MovingPlatform.");
            StopMotion();
        }
    }

    private void OnDisable()
    {
        StopMotion();
    }

    private void FixedUpdate()
    {
        if (!HasValidMotionConfiguration())
        {
            StopMotion();
            return;
        }

        Vector2 position = body.position;
        Vector2 target = headingToDestination ? destination : start;
        // Read the completed physics pose before issuing this tick's velocity.
        if (arrivalStepRequested && Vector2.Distance(position, target) <= arrivalTolerance)
        {
            headingToDestination = !headingToDestination;
            target = headingToDestination ? destination : start;
        }
        arrivalStepRequested = false;

        float multiplier = environmentalTimeController != null ? environmentalTimeController.SpeedMultiplier : 0f;
        if (multiplier == 0f ||
            speed == 0f || start.Equals(destination))
        {
            StopMotion();
            return;
        }

        Vector2 remaining = target - position;
        float distance = remaining.magnitude;
        float step = speed * Time.fixedDeltaTime * multiplier;
        arrivalStepRequested = distance <= step;
        Vector2 displacement = arrivalStepRequested ? remaining : remaining * (step / distance);
        body.linearVelocity = displacement / Time.fixedDeltaTime;
    }

    private bool HasValidMotionConfiguration()
    {
        if (body == null || body.bodyType != RigidbodyType2D.Kinematic || !body.simulated ||
            body.constraints != RigidbodyConstraints2D.FreezeRotation)
        {
            WarnOnce("MovingPlatform requires a simulated kinematic Rigidbody2D with only Z rotation locked.");
            return false;
        }

        if (solidCollider == null || !solidCollider.enabled || solidCollider.isTrigger ||
            solidCollider.attachedRigidbody != body ||
            !IsFinite(solidCollider.size) || solidCollider.size.x <= 0f || solidCollider.size.y <= 0f)
        {
            WarnOnce("MovingPlatform requires an enabled, non-trigger BoxCollider2D with positive size on its Rigidbody2D.");
            return false;
        }

        if (!float.IsFinite(speed) || speed < 0f || !IsFinite(travelOffset) ||
            !IsFinite(start) || !IsFinite(destination) || !float.IsFinite(Vector2.Distance(start, destination)))
        {
            WarnOnce("MovingPlatform requires a finite path and a finite, non-negative Speed.");
            return false;
        }

        return true;
    }

    private void StopMotion()
    {
        if (body != null && body.bodyType == RigidbodyType2D.Kinematic)
            body.linearVelocity = Vector2.zero;
    }

    private void WarnOnce(string message)
    {
        if (warnedAboutConfiguration)
            return;

        Debug.LogWarning(message, this);
        warnedAboutConfiguration = true;
    }

    private static bool IsFinite(Vector2 value)
    {
        return float.IsFinite(value.x) && float.IsFinite(value.y);
    }

    private void OnDrawGizmosSelected()
    {
        bool useCapturedPath = Application.isPlaying && body != null;
        Vector3 from = useCapturedPath ? (Vector3)start : transform.position;
        Vector3 to = useCapturedPath ? (Vector3)destination : from + (Vector3)travelOffset;
        if (!IsFinite(from) || !IsFinite(to))
            return;

        from.z = to.z = transform.position.z;
        Gizmos.color = new Color(1f, 0.55f, 0.15f);
        Gizmos.DrawLine(from, to);
        Gizmos.DrawWireSphere(from, 0.08f);
        Gizmos.DrawWireSphere(to, 0.08f);
    }
}
