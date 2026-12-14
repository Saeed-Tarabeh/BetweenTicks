using NUnit.Framework;

public sealed class EnvironmentalTimeResumptionTests
{
    [Test]
    public void GroundedIdle_FirstTickStartsGraceAtZero()
    {
        var resumption = new EnvironmentalTimeResumption();

        resumption.Step(true, true, false, 0.02f, 0.06f, 0.50f);

        Assert.That(resumption.SpeedMultiplier, Is.Zero);
        Assert.That(resumption.IsInGracePeriod, Is.True);
    }

    [Test]
    public void DefaultTiming_HoldsThreeTicksThenMatchesAllRampSamples()
    {
        var resumption = new EnvironmentalTimeResumption();
        // Spec samples at u = 1/25 through 25/25.
        float[] rampSamples =
        {
            0.004672f, 0.018176f, 0.039744f, 0.068608f, 0.104000f,
            0.145152f, 0.191296f, 0.241664f, 0.295488f, 0.352000f,
            0.410432f, 0.470016f, 0.529984f, 0.589568f, 0.648000f,
            0.704512f, 0.758336f, 0.808704f, 0.854848f, 0.896000f,
            0.931392f, 0.960256f, 0.981824f, 0.995328f, 1.000000f,
        };

        for (int tick = 1; tick <= 3; tick++)
        {
            Step(resumption);
            Assert.That(resumption.SpeedMultiplier, Is.Zero, $"Eligible tick {tick}");
            Assert.That(resumption.IsInGracePeriod, Is.True, $"Eligible tick {tick}");
        }

        for (int index = 0; index < rampSamples.Length; index++)
        {
            Step(resumption);
            int tick = index + 4;
            Assert.That(resumption.SpeedMultiplier, Is.InRange(0f, 1f), $"Eligible tick {tick}");
            Assert.That(resumption.SpeedMultiplier, Is.EqualTo(rampSamples[index]).Within(0.000001f),
                $"Eligible tick {tick}");
            Assert.That(resumption.IsInGracePeriod, Is.False, $"Eligible tick {tick}");
            if (tick < 28)
                Assert.That(resumption.SpeedMultiplier, Is.GreaterThan(0f).And.LessThan(1f));
        }

        Assert.That(resumption.SpeedMultiplier, Is.EqualTo(1f));
        Step(resumption);
        Assert.That(resumption.SpeedMultiplier, Is.EqualTo(1f));
    }

    [Test]
    public void HorizontalInput_ImmediatelyFreezesAndRestartsFromEveryPhase()
    {
        foreach (int eligibleTicks in new[] { 2, 4, 27, 28 })
        {
            var resumption = new EnvironmentalTimeResumption();
            for (int tick = 0; tick < eligibleTicks; tick++)
                Step(resumption);

            Step(resumption, hasHorizontalInput: true);

            AssertFreshSequence(resumption);
        }
    }

    [Test]
    public void AirborneWithoutInput_HoldsUntilGroundedIdle()
    {
        var resumption = new EnvironmentalTimeResumption();
        for (int tick = 0; tick < 35; tick++)
        {
            Step(resumption, grounded: false);
            Assert.That(resumption.SpeedMultiplier, Is.Zero);
            Assert.That(resumption.IsInGracePeriod, Is.False);
        }

        Step(resumption, hasHorizontalInput: true);
        AssertFreshSequence(resumption);
    }

    [Test]
    public void BecomingAirborne_ImmediatelyFreezesAndRestartsRamp()
    {
        var resumption = new EnvironmentalTimeResumption();
        for (int tick = 0; tick < 10; tick++)
            Step(resumption);
        Assert.That(resumption.SpeedMultiplier, Is.GreaterThan(0f));

        Step(resumption, grounded: false);
        AssertFreshSequence(resumption);
    }

    [Test]
    public void UnavailablePlayer_ImmediatelyFreezesAndRestartsRamp()
    {
        var resumption = new EnvironmentalTimeResumption();
        for (int tick = 0; tick < 10; tick++)
            Step(resumption);
        Assert.That(resumption.SpeedMultiplier, Is.GreaterThan(0f));

        Step(resumption, playerAvailable: false);
        AssertFreshSequence(resumption);
    }

