using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class FinalEndingController : MonoBehaviour
{
    [SerializeField] private RoomCompletion completion;
    [SerializeField] private RoomRestart roomRestart;
    [SerializeField] private PauseMenuController pauseMenu;
    [SerializeField] private EventSystem eventSystem;
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private Button mainMenuButton;

    [SerializeField] private Text heading;
    [SerializeField] private Image selection;

    private void Awake()
    {
        ClockworkUIStyle style = pauseMenu.Style;
        style.Apply(panel.GetComponent<Image>(), ClockworkGraphic.EndingPanel);
        style.Apply(mainMenuButton.image, ClockworkGraphic.Button);
        style.Apply(selection, ClockworkGraphic.Selection);
        foreach (Text text in panel.GetComponentsInChildren<Text>(true))
            style.Apply(text, ClockworkUIStyle.TextRole.Body, text.fontSize);
        style.Apply(heading, ClockworkUIStyle.TextRole.CompletionHeading, 48);
        style.Apply(mainMenuButton.GetComponentInChildren<Text>(true), ClockworkUIStyle.TextRole.Button, 25);
    }

    private void OnEnable()
    {
        completion.Completed += RefreshControls;
        pauseMenu.PauseChanged += RefreshControls;
        RefreshControls();
    }

    private void OnDisable()
    {
        completion.Completed -= RefreshControls;
        pauseMenu.PauseChanged -= RefreshControls;
    }

    public void ReturnToMainMenu()
    {
        if (completion.IsCompleted && !pauseMenu.BlocksGameplayInput)
            roomRestart.RequestMainMenu();
    }

    private void RefreshControls()
    {
        bool available = completion.IsCompleted && !pauseMenu.IsPaused;
        panel.alpha = pauseMenu.IsPaused ? 0f : 1f;
        panel.interactable = available;
        panel.blocksRaycasts = available;

        if (available && eventSystem.isActiveAndEnabled)
            eventSystem.SetSelectedGameObject(mainMenuButton.gameObject);
    }
}
