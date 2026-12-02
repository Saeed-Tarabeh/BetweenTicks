using UnityEngine;

[DefaultExecutionOrder(0)]
public sealed class EnvironmentalTimeController : MonoBehaviour
{
    public enum ResumptionState
    {
        Frozen,
        GracePeriod,
        Accelerating,
        FullSpeed
    }

    [SerializeField] private PlayerController player;
    [SerializeField] private float idleGracePeriod = 0.06f;
    [SerializeField] private float accelerationDuration = 0.50f;

    private PlayerController evaluatedPlayer;
    private uint evaluatedPlayerDisableCount;
    private float evaluatedGracePeriod;
    private float evaluatedAccelerationDuration;
    private bool settingsChanged;
    private bool warnedAboutTiming;
    private double graceElapsed;
    private double accelerationElapsed;
    private float speedMultiplier;
    private ResumptionState state;

    public float SpeedMultiplier => HasCurrentEvaluation ? speedMultiplier : 0f;
    public ResumptionState State => HasCurrentEvaluation ? state : ResumptionState.Frozen;

    private bool HasCurrentEvaluation => isActiveAndEnabled && PlayerIsAvailable &&
        player.DisableCount == evaluatedPlayerDisableCount && !settingsChanged && MatchesEvaluation();

    private bool PlayerIsAvailable => player != null && player.isActiveAndEnabled;

    private void OnEnable()
    {
        ResetResumption();
        if (player == null)
            Debug.LogWarning("EnvironmentalTimeController needs a PlayerController reference. Environmental time will remain frozen.", this);
    }

    private void OnDisable()
    {
        ResetResumption();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Serialized Inspector changes bypass normal C# setters. Latch the
        // interruption even if the original values return before FixedUpdate.
        if (!MatchesEvaluation())
            settingsChanged = true;
    }
#endif

    private void FixedUpdate()
    {
        uint disableCount = PlayerIsAvailable ? player.DisableCount : 0;
        if (settingsChanged || !MatchesEvaluation() || disableCount != evaluatedPlayerDisableCount)
            ResetResumption();

        evaluatedPlayer = player;
        evaluatedPlayerDisableCount = disableCount;
        evaluatedGracePeriod = idleGracePeriod;
        evaluatedAccelerationDuration = accelerationDuration;
        settingsChanged = false;

        if (!IsValidDuration(idleGracePeriod) || !IsValidDuration(accelerationDuration))
        {
            ResetResumption();
            if (!warnedAboutTiming)
            {
                Debug.LogWarning("EnvironmentalTimeController requires finite, non-negative Idle Grace Period and Acceleration Duration values. Environmental time will remain frozen.", this);
                warnedAboutTiming = true;
            }
            return;
        }

        warnedAboutTiming = false;
        if (!PlayerIsAvailable || !player.IsGrounded || player.HasHorizontalInput)
        {
            ResetResumption();
            return;
        }

        double step = Time.fixedDeltaTime;
        if (!ReachedDuration(graceElapsed, idleGracePeriod))
        {
            graceElapsed += step;
            state = ResumptionState.GracePeriod;
            return;
        }

        if (state == ResumptionState.FullSpeed)
            return;

        accelerationElapsed += step;
        if (ReachedDuration(accelerationElapsed, accelerationDuration))
        {
            speedMultiplier = 1f;
            state = ResumptionState.FullSpeed;
            return;
        }

        double progress = accelerationElapsed / accelerationDuration;
        // Keep the published float in the accelerating range until the
        // duration boundary, even if the sample itself rounds to 0 or 1.
        speedMultiplier = Mathf.Clamp((float)(progress * progress * (3d - 2d * progress)),
            float.Epsilon, 0.99999994f);
        state = ResumptionState.Accelerating;
    }

    private bool MatchesEvaluation() => ReferenceEquals(player, evaluatedPlayer) &&
        idleGracePeriod.Equals(evaluatedGracePeriod) &&
        accelerationDuration.Equals(evaluatedAccelerationDuration);

    private static bool IsValidDuration(float duration) => float.IsFinite(duration) && duration >= 0f;

    // The serialized durations and fixed timestep originate as floats. Allow
    // their representation error at intended boundaries, using double sums.
    private static bool ReachedDuration(double elapsed, float duration) =>
        elapsed >= duration - 1e-6d * duration;

    private void ResetResumption()
    {
        graceElapsed = 0d;
        accelerationElapsed = 0d;
        speedMultiplier = 0f;
        state = ResumptionState.Frozen;
    }
}
