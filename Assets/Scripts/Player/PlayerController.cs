using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerController : MonoBehaviour
{
    private const float MinimumGroundNormalY = 0.7f;

    [SerializeField] private InputActionReference moveAction;
    [SerializeField, Min(0f)] private float movementSpeed = 5f;

    private Rigidbody2D body;
    private Collider2D playerCollider;
    private InputAction keyboardMove;
    private readonly List<ContactPoint2D> contacts = new(8);

    public float EffectiveHorizontalInput => keyboardMove.ReadValue<Vector2>().x;
    public bool IsGrounded { get; private set; }
    public bool HasHorizontalInput => EffectiveHorizontalInput != 0f;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        keyboardMove = moveAction.action.Clone();

        // Keep the shared action intact and retain only its approved horizontal keys here.
        for (int i = 0; i < keyboardMove.bindings.Count; i++)
        {
            InputBinding binding = keyboardMove.bindings[i];
            if (binding.isComposite || binding.path is "<Keyboard>/a" or "<Keyboard>/leftArrow"
                or "<Keyboard>/d" or "<Keyboard>/rightArrow")
                continue;

            keyboardMove.ApplyBindingOverride(i, string.Empty);
        }
    }

    private void OnEnable() => keyboardMove.Enable();

    private void OnDisable() => keyboardMove.Disable();

    private void OnDestroy() => keyboardMove.Dispose();

    private void FixedUpdate()
    {
        IsGrounded = HasGroundSupport();
        body.linearVelocityX = EffectiveHorizontalInput * movementSpeed;
    }

    private bool HasGroundSupport()
    {
        if (playerCollider == null)
            return false;

        int contactCount = playerCollider.GetContacts(contacts);
        for (int i = 0; i < contactCount; i++)
        {
            if (contacts[i].normal.y >= MinimumGroundNormalY)
                return true;
        }

        return false;
    }
}
