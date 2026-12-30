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

    [SerializeField] private Image pausePanel;
    [SerializeField] private Image selection;
    [SerializeField] private Font cinzel;
    [SerializeField] private Font regular;
    [SerializeField] private Font semibold;

    // The persistent room UI root owns one cache even while the overlay is hidden.
    private ClockworkUIStyle style;
    internal ClockworkUIStyle Style => style ??= new ClockworkUIStyle(cinzel, regular, semibold);

    private void Awake()
    {
        Style.Apply(pausePanel, ClockworkGraphic.PausePanel);
        Style.Apply(selection, ClockworkGraphic.Selection);
        foreach (Text text in pausePanel.GetComponentsInChildren<Text>(true))
            Style.Apply(text, ClockworkUIStyle.TextRole.Body, text.fontSize);
        foreach (Button button in pausePanel.GetComponentsInChildren<Button>(true))
        {
            Style.Apply(button.image, ClockworkGraphic.Button);
            Style.Apply(button.GetComponentInChildren<Text>(true), ClockworkUIStyle.TextRole.Button, 25);
        }
    }

    private void LateUpdate()
    {
        if (!paused)
            return;

        GameObject current = eventSystem.currentSelectedGameObject;
        if (!current || !current.transform.IsChildOf(pausePanel.transform))
        {
            current = resumeButton.gameObject;
            eventSystem.SetSelectedGameObject(current);
        }
        if (selection.transform.parent != current.transform)
            selection.rectTransform.SetParent(current.transform, false);
    }

    private void OnDestroy() => style?.Dispose();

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
            roomRestart.RequestPauseRestart();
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
