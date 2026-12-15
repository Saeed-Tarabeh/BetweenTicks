using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class PauseMenuController : MonoBehaviour
{
    [SerializeField] private InputActionReference pauseAction;
    [SerializeField] private GameObject overlay;
    [SerializeField] private EventSystem eventSystem;
    [SerializeField] private Button resumeButton;
    [SerializeField] private PlayerController player;
    [SerializeField] private RoomRestart roomRestart;

    private InputAction pauseInput;
    private bool paused;
    private float previousTimeScale;
    private int resumedFrame = -1;

    internal bool IsPaused => paused;
    internal event Action PauseChanged;

    internal bool BlocksGameplayInput => paused || resumedFrame == Time.frameCount;

    private void OnEnable()
    {
        pauseInput = pauseAction.action.Clone();
        pauseInput.performed += Toggle;
        pauseInput.Enable();
    }

    private void OnDisable()
    {
        pauseInput.performed -= Toggle;
        pauseInput.Dispose();
        RestoreGameplay();
    }

    private void Toggle(InputAction.CallbackContext context)
    {
        if (roomRestart.IsTransitionPending)
            return;

        if (paused)
        {
            Resume();
            return;
        }

        previousTimeScale = Time.timeScale;
        paused = true;
        player.DiscardQueuedJump();
        Time.timeScale = 0f;
        overlay.SetActive(true);
        eventSystem.SetSelectedGameObject(resumeButton.gameObject);
        PauseChanged?.Invoke();
    }

    public void Resume()
    {
        if (!roomRestart.IsTransitionPending)
            RestoreGameplay();
    }

    public void RestartRoom()
    {
        if (paused && !roomRestart.IsTransitionPending)
            roomRestart.RequestRestart();
    }

    public void ReturnToMainMenu()
    {
        if (paused && !roomRestart.IsTransitionPending)
            roomRestart.RequestMainMenu();
    }

    private void RestoreGameplay()
    {
        if (!paused)
            return;

        // Escape and UI submit can share an input update with gameplay actions.
        resumedFrame = Time.frameCount;
        paused = false;
        Time.timeScale = previousTimeScale;
        eventSystem.SetSelectedGameObject(null);
        overlay.SetActive(false);
        PauseChanged?.Invoke();
    }
}
