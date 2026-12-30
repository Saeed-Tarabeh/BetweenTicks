using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class MainMenuController : MonoBehaviour
{
    [SerializeField] private string destinationScenePath;

    private bool loading;
    [SerializeField] private CreditsController credits;
    internal bool IsLoading => loading;

    internal event Action ActionAccepted;
    internal void NotifyActionAccepted() => ActionAccepted?.Invoke();

    public void StartGame()
    {
        if (loading || credits.BlocksMenu)
            return;

        int buildIndex = string.IsNullOrEmpty(destinationScenePath)
            ? -1
            : SceneUtility.GetBuildIndexByScenePath(destinationScenePath);
        if (buildIndex < 0 || destinationScenePath == gameObject.scene.path ||
            SceneUtility.GetScenePathByBuildIndex(buildIndex) != destinationScenePath)
        {
            ReportLoadFailure("the destination must be the exact path of an enabled gameplay scene");
            return;
        }

        loading = true;
        try
        {
            if (SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Single) == null)
                ReportLoadFailure("Unity returned no load operation");
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or UnityException)
        {
            ReportLoadFailure(exception.Message);
        }
        if (loading)
            NotifyActionAccepted();
    }

    public void Quit()
    {
        if (loading || credits.BlocksMenu)
            return;

        NotifyActionAccepted();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ReportLoadFailure(string reason)
    {
        loading = false;
        Debug.LogWarning($"MainMenuController could not start '{destinationScenePath}': {reason}.", this);
    }
}
