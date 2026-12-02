using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-200)]
public sealed class EnvironmentalDeath : MonoBehaviour
{
    [SerializeField] private float fallDeathY = -4f;

    private readonly List<Collider2D> overlaps = new(8);
    private readonly ContactFilter2D hazardFilter = new() { useTriggers = true };
    private PlayerController player;
    private Rigidbody2D body;
    private Collider2D playerCollider;
    private bool warnedAboutPlayer;
    private bool warnedAboutBody;
    private bool warnedAboutCollider;
    private bool warnedAboutBoundary;

    public bool IsDead { get; private set; }
    public event Action Died;

    private void FixedUpdate()
    {
        if (!CanDetectDeath())
            return;

        bool validBoundary = float.IsFinite(fallDeathY);
        ReportInvalid(!validBoundary, ref warnedAboutBoundary,
            "EnvironmentalDeath requires a finite Fall Death Y.");
        if (validBoundary && body.position.y <= fallDeathY)
        {
            Die();
            return;
        }

        if (!CanDetectHazards())
            return;

        int count = playerCollider.Overlap(hazardFilter, overlaps);
        for (int i = 0; i < count; i++)
        {
            if (!IsHazard(overlaps[i]))
                continue;

            overlaps.Clear();
            Die();
            return;
        }

        overlaps.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other) => DetectTrigger(other);

    private void OnTriggerStay2D(Collider2D other) => DetectTrigger(other);

    private void DetectTrigger(Collider2D other)
    {
        if (CanDetectDeath() && CanDetectHazards() && IsHazard(other))
            Die();
    }

    private bool CanDetectDeath()
    {
        if (IsDead || !isActiveAndEnabled)
            return false;

        if (player == null)
            TryGetComponent(out player);
        if (body == null)
            TryGetComponent(out body);

        bool invalidBody = body == null || body.bodyType != RigidbodyType2D.Dynamic;
        ReportInvalid(player == null, ref warnedAboutPlayer,
            "EnvironmentalDeath requires a PlayerController on the same GameObject.");
        ReportInvalid(invalidBody, ref warnedAboutBody,
            "EnvironmentalDeath requires a dynamic Rigidbody2D on the same GameObject.");

        return player != null && player.isActiveAndEnabled && !invalidBody && body.simulated;
    }

    private bool CanDetectHazards()
    {
        if (playerCollider == null)
            TryGetComponent(out playerCollider);

        bool invalidCollider = playerCollider == null || playerCollider.isTrigger ||
            playerCollider.attachedRigidbody != body ||
            (playerCollider.enabled && playerCollider.shapeCount == 0);
        ReportInvalid(invalidCollider, ref warnedAboutCollider,
            "EnvironmentalDeath requires a solid Collider2D with a valid shape on the player's Rigidbody2D.");

        return !invalidCollider && playerCollider.enabled;
    }

    private static bool IsHazard(Collider2D other) =>
        other != null && other.isActiveAndEnabled && other.isTrigger &&
        other.gameObject.tag == "Hazard" &&
        (other.attachedRigidbody == null || other.attachedRigidbody.simulated);

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;
        player.enabled = false;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.simulated = false;
        Died?.Invoke();
    }

    private void ReportInvalid(bool invalid, ref bool warned, string message)
    {
        if (invalid && !warned)
            Debug.LogWarning(message, this);

        warned = invalid;
    }
}
