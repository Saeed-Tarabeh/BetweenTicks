using UnityEditor;

[CustomEditor(typeof(EnvironmentalTimeController))]
public sealed class EnvironmentalTimeControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (!EditorApplication.isPlaying)
            return;

        var controller = (EnvironmentalTimeController)target;
        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.Toggle(nameof(EnvironmentalTimeController.IsRunning), controller.IsRunning);
        }
    }

    public override bool RequiresConstantRepaint() => EditorApplication.isPlaying;
}
