using System;

public sealed class EnvironmentalTimeResumption
{
    private double graceElapsed;
    private double accelerationElapsed;

    public float SpeedMultiplier { get; private set; }
    public bool IsInGracePeriod { get; private set; }

    public void Step(bool playerAvailable, bool grounded, bool hasHorizontalInput,
        float stepSeconds, float graceSeconds, float accelerationSeconds)
    {
        if (!playerAvailable || !grounded || hasHorizontalInput)
        {
            Reset();
            return;
        }

        if (!ReachedDuration(graceElapsed, graceSeconds))
        {
            graceElapsed += stepSeconds;
            IsInGracePeriod = true;
            return;
        }

        IsInGracePeriod = false;
        if (SpeedMultiplier == 1f)
            return;

        accelerationElapsed += stepSeconds;
        if (ReachedDuration(accelerationElapsed, accelerationSeconds))
        {
            SpeedMultiplier = 1f;
            return;
        }

        double progress = accelerationElapsed / accelerationSeconds;
        // Keep partial samples within the accelerating range after float rounding.
        SpeedMultiplier = Math.Clamp((float)(progress * progress * (3d - 2d * progress)),
            float.Epsilon, 0.99999994f);
    }

    public void Reset()
    {
        graceElapsed = 0d;
        accelerationElapsed = 0d;
        SpeedMultiplier = 0f;
        IsInGracePeriod = false;
    }

    // Allow for float representation error at intended fixed-step boundaries.
    private static bool ReachedDuration(double elapsed, float duration) =>
        elapsed >= duration - 1e-6d * duration;
}