    [Test]
    public void ExplicitReset_ClearsFullSpeedAndRestartsGrace()
    {
        var resumption = new EnvironmentalTimeResumption();
        for (int tick = 0; tick < 28; tick++)
            Step(resumption);
        Assert.That(resumption.SpeedMultiplier, Is.EqualTo(1f));

        resumption.Reset();
        AssertFreshSequence(resumption);
    }

    [Test]
    public void NonAlignedDurations_RoundGraceUpAndDiscardItsExcess()
    {
        var resumption = new EnvironmentalTimeResumption();
        float[] expectedSamples = { 0f, 0f, 0f, 0.352f, 0.896f, 1f };

        foreach (float expected in expectedSamples)
        {
            resumption.Step(true, true, false, 0.02f, 0.05f, 0.05f);
            if (expected == 0f || expected == 1f)
                Assert.That(resumption.SpeedMultiplier, Is.EqualTo(expected));
            else
                Assert.That(resumption.SpeedMultiplier, Is.EqualTo(expected).Within(0.000001f));
        }
    }

    [Test]
    public void SubstepDurations_EachPhaseOccupiesOneTick()
    {
        var resumption = new EnvironmentalTimeResumption();

        resumption.Step(true, true, false, 0.02f, 0.01f, 0.01f);
        Assert.That(resumption.SpeedMultiplier, Is.Zero);
        Assert.That(resumption.IsInGracePeriod, Is.True);

        resumption.Step(true, true, false, 0.02f, 0.01f, 0.01f);
        Assert.That(resumption.SpeedMultiplier, Is.EqualTo(1f));
        Assert.That(resumption.IsInGracePeriod, Is.False);
    }

    [Test]
    public void ZeroGrace_StartsAccelerationOnFirstTick()
    {
        var resumption = new EnvironmentalTimeResumption();

        resumption.Step(true, true, false, 0.02f, 0f, 0.50f);

        Assert.That(resumption.SpeedMultiplier, Is.EqualTo(0.004672f).Within(0.000001f));
        Assert.That(resumption.IsInGracePeriod, Is.False);
    }

    [Test]
    public void ZeroAcceleration_PublishesFullSpeedAfterGrace()
    {
        var resumption = new EnvironmentalTimeResumption();
        for (int tick = 0; tick < 3; tick++)
        {
            resumption.Step(true, true, false, 0.02f, 0.06f, 0f);
            Assert.That(resumption.SpeedMultiplier, Is.Zero);
        }

        resumption.Step(true, true, false, 0.02f, 0.06f, 0f);
        Assert.That(resumption.SpeedMultiplier, Is.EqualTo(1f));
    }

    [Test]
    public void BothDurationsZero_PublishesFullSpeedOnFirstEligibleTick()
    {
        var resumption = new EnvironmentalTimeResumption();

        resumption.Step(true, true, true, 0.02f, 0f, 0f);
        Assert.That(resumption.SpeedMultiplier, Is.Zero);

        resumption.Step(true, true, false, 0.02f, 0f, 0f);
        Assert.That(resumption.SpeedMultiplier, Is.EqualTo(1f));
    }

    private static void AssertFreshSequence(EnvironmentalTimeResumption resumption)
    {
        Assert.That(resumption.SpeedMultiplier, Is.Zero, "Interrupting tick");
        Assert.That(resumption.IsInGracePeriod, Is.False, "Interrupting tick");

        for (int tick = 1; tick <= 3; tick++)
        {
            Step(resumption);
            Assert.That(resumption.SpeedMultiplier, Is.Zero, $"Fresh eligible tick {tick}");
            Assert.That(resumption.IsInGracePeriod, Is.True, $"Fresh eligible tick {tick}");
        }

        Step(resumption);
        Assert.That(resumption.SpeedMultiplier, Is.EqualTo(0.004672f).Within(0.000001f));
        Assert.That(resumption.IsInGracePeriod, Is.False);
    }

    private static void Step(EnvironmentalTimeResumption resumption, bool grounded = true,
        bool hasHorizontalInput = false, bool playerAvailable = true)
    {
        resumption.Step(playerAvailable, grounded, hasHorizontalInput, 0.02f, 0.06f, 0.50f);
    }
}
