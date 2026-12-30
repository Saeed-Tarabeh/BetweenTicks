using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class CreditsController : MonoBehaviour
{
    [SerializeField] private MainMenuController menu;
    [SerializeField] private EventSystem events;
    [SerializeField] private GameObject column;
    [SerializeField] private Image gradient;
    [SerializeField] private Image panel;
    [SerializeField] private Text title;
    [SerializeField] private Button start;
    [SerializeField] private Button credits;
    [SerializeField] private Button quit;
    [SerializeField] private Button back;
    [SerializeField] private Image selection;
    [SerializeField] private Font cinzel;
    [SerializeField] private Font regular;
    [SerializeField] private Font semibold;

    private ClockworkUIStyle style;
    private int switchedFrame = -1;
    private GameObject focused;

    internal bool BlocksMenu => panel.gameObject.activeSelf || switchedFrame == Time.frameCount;

    private void Awake()
    {
        style = new ClockworkUIStyle(cinzel, regular, semibold);
        style.Apply(gradient, ClockworkGraphic.MenuPanel);
        style.Apply(panel, ClockworkGraphic.CreditsPanel);
        style.Apply(selection, ClockworkGraphic.Selection);
        style.Apply(title, ClockworkUIStyle.TextRole.Title, 76);
        foreach (Text text in panel.GetComponentsInChildren<Text>(true))
            style.Apply(text, ClockworkUIStyle.TextRole.Body, text.fontSize);
        foreach (Button button in new[] { start, credits, quit, back })
        {
            style.Apply(button.image, ClockworkGraphic.Button);
            style.Apply(button.GetComponentInChildren<Text>(true), ClockworkUIStyle.TextRole.Button, 25);
        }
        credits.onClick.AddListener(Open);
        back.onClick.AddListener(Close);
        focused = start.gameObject;
    }

    private void Open()
    {
        if (!menu.IsLoading && !BlocksMenu)
            Show(true);
    }

    private void Close()
    {
        if (panel.gameObject.activeSelf && switchedFrame != Time.frameCount)
            Show(false);
    }

    private void Show(bool showCredits)
    {
        switchedFrame = Time.frameCount;
        column.SetActive(!showCredits);
        panel.gameObject.SetActive(showCredits);
        focused = showCredits ? back.gameObject : credits.gameObject;
        events.SetSelectedGameObject(focused);
        menu.NotifyActionAccepted();
    }

    private void LateUpdate()
    {
        GameObject current = events.currentSelectedGameObject;
        if (current == null)
            events.SetSelectedGameObject(focused);
        else
            focused = current;

        if (selection.transform.parent != focused.transform)
            selection.rectTransform.SetParent(focused.transform, false);
    }

    private void OnDestroy()
    {
        if (credits) credits.onClick.RemoveListener(Open);
        if (back) back.onClick.RemoveListener(Close);
        style?.Dispose();
    }
}
