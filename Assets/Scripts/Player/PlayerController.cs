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

    [SerializeField] private PauseMenuController pauseMenu;

    private Rigidbody2D body;
    private Collider2D playerCollider;
    private InputAction keyboardMove;
    private InputAction keyboardJump;
    private bool jumpRequested;
    private readonly List<ContactPoint2D> contacts = new(8);
    private MovingPlatform carrier;
    private Rigidbody2D previousCarryBody;
    private float previousVerticalCarry;
    private Vector2 solvedCarrierVelocity;
    private bool hasSolvedCarrierVelocity;
    private float horizontalCommand;
    private bool carryPending;

    public float EffectiveHorizontalInput => keyboardMove.ReadValue<Vector2>().x;
    public bool IsGrounded { get; private set; }
    public bool HasHorizontalInput => EffectiveHorizontalInput != 0f;
    internal event System.Action Jumped;
    internal uint DisableCount { get; private set; }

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
        DisableCount++;
        keyboardMove.Disable();
        keyboardJump.performed -= OnJumpPressed;
        keyboardJump.Disable();
        jumpRequested = false;
        IsGrounded = false;
        carrier = null;
        carryPending = false;
    }

    private void OnDestroy()
    {
        keyboardMove.Dispose();
        keyboardJump.Dispose();
    }

    internal void DiscardQueuedJump() => jumpRequested = false;

    private void OnJumpPressed(InputAction.CallbackContext context)
    {
        if (IsGrounded && (pauseMenu == null || !pauseMenu.BlocksGameplayInput))
            jumpRequested = true;
    }

    private void FixedUpdate()
    {
        RefreshGroundSupport();
        RemovePreviousVerticalCarry();
        horizontalCommand = EffectiveHorizontalInput * movementSpeed;
        body.linearVelocityX = horizontalCommand;
        carryPending = carrier != null;

        if (!jumpRequested)
            return;

        jumpRequested = false;
        if (!IsGrounded)
            return;

        body.linearVelocityY = jumpSpeed;
        Jumped?.Invoke();
        IsGrounded = false;
        carrier = null;
        carryPending = false;
    }

    internal void ApplyPassengerTransportation()
    {
        if (!carryPending || !isActiveAndEnabled)
            return;

        carryPending = false;
        if (!IsGrounded || carrier == null || !carrier.CanCarryPassengers)
        {
            carrier = null;
            return;
        }

        Vector2 velocity = carrier.PassengerVelocity;
        body.linearVelocity = new Vector2(horizontalCommand + velocity.x, velocity.y);
        previousVerticalCarry = velocity.y;
        previousCarryBody = carrier.PassengerBody;
    }

    private void OnCollisionEnter2D(Collision2D collision) => CaptureSolvedCarrierVelocity();

    private void OnCollisionStay2D(Collision2D collision) => CaptureSolvedCarrierVelocity();

    private void CaptureSolvedCarrierVelocity()
    {
        if (previousCarryBody == null)
            return;

        // The platform can be stopped between this solved contact and the next support check.
        solvedCarrierVelocity = previousCarryBody.linearVelocity;
        hasSolvedCarrierVelocity = true;
    }

    private void RefreshGroundSupport()
    {
        IsGrounded = false;
        contacts.Clear();
        int contactCount = playerCollider != null ? playerCollider.GetContacts(contacts) : 0;
        MovingPlatform bestCarrier = null;
        float bestNormalY = 0f;
        bool keepCarrier = false;
        for (int i = 0; i < contactCount; i++)
        {
            ContactPoint2D contact = contacts[i];
            if (contact.normal.y < MinimumGroundNormalY)
                continue;

            Rigidbody2D supportBody = contact.rigidbody == body
                ? contact.otherRigidbody
                : contact.rigidbody;
            Vector2 supportVelocity = Vector2.zero;
            if (supportBody != null)
            {
                supportVelocity = hasSolvedCarrierVelocity && supportBody == previousCarryBody
                    ? solvedCarrierVelocity
                    : supportBody.GetPointVelocity(contact.point);
            }
            Vector2 relativeVelocity = body.GetPointVelocity(contact.point) - supportVelocity;
            if (Vector2.Dot(relativeVelocity, contact.normal) > GroundSeparationSpeedTolerance)
                continue;

            IsGrounded = true;
            MovingPlatform platform = supportBody != null ? supportBody.GetComponent<MovingPlatform>() : null;
            if (platform == null)
            {
                carrier = null;
                return;
            }

            if (!platform.CanCarryPassengers)
                continue;

            keepCarrier |= platform == carrier;
            float normalY = contact.normal.y;
            if (bestCarrier == null || normalY > bestNormalY ||
                (normalY == bestNormalY && platform.GetInstanceID() < bestCarrier.GetInstanceID()))
            {
                bestCarrier = platform;
                bestNormalY = normalY;
            }
        }

        if (!keepCarrier)
            carrier = bestCarrier;
    }

    private void RemovePreviousVerticalCarry()
    {
        hasSolvedCarrierVelocity = false;
        Rigidbody2D carryBody = previousCarryBody;
        previousCarryBody = null;
        if (previousVerticalCarry == 0f)
            return;

        // An opposing solid contact can already have stopped the carry in the solver.
        foreach (ContactPoint2D contact in contacts)
        {
            Rigidbody2D other = contact.rigidbody == body ? contact.otherRigidbody : contact.rigidbody;
            if (other != carryBody && contact.normalImpulse > 0f &&
                contact.normal.y * previousVerticalCarry < 0f)
            {
                previousVerticalCarry = 0f;
                return;
            }
        }

        body.linearVelocityY -= previousVerticalCarry;
        previousVerticalCarry = 0f;
    }
}
