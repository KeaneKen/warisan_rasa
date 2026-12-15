using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

/// <summary>
/// Plays a food's Timeline (animation + narration). Put it on the food prefab, next to the PlayableDirector.
/// AR scene: the ImageTarget calls Play when the card is found and Pause when it is lost.
/// 3D-view scene: tick Play On Start.
/// After the narration ends, the last looping clip keeps looping silently until Replay is called.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(PlayableDirector))]
public class FoodPlayer : MonoBehaviour
{
    [Tooltip("Start by itself when the scene opens (3D view). Leave off in AR, where the card starts it.")]
    [SerializeField] bool playOnStart;
    [Tooltip("Effects that don't run on the Timeline but must pause with it (e.g. the steam script).")]
    [SerializeField] Behaviour[] pauseWithTimeline = new Behaviour[0];

    PlayableDirector director;
    double lastLoopLength;      // 0 = the last clip doesn't loop
    bool playing;

    void Awake()
    {
        director = GetComponent<PlayableDirector>();
        lastLoopLength = FindLastLoopLength(director.playableAsset as TimelineAsset);
    }

    void Start()
    {
        if (playOnStart) Play();
    }

    /// <summary>Starts from the beginning the first time, continues where it paused after that.</summary>
    public void Play()
    {
        playing = true;
        director.Play();
        SetEffectsPaused(false);
    }

    /// <summary>Pauses the animation, the narration and the effects together.</summary>
    public void Pause()
    {
        if (!playing) return;   // Vuforia also reports "lost" once at startup
        playing = false;
        director.Pause();
        SetEffectsPaused(true);
    }

    /// <summary>Back to the beginning (for a replay button). If the card is lost, it starts once it's found again.</summary>
    public void Replay()
    {
        director.time = 0;
    }

    void Update()
    {
        // The Timeline ends with two silent loops of the last clip (added by FoodNarration).
        // Jumping back one loop while in the last one lands on the same pose, with no narration there.
        if (playing && lastLoopLength > 0 && director.time >= director.duration - lastLoopLength * 0.5)
            director.time -= lastLoopLength;
    }

    void SetEffectsPaused(bool paused)
    {
        foreach (Behaviour effect in pauseWithTimeline)
            if (effect != null) effect.enabled = !paused;
        foreach (ParticleSystem particles in GetComponentsInChildren<ParticleSystem>(true))
        {
            if (paused) particles.Pause(false);
            else if (particles.isPaused) particles.Play(false);
        }
    }

    static double FindLastLoopLength(TimelineAsset timeline)
    {
        if (timeline == null) return 0;
        TimelineClip last = timeline.GetOutputTracks().OfType<AnimationTrack>()
            .SelectMany(track => track.GetClips()).OrderBy(clip => clip.end).LastOrDefault();
        AnimationClip animation = last != null ? last.animationClip : null;
        return animation != null && animation.isLooping ? animation.length : 0;
    }
}
