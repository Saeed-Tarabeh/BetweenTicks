using UnityEngine;

[DefaultExecutionOrder(300)]
[DisallowMultipleComponent]
public sealed class RoomAudio : MonoBehaviour
{
    [SerializeField] private PauseMenuController pause;
    [SerializeField] private RoomRestart restart;
    [SerializeField] private RoomCompletion completion;
    [SerializeField] private EnvironmentalDeath death;
    [SerializeField] private PlayerController player;
    [SerializeField] private EnvironmentalTimeController clock;
    [SerializeField, Range(0, 1)] private float playerGain = .65f;
    [SerializeField, Range(0, 1)] private float machineryGain = .30f;
    [SerializeField, Range(0, 1)] private float ambienceGain = .15f;
    [SerializeField, Range(0, 1)] private float timeGain = .55f;

    private AudioSource movement, timeCue, ambience;

    private void Awake()
    {
        body = player.GetComponent<Rigidbody2D>();
        movement = RunAudio.Voice(gameObject, playerGain);
        timeCue = RunAudio.Voice(gameObject, timeGain);
        ambience = RunAudio.Voice(gameObject, ambienceGain * .35f, ambienceLoop);
        AddLoop(tickingLoop);
        foreach (var shuttle in shuttles) AddLoop(shuttleLoop, shuttle);
        foreach (var blade in blades) AddLoop(bladeLoop, blade);
        foreach (var door in doors) AddLoop(doorLoop, door);
    }

    [SerializeField] private bool finalRoom;

    private void Start() => RunAudio.Current.EnterRoom();

    private void OnEnable()
    {
        ambience.Play();
        player.Jumped += Jumped;
        pause.PauseChanged += PauseChanged;
        completion.Completed += Complete;
        death.Died += Died;
        restart.RestartStarted += Retrying;
    }

    private void OnDisable()
    {
        StopRoom();
        player.Jumped -= Jumped;
        pause.PauseChanged -= PauseChanged;
        completion.Completed -= Complete;
        death.Died -= Died;
        restart.RestartStarted -= Retrying;
    }

    private void Died()
    {
        StopRoom();
        RunAudio.Current.Died();
    }

    private static void Retrying() => RunAudio.Current.Retrying();

    private void StopRoom()
    {
        Silence();
        movement.Stop();
        ambience.Stop();
        timeCue.Stop();
    }

    private void Complete()
    {
        StopRoom();
        if (finalRoom)
            RunAudio.Current.Finish();
        else
            RunAudio.Current.Advance();
    }

    private void PauseChanged()
    {
        if (!isActiveAndEnabled || !pause.isActiveAndEnabled || restart.IsTransitionPending)
            return;

        bool paused = pause.IsPaused;
        RunAudio.Current.SetPaused(paused);
        RunAudio.SetPaused(movement, paused);
        RunAudio.SetPaused(timeCue, paused);
        RunAudio.SetPaused(ambience, paused);
        foreach (Mechanism loop in loops)
            if (loop.active) RunAudio.SetPaused(loop.source, paused);
    }

    [SerializeField] private AudioClip footstep, jump, landing;
    [SerializeField, Min(.1f)] private float stride = 1.45f;
    private Rigidbody2D body;
    private float previousX, previousInput, walked;
    private bool hasGround, wasGrounded;
    private uint disableCount;

    private void Jumped()
    {
        hasGround = true;
        RunAudio.Play(movement, jump);
    }

    private void FixedUpdate()
    {
        if (!player.isActiveAndEnabled || restart.IsTransitionPending || disableCount != player.DisableCount)
        {
            Silence();
            disableCount = player.DisableCount;
            wasGrounded = hasGround = false;
            walked = 0;
            return;
        }

        ObserveClock();
        bool grounded = player.IsGrounded;
        float input = player.EffectiveHorizontalInput;
        float delta = body.position.x - previousX;
        if (hasGround && grounded && !wasGrounded)
            RunAudio.Play(movement, landing);

        // The displacement belongs to the previous physics step.
        if (grounded && wasGrounded && input * previousInput > 0 && delta * input > .0001f)
        {
            if (walked == 0 || walked >= stride)
            {
                RunAudio.Play(movement, footstep);
                walked = 0;
            }
            walked += Mathf.Abs(delta);
        }
        else
            walked = 0;

        hasGround |= grounded;
        wasGrounded = grounded;
        previousInput = input;
        previousX = body.position.x;
    }

    [SerializeField] private AudioClip shuttleLoop, bladeLoop, doorLoop, tickingLoop, ambienceLoop;
    [SerializeField] private AudioClip freeze, resume;
    [SerializeField] private MovingPlatform[] shuttles;
    [SerializeField] private RotatingBlade[] blades;
    [SerializeField] private MovingDoor[] doors;

    private readonly System.Collections.Generic.List<Mechanism> loops = new();
    private bool running, resumePending;

    private sealed class Mechanism
    {
        internal AudioSource source;
        internal Rigidbody2D body;
        internal bool rotating;
        internal bool active;
    }

    private void AddLoop(AudioClip clip, Component machine = null)
    {
        loops.Add(new Mechanism
        {
            source = RunAudio.Voice(gameObject, 0, clip),
            body = machine ? machine.GetComponent<Rigidbody2D>() : null,
            rotating = machine is RotatingBlade
        });
    }

    private void Silence()
    {
        running = resumePending = false;
        foreach (Mechanism loop in loops)
        {
            loop.source.volume = 0;
            loop.source.Pause();
            loop.active = false;
        }
    }

    private void ObserveClock()
    {
        if (!clock.isActiveAndEnabled)
        {
            Silence();
            return;
        }

        float m = clock.SpeedMultiplier;
        bool moving = m > 0;
        if (running && !moving && clock.State == EnvironmentalTimeController.ResumptionState.Frozen &&
            (!player.IsGrounded || player.HasHorizontalInput))
        {
            RunAudio.Play(timeCue, freeze);
            resumePending = true;
        }
        if (moving && resumePending)
        {
            RunAudio.Play(timeCue, resume);
            resumePending = false;
        }
        running = moving;
        ambience.volume = ambienceGain * Mathf.Lerp(.35f, 1, m);

        foreach (Mechanism loop in loops)
        {
            Rigidbody2D motor = loop.body;
            bool active = moving && (!motor || (motor.simulated && (loop.rotating
                ? motor.angularVelocity != 0 : motor.linearVelocity.sqrMagnitude > 0)));
            AudioSource source = loop.source;
            source.volume = active ? machineryGain * m : 0;
            source.pitch = Mathf.Lerp(.65f, 1, m);
            if (active == loop.active)
                continue;
            loop.active = active;
            if (!active)
                source.Pause();
            else
            {
                source.UnPause();
                if (!source.isPlaying)
                    source.Play();
            }
        }
    }
}
