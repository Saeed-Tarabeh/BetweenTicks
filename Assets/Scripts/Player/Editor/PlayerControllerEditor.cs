using UnityEditor;

[CustomEditor(typeof(PlayerController))]
public sealed class PlayerControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (!EditorApplication.isPlaying)
            return;

        var player = (PlayerController)target;
        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.Toggle(nameof(PlayerController.IsGrounded), player.IsGrounded);
            EditorGUILayout.Toggle(nameof(PlayerController.HasHorizontalInput), player.HasHorizontalInput);
        }
    }

    public override bool RequiresConstantRepaint() => EditorApplication.isPlaying;
}
