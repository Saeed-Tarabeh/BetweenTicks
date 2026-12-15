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
        panel.interactable = available;
        panel.blocksRaycasts = available;

        if (available && eventSystem.isActiveAndEnabled)
            eventSystem.SetSelectedGameObject(mainMenuButton.gameObject);
    }
}
