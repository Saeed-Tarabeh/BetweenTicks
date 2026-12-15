using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class RoomRestartTests
{
    private const string Destination = "Assets/Scenes/TheAwakening.unity";
    private const string UnsavedWarning =
        "RoomRestart could not restart the room: the room has no saved scene path.";

    private Scene scene;
    private MonoBehaviour dispatcher;

    [SetUp]
    public void SetUp()
    {
        scene = EditorSceneManager.NewPreviewScene();
        var room = new GameObject("Room dispatcher");
        SceneManager.MoveGameObjectToScene(room, scene);
        dispatcher = (MonoBehaviour)room.AddComponent(Type.GetType("RoomRestart, Assembly-CSharp"));
    }

    [TearDown]
    public void TearDown()
    {
        EditorSceneManager.ClosePreviewScene(scene);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("TheAwakening")]
    [TestCase("Assets/Scenes/Missing.unity")]
    [TestCase("Assets/Scenes/MechanicsTest.unity")]
    public void InvalidDestinationLeavesQueueAvailable(string path)
    {
        Assert.That(RequestAdvance(path), Is.False);
        Assert.That(RequestAdvance(Destination), Is.True);
    }

    [Test]
    public void SecondAdvanceIsRejectedWhileFirstIsPending()
    {
        Assert.That(RequestAdvance(Destination), Is.True);
        Assert.That(RequestAdvance(Destination), Is.False);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void RestartWinsBeforeDispatchInEitherOrder(bool restartFirst)
    {
        if (restartFirst)
            Invoke("RequestRestart");

        Assert.That(RequestAdvance(Destination), Is.EqualTo(!restartFirst));

        if (!restartFirst)
            Invoke("RequestRestart");

        // Our source is unsaved. Only choosing restart produces this diagnostic.
        LogAssert.Expect(LogType.Warning, UnsavedWarning);
        Invoke("Update");
        Assert.That(RequestAdvance(Destination), Is.True, "Failure must release the queue.");
    }

    [Test]
    public void FailedRestartDoesNotRetryUntilAnotherRequest()
    {
        Invoke("RequestRestart");
        LogAssert.Expect(LogType.Warning, UnsavedWarning);
        Invoke("Update");
        Invoke("Update");

        Invoke("RequestRestart");
        LogAssert.Expect(LogType.Warning, UnsavedWarning);
        Invoke("Update");
        LogAssert.NoUnexpectedReceived();
    }

    private bool RequestAdvance(string path)
    {
        var method = dispatcher.GetType().GetMethod("TryRequestAdvance");
        Assert.That(method, Is.Not.Null, "A room dispatcher must accept validated advance requests.");
        return (bool)method.Invoke(dispatcher, new object[] { path });
    }

    private void Invoke(string name)
    {
        dispatcher.GetType().GetMethod(name,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Invoke(dispatcher, null);
    }
}
