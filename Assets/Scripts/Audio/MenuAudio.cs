using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class MenuAudio : MonoBehaviour
{
    [SerializeField, Range(0, 1)] private float uiGain = .25f;
    [SerializeField] private AudioClip navigate, confirm, pauseCue, unpauseCue;
    [SerializeField] private MainMenuController menu;
    [SerializeField] private PauseMenuController pause;
    [SerializeField] private RoomRestart restart;
    [SerializeField] private Button[] buttons;
    private AudioSource voice;
    private int lastAction = -1;

    private void Awake()
    {
        voice = RunAudio.Voice(gameObject, uiGain);
        foreach (Button button in buttons)
            button.gameObject.AddComponent<AudioSelection>().Owner = this;
    }

    private void Start()
    {
        if (menu != null)
            RunAudio.Current.EnterMenu();
    }

    private void OnEnable()
    {
        if (pause) pause.PauseChanged += PauseChanged;
        if (menu) menu.ActionAccepted += Confirm;
        if (restart) restart.MenuActionAccepted += Confirm;
    }

    private void OnDisable()
    {
        if (pause) pause.PauseChanged -= PauseChanged;
        if (menu) menu.ActionAccepted -= Confirm;
        if (restart) restart.MenuActionAccepted -= Confirm;
        voice.Stop();
    }

    private void PauseChanged()
    {
        if (!pause.isActiveAndEnabled || restart.IsTransitionPending)
            return;

        lastAction = Time.frameCount;
        RunAudio.Play(voice, pause.IsPaused ? pauseCue : unpauseCue);
    }

    internal void Navigate()
    {
        if (isActiveAndEnabled && lastAction != Time.frameCount &&
            !(menu && menu.IsLoading) && !(restart && restart.IsTransitionPending))
            RunAudio.Play(voice, navigate);
    }

    private void Confirm()
    {
        if (lastAction == Time.frameCount)
            return;

        lastAction = Time.frameCount;
        RunAudio.Play(voice, confirm);
    }
}
