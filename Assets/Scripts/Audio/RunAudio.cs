using UnityEngine;

[DisallowMultipleComponent]
public sealed class RunAudio : MonoBehaviour
{
    internal static RunAudio Current { get; private set; }

    [SerializeField] private AudioClip soundtrack;
    [SerializeField, Range(0, 1)] private float musicGain = .40f;
    [SerializeField, Range(0, 1)] private float eventGain = .75f;
    [SerializeField, Range(0, 1)] private float jingleGain = .65f;

    private AudioSource music, transition, impact, jingle;

    private void Awake()
    {
        if (Current != null && Current != this)
        {
            Destroy(gameObject);
            return;
        }

        Current = this;
        DontDestroyOnLoad(gameObject);
        music = Voice(gameObject, musicGain, soundtrack);
        transition = Voice(gameObject, eventGain);
        impact = Voice(gameObject, eventGain);
        jingle = Voice(gameObject, jingleGain);
    }

    internal static AudioSource Voice(GameObject owner, float gain, AudioClip loop = null)
    {
        AudioSource source = owner.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        source.volume = gain;
        source.clip = loop;
        source.loop = loop != null;
        return source;
    }

    internal static void Play(AudioSource source, AudioClip cue)
    {
        source.Stop();
        source.clip = cue;
        source.Play();
    }

    private void OnDestroy()
    {
        if (Current == this)
            Current = null;
    }

    [SerializeField, Min(.01f)] private float finalFade = .5f;
    private bool inGame, ending, paused;

    internal void EnterRoom()
    {
        SetPaused(false);
        if (fromMenu || retry)
            Play(transition, fromMenu ? gameStart : restartCue);
        fromMenu = retry = false;
        if (inGame && !ending)
            return;

        jingle.Stop();
        music.Stop();
        music.volume = musicGain;
        music.Play();
        inGame = true;
        ending = false;
    }

    internal void EnterMenu()
    {
        fromMenu = true;
        retry = inGame = ending = paused = false;
        lossDelay = 0;
        music.Stop();
        transition.Stop();
        impact.Stop();
        jingle.Stop();
    }

    internal void SetPaused(bool value)
    {
        if (paused == value)
            return;

        paused = value;
        SetPaused(music, value);
        SetPaused(transition, value);
        SetPaused(impact, value);
        SetPaused(jingle, value);
    }

    internal static void SetPaused(AudioSource source, bool value)
    {
        if (value) source.Pause();
        else source.UnPause();
    }

    internal void Finish()
    {
        ending = true;
        transition.Stop();
        CancelLoss();
        Play(jingle, win);
    }

    private void Update()
    {
        if (paused)
            return;
        if (lossDelay > 0)
        {
            lossDelay -= Time.unscaledDeltaTime;
            if (lossDelay <= 0)
                Play(jingle, lose);
        }
        if (!ending || !music.isPlaying)
            return;

        music.volume = Mathf.MoveTowards(music.volume, 0, musicGain * Time.unscaledDeltaTime / finalFade);
        if (music.volume == 0)
            music.Stop();
    }

    [SerializeField] private AudioClip deathCue, restartCue, roomComplete, gameStart, win, lose;
    private bool fromMenu, retry;
    private float lossDelay;

    internal void Died()
    {
        transition.Stop();
        jingle.Stop();
        Play(impact, deathCue);
        lossDelay = deathCue.length;
    }

    internal void Retrying() => retry = true;

    internal void Advance()
    {
        CancelLoss();
        Play(transition, roomComplete);
    }

    private void CancelLoss()
    {
        impact.Stop();
        jingle.Stop();
        lossDelay = 0;
    }
}
