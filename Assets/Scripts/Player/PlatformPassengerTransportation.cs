using UnityEngine;

[RequireComponent(typeof(PlayerController))]
[DisallowMultipleComponent]
[DefaultExecutionOrder(200)]
public sealed class PlatformPassengerTransportation : MonoBehaviour
{
    private PlayerController player;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void FixedUpdate()
    {
        player.ApplyPassengerTransportation();
    }
}
