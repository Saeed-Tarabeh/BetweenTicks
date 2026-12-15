using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class MovingDoorTests
{
    private const float Step = 0.02f;
    private const float Tolerance = 0.00001f;
    private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

    private Scene scene;
    private MonoBehaviour door;
    private Rigidbody2D panel;
    private BoxCollider2D panelCollider;
    private Rigidbody2D player;
    private MonoBehaviour controller;

    [SetUp]
    public void SetUp()
    {
        // The Edit Mode test assembly cannot reference Assembly-CSharp directly.
        var doorType = Type.GetType("MovingDoor, Assembly-CSharp");
        Assert.That(doorType, Is.Not.Null, "The room needs the reusable MovingDoor component.");

        scene = EditorSceneManager.NewPreviewScene();
        var panelObject = CreateObject("Panel", new Vector2(-1f, 0.75f));
        panel = panelObject.AddComponent<Rigidbody2D>();
        panel.bodyType = RigidbodyType2D.Kinematic;
        panel.constraints = RigidbodyConstraints2D.FreezeRotation;
        panelCollider = panelObject.AddComponent<BoxCollider2D>();
        panelCollider.size = new Vector2(0.5f, 1.5f);

        var playerObject = CreateObject("Player", new Vector2(-4f, 0.45f));
        player = playerObject.AddComponent<Rigidbody2D>();
        player.constraints = RigidbodyConstraints2D.FreezeRotation;
        playerObject.AddComponent(Type.GetType("PlayerController, Assembly-CSharp"));
        playerObject.AddComponent<BoxCollider2D>().size = new Vector2(0.75f, 0.9f);

        controller = (MonoBehaviour)CreateObject("Environmental time", Vector2.zero)
            .AddComponent(Type.GetType("EnvironmentalTimeController, Assembly-CSharp"));
        controller.GetType().GetField("player", PrivateInstance).SetValue(controller,
            playerObject.GetComponent(Type.GetType("PlayerController, Assembly-CSharp")));
        door = (MonoBehaviour)panelObject.AddComponent(doorType);
        SetField("environmentalTimeController", controller);
        SetField("playerCollider", playerObject.GetComponent<BoxCollider2D>());
        Invoke("Awake");
    }

    [Test]
    public void DifferentSameRoomPlayerColliderHoldsClosingAndWarnsOnce()
    {
        SetField("speed", 100f);
        SetField("openHold", 0f);
        Assert.That(Tick(1f), Is.EqualTo(1.25f).Within(Tolerance));
        PlacePlayer(new Vector2(-1f, 0.45f));
        var other = CreateObject("Other player", new Vector2(-4f, 0.45f));
        other.AddComponent<Rigidbody2D>();
        other.AddComponent(Type.GetType("PlayerController, Assembly-CSharp"));
        SetField("playerCollider", other.AddComponent<BoxCollider2D>());

        ExpectConfigurationWarning();
        Assert.That(Tick(1f), Is.Zero, "The door must hold when the sweep checks the wrong player.");
        Assert.That(Tick(1f), Is.Zero);
        Assert.That(panel.position.y, Is.EqualTo(2f).Within(Tolerance));
        LogAssert.NoUnexpectedReceived();

        SetField("playerCollider", player.GetComponent<BoxCollider2D>());
        PlacePlayer(new Vector2(-4f, 0.45f));
        Assert.That(Tick(1f), Is.EqualTo(-1.25f).Within(Tolerance));
    }

    [TearDown]
    public void TearDown()
    {
        if (scene.IsValid())
            EditorSceneManager.ClosePreviewScene(scene);
    }

    [Test]
    public void StartupGraceAndRampScaleTheDoorCommand()
    {
        var resumption = new EnvironmentalTimeResumption();
        float[] expected = { 0f, 0f, 0f, 0.00014016f };
        foreach (float distance in expected)
        {
            resumption.Step(true, true, false, Step, 0.06f, 0.5f);
            Assert.That(Tick(resumption.SpeedMultiplier), Is.EqualTo(distance).Within(Tolerance));
        }

        for (int i = 0; i < 25; i++)
            resumption.Step(true, true, false, Step, 0.06f, 0.5f);

        Assert.That(Tick(resumption.SpeedMultiplier), Is.EqualTo(0.03f).Within(Tolerance));
    }

    [Test]
    public void ClampedArrivalDwellAndClosedReversalRepeatWithoutCarryover()
    {
        for (int cycle = 0; cycle < 2; cycle++)
        {
            for (int i = 0; i < 41; i++)
                Assert.That(Tick(1f), Is.EqualTo(0.03f).Within(Tolerance));
            Assert.That(Tick(1f), Is.EqualTo(0.02f).Within(Tolerance));
            Assert.That(panel.position.y, Is.EqualTo(2f).Within(Tolerance));

            // 24 full ticks and two half ticks consume 0.50 environmental seconds.
            for (int i = 0; i < 24; i++)
                Assert.That(Tick(1f), Is.Zero);
            Assert.That(Tick(0.5f), Is.Zero);
            Assert.That(Tick(0f), Is.Zero);
            Assert.That(Tick(0.5f), Is.Zero);

            for (int i = 0; i < 41; i++)
                Assert.That(Tick(1f), Is.EqualTo(-0.03f).Within(Tolerance));
            Assert.That(Tick(1f), Is.EqualTo(-0.02f).Within(Tolerance));
            Assert.That(panel.position.y, Is.EqualTo(0.75f).Within(Tolerance));
            Assert.That(Tick(0f), Is.Zero);
        }
    }

    [Test]
    public void ZeroHoldClosesOnFirstPositiveTickAfterArrivalAndResumesAfterFreeze()
    {
        SetField("speed", 100f);
        SetField("openHold", 0f);
        Assert.That(Tick(1f), Is.EqualTo(1.25f).Within(Tolerance));
        Assert.That(Tick(0f), Is.Zero);
        Assert.That(Tick(0.25f), Is.EqualTo(-0.5f).Within(Tolerance));
        Assert.That(Tick(0f), Is.Zero);
        Assert.That(Tick(0.25f), Is.EqualTo(-0.5f).Within(Tolerance));
    }

    [TestCase(-1f)]
    [TestCase(-1.635f)]
    [TestCase(-0.365f)]
    public void ClosingSweepHoldsAtCenterAndEdgesThenRetainsClosingTarget(float playerX)
    {
        SetField("speed", 100f);
        SetField("openHold", 0f);
        Tick(1f);
        PlacePlayer(new Vector2(playerX, 0.45f));
        Assert.That(Tick(1f), Is.Zero);
        Assert.That(Tick(1f), Is.Zero);
        Assert.That(panel.position.y, Is.EqualTo(2f).Within(Tolerance));
        Assert.That(panelCollider.enabled && !panelCollider.isTrigger, Is.True);
        PlacePlayer(new Vector2(-4f, 0.45f));
        Assert.That(Tick(1f), Is.EqualTo(-1.25f).Within(Tolerance));
    }

    [Test]
    public void OpeningSweepAccountsForPlayerApproachAndRejectsInitialOverlap()
    {
        SetField("speed", 100f);
        PlacePlayer(new Vector2(-1.73f, 2.5f));
        player.linearVelocityX = 5f;
        Assert.That(Tick(1f), Is.Zero);
        PlacePlayer(new Vector2(-1f, 0.75f));
        Assert.That(Tick(1f), Is.Zero);
        PlacePlayer(new Vector2(-4f, 0.45f));
        Assert.That(Tick(1f), Is.EqualTo(1.25f).Within(Tolerance));
    }

    [Test]
    public void HighSpeedOpeningChecksBetweenClearStartAndEndPoses()
    {
        SetField("liftDistance", 4f);
        Invoke("Awake");
        SetField("speed", 250f);
        PlacePlayer(new Vector2(-1f, 2.5f));

        Assert.That(Tick(1f), Is.Zero);
        Assert.That(panel.position.y, Is.EqualTo(0.75f).Within(Tolerance));
        PlacePlayer(new Vector2(-4f, 0.45f));
        Assert.That(Tick(1f), Is.EqualTo(4f).Within(Tolerance));
    }

    [Test]
    public void DisableAndLostDependencyStopWithoutResettingProgress()
    {
        Assert.That(Tick(1f), Is.EqualTo(0.03f).Within(Tolerance));
        Invoke("OnDisable");
        Assert.That(panel.linearVelocity, Is.EqualTo(Vector2.zero));
        controller.enabled = false;
        ExpectConfigurationWarning();
        Invoke("FixedUpdate");
        Assert.That(panel.linearVelocity, Is.EqualTo(Vector2.zero));
        controller.enabled = true;
        Assert.That(Tick(1f), Is.EqualTo(0.03f).Within(Tolerance));
        Assert.That(panel.position.y, Is.EqualTo(0.81f).Within(Tolerance));
    }

    [Test]
    public void NormalPlayerDeathStopsPanelWithoutConfigurationWarning()
    {
        var death = player.gameObject.AddComponent(Type.GetType("EnvironmentalDeath, Assembly-CSharp"));
        Assert.That(Tick(1f), Is.EqualTo(0.03f).Within(Tolerance));
        Vector2 beforeDeath = panel.position;

        // Run the real death path before the door's fixed tick, as in the saved room.
        death.GetType().GetField("player", PrivateInstance).SetValue(death, player.GetComponent("PlayerController"));
        death.GetType().GetField("body", PrivateInstance).SetValue(death, player);
        death.GetType().GetMethod("Die", PrivateInstance).Invoke(death, null);
        Assert.That(player.simulated, Is.False);

        Invoke("FixedUpdate");
        Assert.That(panel.linearVelocity, Is.EqualTo(Vector2.zero));
        Assert.That(panel.position, Is.EqualTo(beforeDeath));
        Assert.That(panelCollider.enabled && !panelCollider.isTrigger, Is.True);
        LogAssert.NoUnexpectedReceived();
    }

    [TestCase(0f)]
    [TestCase(-1f)]
    [TestCase(float.NaN)]
    [TestCase(float.PositiveInfinity)]
    public void InvalidSpeedHoldsAndWarnsOnce(float speed)
    {
        SetField("speed", speed);
        ExpectConfigurationWarning();
        Assert.That(Tick(1f), Is.Zero);
        Assert.That(Tick(1f), Is.Zero);
        LogAssert.NoUnexpectedReceived();
    }

    private GameObject CreateObject(string objectName, Vector2 position)
    {
        var gameObject = new GameObject(objectName);
        SceneManager.MoveGameObjectToScene(gameObject, scene);
        gameObject.transform.position = position;
        return gameObject;
    }

    private void PlacePlayer(Vector2 position)
    {
        player.position = position;
        player.linearVelocity = Vector2.zero;
    }

    private float Tick(float multiplier)
    {
        Physics2D.SyncTransforms();
        Vector2 before = panel.position;
        Invoke("StepMotion", Step, multiplier);
        Vector2 command = panel.linearVelocity * Step;
        // Supply the completed pose for the next command without advancing the active scene.
        panel.position = before + command;
        Assert.That(command.x, Is.Zero);
        return command.y;
    }

    private static void ExpectConfigurationWarning() =>
        LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("^MovingDoor requires"));

    private void SetField(string name, object value) =>
        door.GetType().GetField(name, PrivateInstance).SetValue(door, value);

    private void Invoke(string name, params object[] parameters) =>
        door.GetType().GetMethod(name, PrivateInstance).Invoke(door, parameters);
}
