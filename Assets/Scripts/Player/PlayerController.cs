using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField, Min(0f)] private float movementSpeed = 5f;

    private Rigidbody2D body;
    private InputAction keyboardMove;

    public float EffectiveHorizontalInput => keyboardMove.ReadValue<Vector2>().x;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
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
        body.linearVelocityX = EffectiveHorizontalInput * movementSpeed;
    }
}
