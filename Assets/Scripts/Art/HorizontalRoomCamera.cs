using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class HorizontalRoomCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float leftEdge = -9f;
    [SerializeField] private float rightEdge = 40f;
    [SerializeField] private float forwardOffset = 3f;
    [SerializeField, Min(0.01f)] private float responseSeconds = 0.12f;

    private Camera view;

    private void Awake()
    {
        view = GetComponent<Camera>();
        if (!target || rightEdge <= leftEdge)
        {
            Debug.LogError("A camera target and ordered room edges are required.", this);
            enabled = false;
            return;
        }
        Follow(1f);
    }

    private void LateUpdate()
    {
        if (target && Time.deltaTime > 0f)
            Follow(Time.deltaTime / (responseSeconds + Time.deltaTime));
    }

    private void Follow(float fraction)
    {
        float halfWidth = view.orthographicSize * view.aspect;
        float min = leftEdge + halfWidth;
        float max = rightEdge - halfWidth;
        Vector3 position = transform.position;
        if (min >= max)
            position.x = (leftEdge + rightEdge) * 0.5f;
        else
        {
            float goal = Mathf.Clamp(target.position.x + forwardOffset, min, max);
            position.x = Mathf.Clamp(position.x + (goal - position.x) * fraction, min, max);
        }
        transform.position = position;
    }
}
