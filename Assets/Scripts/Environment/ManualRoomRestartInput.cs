using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

[DisallowMultipleComponent]
public sealed class ManualRoomRestartInput : MonoBehaviour
{
    [SerializeField] private InputActionReference restartAction;

    [SerializeField] private PauseMenuController pauseMenu;

    private readonly List<ButtonControl> heldOnEnable = new();
    private RoomRestart roomRestart;
    private InputAction sourceAction;
    private InputAction restartInput;

    private void OnEnable()
    {
        roomRestart = GetComponent<RoomRestart>();
        if (roomRestart == null)
        {
            Debug.LogWarning("ManualRoomRestartInput requires RoomRestart on the same GameObject.", this);
            return;
        }

        InputAction action = restartAction != null ? restartAction.action : null;
        if (action == null || action.type != InputActionType.Button ||
            action.name != "Restart" || action.actionMap?.name != "Player")
        {
            Debug.LogWarning("ManualRoomRestartInput requires the Player/Restart Button action.", this);
            return;
        }

        if (sourceAction != action)
        {
            restartInput?.Dispose();
            sourceAction = action;
            restartInput = action.Clone();
            restartInput.wantsInitialStateCheck = false;
        }

        // A held key can be reported again as the new room starts receiving input.
        foreach (InputControl control in restartInput.controls)
        {
            if (control is ButtonControl button && button.isPressed)
                heldOnEnable.Add(button);
        }

        if (heldOnEnable.Count != 0)
            InputSystem.onEvent += ObserveRelease;

        restartInput.performed += OnRestartPressed;
        restartInput.Enable();
    }

    private void OnDisable()
    {
        if (heldOnEnable.Count != 0)
        {
            InputSystem.onEvent -= ObserveRelease;
            heldOnEnable.Clear();
        }

        if (restartInput == null)
            return;

        restartInput.performed -= OnRestartPressed;
        restartInput.Disable();
    }

    private void OnDestroy()
    {
        restartInput?.Dispose();
    }

    private void OnRestartPressed(InputAction.CallbackContext context)
    {
        if (roomRestart != null && (pauseMenu == null || !pauseMenu.BlocksGameplayInput) &&
            context.control is ButtonControl button &&
            !heldOnEnable.Contains(button))
            roomRestart.RequestRestart();
    }

    private void ObserveRelease(InputEventPtr eventPtr, InputDevice device)
    {
        if (!eventPtr.IsA<StateEvent>() && !eventPtr.IsA<DeltaStateEvent>())
            return;

        for (int i = heldOnEnable.Count - 1; i >= 0; i--)
        {
            ButtonControl button = heldOnEnable[i];
            if (button.device == device && button.ReadValueFromEvent(eventPtr, out float value) && value == 0f)
                heldOnEnable.RemoveAt(i);
        }

        if (heldOnEnable.Count == 0)
            InputSystem.onEvent -= ObserveRelease;
    }
}
