using UnityEngine;

public sealed class RoomArtwork : MonoBehaviour
{
    [SerializeField] private Camera roomCamera;
    [SerializeField, Min(0f)] private float overviewSize;
    [SerializeField] private SpriteRenderer backdrop;
    [SerializeField] private PlayerController player;
    [SerializeField] private EnvironmentalTimeController environmentalTime;
    [SerializeField] private Sprite amber;
    [SerializeField] private Sprite frozen;

    [SerializeField] private RoomScenery scenery;
    private TimeArtwork feedback;
    private SpriteRenderer automaton;
    private float fittedAspect;

    private void Awake()
    {
        if (!roomCamera || !backdrop || !backdrop.sprite || !player || !environmentalTime ||
            !amber || !frozen || !player.TryGetComponent(out SpriteRenderer placeholder))
        {
            Debug.LogError("Room artwork references are incomplete.", this);
            enabled = false;
            return;
        }

        FitBackdrop();
        automaton = new GameObject("Automaton").AddComponent<SpriteRenderer>();
        automaton.transform.SetParent(player.transform, false);
        automaton.sharedMaterial = placeholder.sharedMaterial;
        automaton.sortingOrder = 20;
        // The visible 240 rows have eight transparent rows above and below.
        Vector3 scale = player.transform.lossyScale;
        float height = scale.y * amber.pixelsPerUnit / 240f;
        automaton.transform.localScale = new Vector3(height / scale.x, height / scale.y, 1f);
        automaton.sprite = frozen;
        placeholder.enabled = false;
    }

    private void Start()
    {
        if (scenery && scenery.Ready)
            feedback = new TimeArtwork(scenery, backdrop, automaton);
    }

    private void LateUpdate()
    {
        if (roomCamera.aspect != fittedAspect)
            FitBackdrop();

        if (!player.isActiveAndEnabled || !environmentalTime.isActiveAndEnabled)
        {
            feedback?.Reset();
            return;
        }

        if (Time.deltaTime == 0f)
            return;

        feedback?.Render(environmentalTime, player.IsGrounded, Time.deltaTime);
        float input = player.EffectiveHorizontalInput;
        if (input != 0f)
            automaton.flipX = input < 0f;

        Sprite variant = environmentalTime.SpeedMultiplier >= 0.5f ? amber : frozen;
        if (automaton.sprite != variant)
            automaton.sprite = variant;
    }

    private void FitBackdrop()
    {
        fittedAspect = roomCamera.aspect;
        float height = 2f * (overviewSize > 0f ? overviewSize : roomCamera.orthographicSize);
        Vector3 size = backdrop.sprite.bounds.size;
        float cover = Mathf.Max(height * fittedAspect / size.x, height / size.y);
        backdrop.transform.localScale = new Vector3(cover, cover, 1f);
    }
}
