using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class RoomRestart : MonoBehaviour
{
    [SerializeField] private EnvironmentalDeath playerDeath;

    private EnvironmentalDeath boundDeath;
    private enum LoadRequest
    {
        None,
        Restart,
        Advance,
        MainMenu
    }

    private LoadRequest pendingRequest;
    private string destinationPath;
    private bool loading;

    internal event Action RestartStarted;
    internal event Action MenuActionAccepted;
    public bool IsTransitionPending => loading || pendingRequest != LoadRequest.None;

    private void OnEnable()
    {
        if (playerDeath == null || playerDeath.gameObject.scene != gameObject.scene)
        {
            Debug.LogWarning("RoomRestart requires an EnvironmentalDeath reference from the same room.", this);
            return;
        }

        boundDeath = playerDeath;
        boundDeath.Died += RequestRestart;
        if (boundDeath.IsDead)
            RequestRestart();
    }

    private void OnDisable()
    {
        if (!ReferenceEquals(boundDeath, null))
            boundDeath.Died -= RequestRestart;

        boundDeath = null;
        pendingRequest = LoadRequest.None;
        destinationPath = null;
    }

    public void RequestRestart()
    {
        if (!isActiveAndEnabled || loading)
            return;

        pendingRequest = LoadRequest.Restart;
        destinationPath = null;
    }

    public bool TryRequestAdvance(string scenePath)
    {
        if (!isActiveAndEnabled || loading || pendingRequest != LoadRequest.None ||
            string.IsNullOrEmpty(scenePath) || scenePath == gameObject.scene.path ||
            GetEnabledBuildIndex(scenePath) < 0)
        {
            return false;
        }

        pendingRequest = LoadRequest.Advance;
        destinationPath = scenePath;
        return true;
    }

    internal void RequestPauseRestart()
    {
        if (IsTransitionPending)
            return;

        RequestRestart();
        if (IsTransitionPending)
            MenuActionAccepted?.Invoke();
    }

    public void RequestMainMenu()
    {
        if (!isActiveAndEnabled || IsTransitionPending)
            return;

        pendingRequest = LoadRequest.MainMenu;
        destinationPath = "Assets/Scenes/MainMenu.unity";
        MenuActionAccepted?.Invoke();
    }

    private void Update()
    {
        if (pendingRequest == LoadRequest.None)
            return;

        LoadRequest request = pendingRequest;
        bool restarting = request == LoadRequest.Restart;
        string scenePath = restarting ? gameObject.scene.path : destinationPath;
        pendingRequest = LoadRequest.None;
        destinationPath = null;
        loading = true;
        if (string.IsNullOrEmpty(scenePath))
        {
            ReportLoadFailure(request, "the room has no saved scene path");
            return;
        }

        try
        {
            if (LoadRoom(scenePath, restarting) == null)
                ReportLoadFailure(request, $"Unity could not start a load for '{scenePath}'");
            else if (restarting)
                RestartStarted?.Invoke();
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or UnityException)
        {
            ReportLoadFailure(request, $"could not load '{scenePath}': {exception.Message}");
        }
    }

    private static AsyncOperation LoadRoom(string scenePath, bool restarting)
    {
        int buildIndex = GetEnabledBuildIndex(scenePath);
        if (buildIndex >= 0)
            return SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Single);

#if UNITY_EDITOR
        if (restarting)
        {
            if (UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.SceneAsset>(scenePath) == null)
                return null;

            return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                scenePath, new LoadSceneParameters(LoadSceneMode.Single));
        }
#endif

        return null;
    }

    private static int GetEnabledBuildIndex(string scenePath)
    {
#if UNITY_EDITOR
        if (!Array.Exists(UnityEditor.EditorBuildSettings.scenes,
                scene => scene.enabled && scene.path == scenePath))
        {
            return -1;
        }
#endif

        int buildIndex = SceneUtility.GetBuildIndexByScenePath(scenePath);
        return buildIndex >= 0 && SceneUtility.GetScenePathByBuildIndex(buildIndex) == scenePath
            ? buildIndex
            : -1;
    }

    private void ReportLoadFailure(LoadRequest request, string reason)
    {
        loading = false;
        string action = request switch
        {
            LoadRequest.Restart => "restart the room",
            LoadRequest.MainMenu => "return to the main menu",
            _ => "advance to the next room"
        };
        Debug.LogWarning($"RoomRestart could not {action}: {reason}.", this);
    }
}
