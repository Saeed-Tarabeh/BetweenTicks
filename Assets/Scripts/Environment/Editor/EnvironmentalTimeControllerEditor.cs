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
            EditorGUILayout.FloatField("Speed Multiplier", controller.SpeedMultiplier);
            EditorGUILayout.TextField("Status", ObjectNames.NicifyVariableName(controller.State.ToString()));
        }
    }

    public override bool RequiresConstantRepaint() => EditorApplication.isPlaying;
}
