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
    private readonly EnvironmentalTimeResumption resumption = new();

    public float SpeedMultiplier => HasCurrentEvaluation ? resumption.SpeedMultiplier : 0f;
    public ResumptionState State
    {
        get
        {
            if (!HasCurrentEvaluation)
                return ResumptionState.Frozen;
            if (resumption.IsInGracePeriod)
                return ResumptionState.GracePeriod;
            if (resumption.SpeedMultiplier == 1f)
                return ResumptionState.FullSpeed;
            return resumption.SpeedMultiplier > 0f ? ResumptionState.Accelerating : ResumptionState.Frozen;
        }
    }

    private bool HasCurrentEvaluation => isActiveAndEnabled && PlayerIsAvailable &&
        player.DisableCount == evaluatedPlayerDisableCount && !settingsChanged && MatchesEvaluation();

    internal bool ControlsPlayerBody(Rigidbody2D body) =>
        player != null && body != null && player.gameObject == body.gameObject;

    private bool PlayerIsAvailable => player != null && player.isActiveAndEnabled;

    private void OnEnable()
    {
        resumption.Reset();
        if (player == null)
            Debug.LogWarning("EnvironmentalTimeController needs a PlayerController reference. Environmental time will remain frozen.", this);
    }

    private void OnDisable()
    {
        resumption.Reset();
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
            resumption.Reset();

        evaluatedPlayer = player;
        evaluatedPlayerDisableCount = disableCount;
        evaluatedGracePeriod = idleGracePeriod;
        evaluatedAccelerationDuration = accelerationDuration;
        settingsChanged = false;

        if (!IsValidDuration(idleGracePeriod) || !IsValidDuration(accelerationDuration))
        {
            resumption.Reset();
            if (!warnedAboutTiming)
            {
                Debug.LogWarning("EnvironmentalTimeController requires finite, non-negative Idle Grace Period and Acceleration Duration values. Environmental time will remain frozen.", this);
                warnedAboutTiming = true;
            }
            return;
        }

        warnedAboutTiming = false;
        bool playerAvailable = PlayerIsAvailable;
        bool grounded = playerAvailable && player.IsGrounded;
        resumption.Step(playerAvailable, grounded, grounded && player.HasHorizontalInput,
            Time.fixedDeltaTime, idleGracePeriod, accelerationDuration);
    }

    private bool MatchesEvaluation() => ReferenceEquals(player, evaluatedPlayer) &&
        idleGracePeriod.Equals(evaluatedGracePeriod) &&
        accelerationDuration.Equals(evaluatedAccelerationDuration);

    private static bool IsValidDuration(float duration) => float.IsFinite(duration) && duration >= 0f;

}
