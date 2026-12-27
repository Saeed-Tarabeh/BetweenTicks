using UnityEngine;

// RoomArtwork drives this after simulation. RoomScenery owns every generated visual.
internal sealed class TimeArtwork
{
    private readonly RoomScenery scenery;
    private readonly SpriteRenderer backdrop;
    private readonly Transform actor;
    private readonly Vector3 standing;
    private readonly Color original;
    private readonly SpriteRenderer pulse;
    private readonly Transform[] dust = new Transform[96];
    private const float PulseDuration = .24f;
    private const float LandingDuration = .12f;
    private float pulseTime, landingTime;
    private bool flowing, airborne, seenGround;

    public TimeArtwork(RoomScenery scenery, SpriteRenderer backdrop, SpriteRenderer automaton)
    {
        this.scenery = scenery;
        this.backdrop = backdrop;
        original = backdrop.color;
        actor = automaton.transform;
        standing = actor.localScale;
        pulse = scenery.Effect(ClockworkPart.Pulse, 15);
        pulse.enabled = false;

        // Fixed world positions. Keep the distribution independent of gameplay randomness.
        var random = new System.Random(scenery.Seed);
        Bounds area = backdrop.bounds;
        for (int i = 0; i < dust.Length; i++)
        {
            Transform mote = scenery.Effect(ClockworkPart.Dust, -18).transform;
            mote.position = new Vector3(
                Mathf.Lerp(area.min.x, area.max.x, (float)random.NextDouble()),
                Mathf.Lerp(area.min.y, area.max.y, (float)random.NextDouble()), 0f);
            mote.localScale = Vector3.one * (.07f + .025f * (i % 4));
            dust[i] = mote;
        }
    }

    public void Render(EnvironmentalTimeController time, bool grounded, float dt)
    {
        float speed = time.SpeedMultiplier;
        float cold = 1f - speed;
        scenery.SetColdWeight(cold);
        backdrop.color = Color.Lerp(original, new Color32(128, 184, 201, 255), .22f * cold);

        if (flowing && time.State == EnvironmentalTimeController.ResumptionState.Frozen)
        {
            pulseTime = PulseDuration;
            pulse.transform.position = actor.position;
        }
        flowing = speed > 0f;
        pulse.enabled = pulseTime > 0f;
        if (pulse.enabled)
        {
            float remaining = pulseTime / PulseDuration;
            pulse.transform.localScale = Vector3.one * Mathf.Lerp(5f, 1.6f, remaining);
            pulse.color = new Color(1f, 1f, 1f, .55f * remaining);
            pulseTime -= dt;
        }

        if (flowing)
        {
            Bounds area = backdrop.bounds;
            for (int i = 0; i < dust.Length; i++)
            {
                Vector3 point = dust[i].position;
                point.y += (.09f + .035f * (i % 5)) * speed * dt;
                if (point.y > area.max.y) point.y -= area.size.y;
                dust[i].position = point;
            }
        }

        if (grounded && airborne && seenGround)
            landingTime = LandingDuration;
        seenGround |= grounded;
        airborne = !grounded;
        if (!grounded) landingTime = 0f;
        Squash(.06f * landingTime / LandingDuration);
        landingTime = Mathf.Max(0f, landingTime - dt);
    }

    private void Squash(float amount)
    {
        actor.localScale = Vector3.Scale(standing, new Vector3(1f + amount, 1f - amount, 1f));
        actor.localPosition = Vector3.down * (.5f * amount);
    }

    public void Reset()
    {
        flowing = airborne = seenGround = false;
        pulseTime = landingTime = 0f;
        pulse.enabled = false;
        Squash(0f);
    }
}
