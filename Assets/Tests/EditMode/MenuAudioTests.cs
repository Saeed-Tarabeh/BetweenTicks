using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public sealed class MenuAudioTests
{
    [Test]
    public void StartWhileLoadingDoesNotConfirm()
    {
        var scene = EditorSceneManager.NewPreviewScene();
        var cue = AudioClip.Create("Confirm", 4800, 1, 48000, false);
        try
        {
            var root = new GameObject("Menu");
            SceneManager.MoveGameObjectToScene(root, scene);
            var menu = root.AddComponent(Type.GetType("MainMenuController, Assembly-CSharp"));
            var audio = root.AddComponent(Type.GetType("MenuAudio, Assembly-CSharp"));
            var button = root.AddComponent(Type.GetType("UnityEngine.UI.Button, UnityEngine.UI"));
            var click = (UnityEvent)button.GetType().GetProperty("onClick").GetValue(button);
            click.AddListener((UnityAction)Delegate.CreateDelegate(typeof(UnityAction), menu, "StartGame"));

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            menu.GetType().GetField("loading", flags).SetValue(menu, true);
            var type = audio.GetType();
            type.GetField("menu", flags).SetValue(audio, menu);
            type.GetField("confirm", flags).SetValue(audio, cue);
            var buttons = Array.CreateInstance(button.GetType(), 1);
            buttons.SetValue(button, 0);
            type.GetField("buttons", flags).SetValue(audio, buttons);
            type.GetMethod("Awake", flags).Invoke(audio, null);
            type.GetMethod("OnEnable", flags).Invoke(audio, null);

            click.Invoke();

            Assert.That(root.GetComponent<AudioSource>().clip, Is.Null);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
            UnityEngine.Object.DestroyImmediate(cue);
        }
    }
}