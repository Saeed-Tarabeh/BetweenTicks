using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class RoomCompletionTests
{
    private Scene room;
    private MonoBehaviour exit;
    private MonoBehaviour player;
    private Rigidbody2D body;

    [SetUp]
    public void SetUp()
    {
        room = EditorSceneManager.NewPreviewScene();
        GameObject playerObject = CreateObject("Player");
        body = playerObject.AddComponent<Rigidbody2D>();
        playerObject.AddComponent<BoxCollider2D>();
        player = Add(playerObject, "PlayerController");
        var death = Add(playerObject, "EnvironmentalDeath");

        GameObject exitObject = CreateObject("Exit");
        exitObject.AddComponent<BoxCollider2D>().isTrigger = true;
        exit = Add(exitObject, "RoomCompletion");
        Set(exit, "playerDeath", death);
        Set(exit, "exitMode", Enum.ToObject(Field(exit, "exitMode").FieldType, 1));
        Physics2D.SyncTransforms();
    }

    [TearDown]
    public void TearDown() => EditorSceneManager.ClosePreviewScene(room);

    [Test]
    public void ValidAdvanceStopsPlayerAndSignalsOnceWithoutPanel()
    {
        SetDispatcher();
        Set(exit, "destinationScenePath", "Assets/Scenes/TheAwakening.unity");
        int signals = 0;
        Action listener = () => signals++;
        exit.GetType().GetEvent("Completed").AddEventHandler(exit, listener);
        body.linearVelocity = Vector2.right;
        body.angularVelocity = 3f;

        Step();
        Step();

        Assert.That(signals, Is.EqualTo(1));
        Assert.That(player.enabled, Is.False);
        Assert.That(body.simulated, Is.False);
        Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
        Assert.That(body.angularVelocity, Is.Zero);
    }

    [TestCase("")]
    [TestCase("Assets/Scenes/Missing.unity")]
    [TestCase("Assets/Scenes/MechanicsTest.unity")]
    public void InvalidDestinationLeavesPlayerAvailableAndWarnsOnce(string path)
    {
        SetDispatcher();
        Set(exit, "destinationScenePath", path);
        LogAssert.Expect(LogType.Warning,
            "RoomCompletion requires an enabled destination scene path different from the current room.");

        Step();
        Step();

        Assert.That(player.enabled, Is.True);
        Assert.That(body.simulated, Is.True);
        LogAssert.NoUnexpectedReceived();
    }

    private void SetDispatcher()
    {
        GameObject dispatcherObject = CreateObject("Dispatcher");
        dispatcherObject.SetActive(false);
        var dispatcher = Add(dispatcherObject, "RoomRestart");
        Set(dispatcher, "playerDeath", player.GetComponent(Type.GetType("EnvironmentalDeath, Assembly-CSharp")));
        Set(exit, "roomRestart", dispatcher);
        dispatcherObject.SetActive(true);
    }

    private GameObject CreateObject(string name)
    {
        var instance = new GameObject(name);
        SceneManager.MoveGameObjectToScene(instance, room);
        return instance;
    }

    private static MonoBehaviour Add(GameObject instance, string type) =>
        (MonoBehaviour)instance.AddComponent(Type.GetType(type + ", Assembly-CSharp"));

    private static FieldInfo Field(MonoBehaviour target, string name)
    {
        var field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(field, Is.Not.Null, $"Missing configuration field {name}.");
        return field;
    }

    private static void Set(MonoBehaviour target, string name, object value) =>
        Field(target, name).SetValue(target, value);

    private void Step() => exit.GetType().GetMethod("FixedUpdate",
        BindingFlags.Instance | BindingFlags.NonPublic).Invoke(exit, null);
}
