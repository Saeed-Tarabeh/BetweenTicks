using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[DefaultExecutionOrder(-100)]
public sealed class PlayerController : MonoBehaviour
{
    private const float MinimumGroundNormalY = 0.7f;
    // Ignore solver jitter up to 0.001 units of separation per default physics step.
    private const float GroundSeparationSpeedTolerance = 0.05f;

    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField, Min(0f)] private float movementSpeed = 5f;
    [SerializeField, Min(0f)] private float jumpSpeed = 6.5f;

    private Rigidbody2D body;
    private Collider2D playerCollider;
    private InputAction keyboardMove;
    private InputAction keyboardJump;
    private bool jumpRequested;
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

        keyboardJump = jumpAction.action.Clone();
        for (int i = 0; i < keyboardJump.bindings.Count; i++)
        {
            if (keyboardJump.bindings[i].path is "<Keyboard>/space" or "<Keyboard>/w" or "<Keyboard>/upArrow")
                continue;

            keyboardJump.ApplyBindingOverride(i, string.Empty);
        }
    }

    private void OnEnable()
    {
        keyboardMove.Enable();
        keyboardJump.performed += OnJumpPressed;
        keyboardJump.Enable();
    }

    private void OnDisable()
    {
        keyboardMove.Disable();
        keyboardJump.performed -= OnJumpPressed;
        keyboardJump.Disable();
        jumpRequested = false;
        IsGrounded = false;
    }

    private void OnDestroy()
    {
        keyboardMove.Dispose();
        keyboardJump.Dispose();
    }

    private void OnJumpPressed(InputAction.CallbackContext context)
    {
        if (IsGrounded)
            jumpRequested = true;
    }

    private void FixedUpdate()
    {
        IsGrounded = HasGroundSupport();
        body.linearVelocityX = EffectiveHorizontalInput * movementSpeed;

        if (!jumpRequested)
            return;

        jumpRequested = false;
        if (!IsGrounded)
            return;

        body.linearVelocityY = jumpSpeed;
        IsGrounded = false;
    }

    private bool HasGroundSupport()
    {
        if (playerCollider == null)
            return false;

        int contactCount = playerCollider.GetContacts(contacts);
        for (int i = 0; i < contactCount; i++)
        {
            ContactPoint2D contact = contacts[i];
            if (contact.normal.y < MinimumGroundNormalY)
                continue;

            Rigidbody2D supportBody = contact.rigidbody == body
                ? contact.otherRigidbody
                : contact.rigidbody;
            Vector2 supportVelocity = supportBody != null
                ? supportBody.GetPointVelocity(contact.point)
                : Vector2.zero;
            Vector2 relativeVelocity = body.GetPointVelocity(contact.point) - supportVelocity;
            if (Vector2.Dot(relativeVelocity, contact.normal) <= GroundSeparationSpeedTolerance)
                return true;
        }

        return false;
    }
}
