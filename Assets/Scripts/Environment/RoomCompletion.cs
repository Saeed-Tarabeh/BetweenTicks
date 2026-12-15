using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-150)]
public sealed class RoomCompletion : MonoBehaviour
{
    private enum ExitMode
    {
        PrototypePanel,
        Progression
    }

    [SerializeField] private EnvironmentalDeath playerDeath;
    [SerializeField] private ExitMode exitMode;
    [SerializeField] private RoomRestart roomRestart;
    [SerializeField] private string destinationScenePath;
    [SerializeField] private GameObject completionPanel;

    private BoxCollider2D exitTrigger;
    private string lastWarning;

    public bool IsCompleted { get; private set; }
    public event Action Completed;

    internal bool HasCompletedPlayer(EnvironmentalDeath player) =>
        IsCompleted && player != null && playerDeath == player &&
        player.gameObject.scene == gameObject.scene;

    private void OnEnable()
    {
        if (!IsCompleted)
            lastWarning = null;
    }

    private void FixedUpdate()
    {
        if (IsCompleted)
            return;

        if (exitTrigger == null)
            TryGetComponent(out exitTrigger);
        if (exitTrigger == null || !exitTrigger.isTrigger)
        {
            WarnOnce("RoomCompletion requires a BoxCollider2D trigger on the exit.");
            return;
        }

        if (playerDeath == null || playerDeath.gameObject.scene != gameObject.scene ||
            !playerDeath.TryGetComponent(out PlayerController player) ||
            !playerDeath.TryGetComponent(out Rigidbody2D body) || body.bodyType != RigidbodyType2D.Dynamic ||
            !playerDeath.TryGetComponent(out Collider2D playerCollider) || playerCollider.isTrigger ||
            playerCollider.attachedRigidbody != body)
        {
            WarnOnce("RoomCompletion requires a same-room player with a controller, dynamic body, and solid collider.");
            return;
        }

        Image panelImage = null;
        if (exitMode == ExitMode.PrototypePanel && !CanShowPanel(out panelImage))
        {
            WarnOnce("RoomCompletion requires a visible same-room panel on an active screen-space overlay Canvas.");
            return;
        }

        if (!exitTrigger.enabled || playerDeath.IsDead || !player.isActiveAndEnabled ||
            !body.simulated || !playerCollider.enabled)
        {
            lastWarning = null;
            return;
        }

        ColliderDistance2D contact = exitTrigger.Distance(playerCollider);
        if (!contact.isValid || !contact.isOverlapped)
        {
            lastWarning = null;
            return;
        }

        if (exitMode == ExitMode.Progression)
        {
            if (roomRestart == null || roomRestart.gameObject.scene != gameObject.scene ||
                !roomRestart.isActiveAndEnabled)
            {
                WarnOnce("RoomCompletion requires an active same-room RoomRestart for progression.");
                return;
            }

            if (!roomRestart.TryRequestAdvance(destinationScenePath))
            {
                if (!HasEnabledDestination())
                    WarnOnce("RoomCompletion requires an enabled destination scene path different from the current room.");

                return;
            }
        }
        else
        {
            completionPanel.SetActive(true);
            if (!completionPanel.activeInHierarchy || panelImage.canvasRenderer.GetInheritedAlpha() <= 0)
            {
                completionPanel.SetActive(false);
                WarnOnce("RoomCompletion could not activate the completion panel.");
                return;
            }
        }

        IsCompleted = true;
        player.enabled = false;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.simulated = false;
        Completed?.Invoke();
    }

    // The dispatcher owns acceptance. Diagnose a rejected target without warning on a queued restart.
    private bool HasEnabledDestination()
    {
        if (string.IsNullOrEmpty(destinationScenePath) || destinationScenePath == gameObject.scene.path)
            return false;

#if UNITY_EDITOR
        if (!Array.Exists(UnityEditor.EditorBuildSettings.scenes,
                scene => scene.enabled && scene.path == destinationScenePath))
            return false;
#endif

        int index = SceneUtility.GetBuildIndexByScenePath(destinationScenePath);
        return index >= 0 && SceneUtility.GetScenePathByBuildIndex(index) == destinationScenePath;
    }

    private bool CanShowPanel(out Image image)
    {
        image = null;
        if (completionPanel == null || completionPanel.scene != gameObject.scene ||
            !completionPanel.TryGetComponent(out image) || !image.enabled || image.color.a <= 0 ||
            image.rectTransform.rect.width <= 0 || image.rectTransform.rect.height <= 0)
            return false;

        Transform parent = completionPanel.transform.parent;
        if (parent == null || !parent.gameObject.activeInHierarchy)
            return false;

        Canvas canvas = parent.GetComponentInParent<Canvas>();
        return canvas != null && canvas.isActiveAndEnabled && canvas.isRootCanvas &&
            canvas.renderMode == RenderMode.ScreenSpaceOverlay;
    }

    private void WarnOnce(string message)
    {
        if (lastWarning == message)
            return;

        lastWarning = message;
        Debug.LogWarning(message, this);
    }
}
