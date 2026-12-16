using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class FoodStepTrackerTests
{
    static readonly string[] FoodIds = { "coto", "konro", "jalangkote", "pisang_ijo", "pisang_epe" };
    const string AnimationTrackName = "Model";

    GameObject temporaryObject;

    [TearDown]
    public void DestroyTemporaryObject()
    {
        if (temporaryObject != null)
        {
            Object.DestroyImmediate(temporaryObject);
        }
    }

    [TestCaseSource(nameof(FoodIds))]
    public void GetCurrentClipName_InMiddleOfEachModelClip_ReturnsThatClip(string id)
    {
        FoodDatabase database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);
        FoodData food = database.FindById(id);
        TimelineAsset timeline = LoadTimelineInSameFolder(food);
        TrackAsset modelTrack = FindModelTrack(timeline);
        Assert.IsNotNull(modelTrack, $"{id} Timeline has no '{AnimationTrackName}' track.");

        temporaryObject = new GameObject("FoodStepTrackerTest");
        PlayableDirector director = temporaryObject.AddComponent<PlayableDirector>();
        director.playableAsset = timeline;
        FoodStepTracker tracker = temporaryObject.AddComponent<FoodStepTracker>();

        foreach (TimelineClip clip in modelTrack.GetClips())
        {
            director.time = clip.start + clip.duration / 2;

            Assert.AreEqual(clip.displayName, tracker.GetCurrentClipName(), $"{id} at {director.time:0.00} s");
        }
    }

    static TimelineAsset LoadTimelineInSameFolder(FoodData food)
    {
        string folder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(food)).Replace('\\', '/');
        string[] timelineGuids = AssetDatabase.FindAssets("t:TimelineAsset", new[] { folder });
        Assert.AreEqual(1, timelineGuids.Length, $"Expected one Timeline in {folder}.");

        string timelinePath = AssetDatabase.GUIDToAssetPath(timelineGuids[0]);
        return AssetDatabase.LoadAssetAtPath<TimelineAsset>(timelinePath);
    }

    static TrackAsset FindModelTrack(TimelineAsset timeline)
    {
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
