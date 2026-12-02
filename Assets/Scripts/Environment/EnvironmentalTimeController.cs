using UnityEngine;

[DefaultExecutionOrder(0)]
public sealed class EnvironmentalTimeController : MonoBehaviour
{
    [SerializeField] private PlayerController player;

    private bool isRunning;

    // Disabling the player clears its published ground support until its next tick.
    public bool IsRunning => isRunning && isActiveAndEnabled &&
        player != null && player.isActiveAndEnabled && player.IsGrounded;

    private void OnEnable()
    {
        if (player == null)
            Debug.LogWarning("EnvironmentalTimeController needs a PlayerController reference. Environmental time will remain frozen.", this);
    }

    private void OnDisable()
    {
        isRunning = false;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        isRunning = false;
    }
#endif

    private void FixedUpdate()
    {
        isRunning = player != null && player.isActiveAndEnabled &&
            player.IsGrounded && !player.HasHorizontalInput;
    }
}
