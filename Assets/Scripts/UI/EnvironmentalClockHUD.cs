using UnityEngine;
using UnityEngine.UI;

// Sample each published tick after environmental time and passenger motion.
[DefaultExecutionOrder(500)]
public sealed class EnvironmentalClockHUD : MonoBehaviour
{
    [SerializeField] private EnvironmentalTimeController environment;
    [SerializeField] private RoomCompletion completion;
    [SerializeField] private PauseMenuController pause;
    [SerializeField] private Image face;
    [SerializeField] private Image hand;
    [SerializeField] private Image flow;
    [SerializeField] private Image freeze;
    [SerializeField, Min(0)] private float degreesPerSecond = 120f;

    private float angle;

    private void Awake()
    {
        ClockworkUIStyle style = pause.Style;
        style.Apply(face, ClockworkGraphic.ClockFace);
        style.Apply(hand, ClockworkGraphic.ClockHand);
        style.Apply(flow, ClockworkGraphic.FlowIcon);
        style.Apply(freeze, ClockworkGraphic.FreezeIcon);
        Render(0f);
    }

    private void FixedUpdate()
    {
        if (completion.IsCompleted)
        {
            gameObject.SetActive(false);
            return;
        }

        if (pause.IsPaused)
            return;

        float speed = environment.State switch
        {
            EnvironmentalTimeController.ResumptionState.FullSpeed => 1f,
            EnvironmentalTimeController.ResumptionState.Accelerating => environment.SpeedMultiplier,
            _ => 0f
        };
        angle = Mathf.Repeat(angle + degreesPerSecond * Time.fixedDeltaTime * speed, 360f);
        Render(speed);
    }

    private void Render(float speed)
    {
        hand.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -angle);
        hand.color = Color.Lerp(ClockworkUISprites.Frozen, ClockworkUISprites.Amber, speed);
        flow.canvasRenderer.SetAlpha(speed);
        freeze.canvasRenderer.SetAlpha(1f - speed);
    }
}
