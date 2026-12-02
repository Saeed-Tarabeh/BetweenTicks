using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class RoomRestart : MonoBehaviour
{
    [SerializeField] private EnvironmentalDeath playerDeath;

    private EnvironmentalDeath boundDeath;
    private bool restartQueued;
    private bool loading;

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
        restartQueued = false;
    }

    public void RequestRestart()
    {
        if (isActiveAndEnabled && !restartQueued && !loading)
            restartQueued = true;
    }

    private void Update()
    {
        if (!restartQueued)
            return;

        restartQueued = false;
        loading = true;
        string scenePath = gameObject.scene.path;
        if (string.IsNullOrEmpty(scenePath))
        {
            ReportLoadFailure("the room has no saved scene path");
            return;
        }

        try
        {
            if (LoadRoom(scenePath) == null)
                ReportLoadFailure($"Unity could not start a load for '{scenePath}'");
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or UnityException)
        {
            ReportLoadFailure($"could not load '{scenePath}': {exception.Message}");
        }
    }

    private static AsyncOperation LoadRoom(string scenePath)
    {
#if UNITY_EDITOR
        bool includedInBuild = Array.Exists(UnityEditor.EditorBuildSettings.scenes,
            scene => scene.enabled && scene.path == scenePath);
        if (!includedInBuild)
        {
            if (UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.SceneAsset>(scenePath) == null)
                return null;

            return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                scenePath, new LoadSceneParameters(LoadSceneMode.Single));
        }
#endif

        int buildIndex = SceneUtility.GetBuildIndexByScenePath(scenePath);
        return buildIndex >= 0 ? SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Single) : null;
    }

    private void ReportLoadFailure(string reason)
    {
        loading = false;
        Debug.LogWarning($"RoomRestart could not restart the room: {reason}.", this);
    }
}
