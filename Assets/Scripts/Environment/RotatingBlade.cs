using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
[DisallowMultipleComponent]
[DefaultExecutionOrder(100)]
public sealed class RotatingBlade : MonoBehaviour
{
    [SerializeField] private EnvironmentalTimeController environmentalTimeController;
    [SerializeField] private float angularSpeed = 90f;

    private Rigidbody2D body;
    private BoxCollider2D bladeTrigger;
    private string lastConfigurationWarning;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bladeTrigger = GetComponent<BoxCollider2D>();
    }

    private void OnEnable()
    {
        lastConfigurationWarning = null;
        StopRotation();
        if (environmentalTimeController == null)
            Debug.LogWarning("Assign the scene's Environmental Time Controller to RotatingBlade.", this);

        HasValidConfiguration();
    }

    private void OnDisable()
    {
        StopRotation();
    }

    private void FixedUpdate()
    {
        if (!HasValidConfiguration() || environmentalTimeController == null ||
            !environmentalTimeController.IsRunning)
        {
            StopRotation();
            return;
        }

        body.angularVelocity = angularSpeed;
    }

    private bool HasValidConfiguration()
    {
        if (body == null || body.bodyType != RigidbodyType2D.Kinematic || !body.simulated ||
            body.constraints != RigidbodyConstraints2D.FreezePosition ||
            body.interpolation != RigidbodyInterpolation2D.None)
        {
            WarnOnce("RotatingBlade requires a simulated kinematic Rigidbody2D with only X and Y position locked and interpolation disabled.");
            return false;
        }

        if (bladeTrigger == null || !bladeTrigger.enabled || !bladeTrigger.isTrigger ||
            bladeTrigger.attachedRigidbody != body || !bladeTrigger.offset.Equals(Vector2.zero) ||
            !float.IsFinite(bladeTrigger.size.x) || !float.IsFinite(bladeTrigger.size.y) ||
            bladeTrigger.size.x <= 0f || bladeTrigger.size.y <= 0f)
        {
            WarnOnce("RotatingBlade requires an enabled, centered BoxCollider2D trigger with positive finite size on its Rigidbody2D.");
            return false;
        }

        if (!float.IsFinite(angularSpeed))
        {
            WarnOnce("RotatingBlade requires a finite Angular Speed.");
            return false;
        }

        lastConfigurationWarning = null;
        return true;
    }

    private void StopRotation()
    {
        if (body != null && body.bodyType != RigidbodyType2D.Static)
            body.angularVelocity = 0f;
    }

    private void WarnOnce(string message)
    {
        if (lastConfigurationWarning == message)
            return;

        lastConfigurationWarning = message;
        Debug.LogWarning(message, this);
    }
}
