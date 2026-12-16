using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[RequireComponent(typeof(PlayableDirector))]
public class FoodStepTracker : MonoBehaviour
{
    // FoodNarration creates the food animation track with this name.
    const string AnimationTrackName = "Model";

    PlayableDirector director;
    TrackAsset animationTrack;

    void Awake()
    {
        director = GetComponent<PlayableDirector>();
        animationTrack = FindAnimationTrack(director.playableAsset as TimelineAsset);
    }

    public string GetCurrentClipName()
    {
        if (animationTrack == null)
        {
            return string.Empty;
        }

        double time = director.time;

        foreach (TimelineClip clip in animationTrack.GetClips())
        {
            if (time >= clip.start && time < clip.end)
            {
                return clip.displayName;
            }
        }

        return string.Empty;
    }

    static TrackAsset FindAnimationTrack(TimelineAsset timeline)
    {
        if (timeline == null)
        {
            return null;
        }

        foreach (TrackAsset track in timeline.GetOutputTracks())
        {
            if (track is AnimationTrack && track.name == AnimationTrackName)
            {
                return track;
            }
        }

        return null;
    }
}
