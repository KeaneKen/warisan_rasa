using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;

/// <summary>
/// Lines up a food's Timeline with its narration. One audio file per animation clip.
/// Put the files in the "Audio" folder next to this asset, named [asset prefix]_[clip name]
/// (e.g. Jalangkote_01_Appear.wav), or drag them into the slots. The Timeline updates by itself,
/// also when a file is replaced by a new recording.
/// Looping clips are repeated in whole loops until their audio ends; other clips hold on their last frame.
/// With Min Speed below 1, a clip whose audio is longer first plays slower (down to that speed) and only holds
/// for whatever time is still left. At 1 (the default) the animation speed never changes.
/// Optional sound effects (e.g. pisang ijo's ASMR) go on their own "Sounds" track, at a frame inside a clip,
/// so they stay with the animation when a narration file gets longer or shorter.
/// </summary>
[CreateAssetMenu(menuName = "Warisan Rasa/Food Narration")]
public class FoodNarration : ScriptableObject
{
    [Serializable]
    public class Step
    {
        public string clip;
        public AudioClip audio;
    }

    [Serializable]
    public class Sound
    {
        public string clip;
        [Tooltip("Frame of the animation clip (0 = its first frame) where the sound starts")]
        public int frame;
        public AudioClip audio;
    }

    const string ModelTrack = "Model", NarrationTrack = "Narration", CameraTrack = "ViewCamera", SoundTrack = "Sounds";
    const int SilentEndLoops = 2;   // FoodPlayer loops inside these after the narration

    public string filePrefix;
    public TimelineAsset timeline;
    [Tooltip("The FBX with the cut animation clips")]
    public GameObject model;
    [Tooltip("The 3D-view camera FBX with the same clips (leave empty if the food has none)")]
    public GameObject viewCamera;
    public Step[] steps = new Step[0];
    public Sound[] sounds = new Sound[0];
    [Tooltip("Slowest speed a non-looping clip may play at to fill a longer narration (1 = never slower, only hold)")]
    [Range(0.3f, 1f)] public float minSpeed = 1f;

    public void Sync()
    {
        if (timeline == null || model == null) return;
        FillEmptySlots();

        var modelTrack = GetTrack<AnimationTrack>(ModelTrack);
        var narrationTrack = GetTrack<AudioTrack>(NarrationTrack);
        var cameraTrack = viewCamera != null ? GetTrack<AnimationTrack>(CameraTrack) : null;

        var clipStarts = new System.Collections.Generic.Dictionary<string, double>();
        var clipSpeeds = new System.Collections.Generic.Dictionary<string, double>();
        double fps = 30;
        double start = 0;
        for (int i = 0; i < steps.Length; i++)
        {
            Step step = steps[i];
            AnimationClip animation = FindAnimation(model, step.clip);
            if (animation == null) return;

            fps = animation.frameRate;
            clipStarts[step.clip] = start;
            double length = Math.Round(animation.length * fps) / fps;
            double audioLength = AudioLength(step.audio);
            double duration, speed = 1;
            if (animation.isLooping)
            {
                double loops = Math.Max(1, Math.Ceiling(audioLength / length - 1e-6));
                if (i == steps.Length - 1) loops += SilentEndLoops;
                duration = loops * length;
            }
            else
            {
                if (audioLength > length) speed = Math.Max(Math.Min(minSpeed, 1), length / audioLength);
                duration = Math.Max(length / speed, Math.Ceiling(audioLength * fps - 1e-6) / fps);
            }
            clipSpeeds[step.clip] = speed;

            PlaceAnimation(modelTrack, step.clip, animation, start, duration, speed);
            if (cameraTrack != null)
            {
                AnimationClip cameraAnimation = FindAnimation(viewCamera, step.clip);
                if (cameraAnimation == null) return;
                if (Math.Abs(cameraAnimation.length - animation.length) > 0.001f || cameraAnimation.isLooping != animation.isLooping)
                    Debug.LogError($"{name}: '{step.clip}' has a different length or loop setting in {viewCamera.name} than in {model.name}.", this);
                PlaceAnimation(cameraTrack, step.clip, cameraAnimation, start, duration, speed);
            }
            PlaceAudio(narrationTrack, step, start, audioLength > 0 ? audioLength : length);
            start += duration;
        }

        if (sounds.Length > 0) PlaceSounds(clipStarts, clipSpeeds, fps);
        Save();
    }

    void FillEmptySlots()
    {
        string folder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(this)).Replace('\\', '/') + "/Audio";
        if (!AssetDatabase.IsValidFolder(folder)) return;
        var files = AssetDatabase.FindAssets("t:AudioClip", new[] { folder }).Select(AssetDatabase.GUIDToAssetPath).ToArray();
        foreach (Step step in steps)
        {
            if (step.audio != null) continue;
            string file = files.FirstOrDefault(f => string.Equals(Path.GetFileNameWithoutExtension(f),
                filePrefix + "_" + step.clip, StringComparison.OrdinalIgnoreCase));
            step.audio = file != null ? AssetDatabase.LoadAssetAtPath<AudioClip>(file) : null;
        }
    }

    AnimationClip FindAnimation(GameObject fbx, string clipName)
    {
        AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(fbx))
            .OfType<AnimationClip>().FirstOrDefault(c => c.name == clipName);
        if (clip == null)
            Debug.LogError($"{name}: no animation clip '{clipName}' in {fbx.name}. The Timeline was not fully updated.", this);
        return clip;
    }

    T GetTrack<T>(string trackName) where T : TrackAsset, new()
    {
        return timeline.GetOutputTracks().OfType<T>().FirstOrDefault(t => t.name == trackName)
            ?? timeline.CreateTrack<T>(null, trackName);
    }

    static TimelineClip FindClip(TrackAsset track, string clipName)
    {
        return track.GetClips().FirstOrDefault(c => c.displayName.StartsWith(clipName, StringComparison.Ordinal));
    }

    static void PlaceAnimation(AnimationTrack track, string clipName, AnimationClip animation, double start, double duration, double speed)
    {
        TimelineClip clip = FindClip(track, clipName) ?? track.CreateClip<AnimationPlayableAsset>();
        var asset = (AnimationPlayableAsset)clip.asset;
        asset.clip = animation;
        asset.removeStartOffset = false;    // keep the positions from Blender (the camera needs this)
        clip.displayName = clipName;
        clip.start = start;
        clip.duration = duration;
        clip.clipIn = 0;
        clip.timeScale = speed;
        EditorUtility.SetDirty(asset);
    }

    static void PlaceAudio(AudioTrack track, Step step, double start, double duration)
    {
        TimelineClip clip = FindClip(track, step.clip) ?? track.CreateClip<AudioPlayableAsset>();
        var asset = (AudioPlayableAsset)clip.asset;
        asset.clip = step.audio;
        // a "Transisi" clip is meant to be silent (e.g. the finished dish shrinking away after the history)
        clip.displayName = step.audio != null || step.clip.Contains("Transisi") ? step.clip : step.clip + " (no audio yet)";
        clip.start = start;
        clip.duration = duration;
        clip.clipIn = 0;
        clip.timeScale = 1;
        EditorUtility.SetDirty(asset);
    }

    void PlaceSounds(System.Collections.Generic.Dictionary<string, double> clipStarts,
        System.Collections.Generic.Dictionary<string, double> clipSpeeds, double fps)
    {
        var track = GetTrack<AudioTrack>(SoundTrack);
        foreach (TimelineClip old in track.GetClips().ToArray()) timeline.DeleteClip(old);
        foreach (Sound sound in sounds)
        {
            if (sound.audio == null) continue;
            if (!clipStarts.TryGetValue(sound.clip, out double clipStart))
            {
                Debug.LogError($"{name}: sound '{sound.audio.name}' is on clip '{sound.clip}', which is not in the clip list.", this);
                continue;
            }
            TimelineClip clip = track.CreateClip<AudioPlayableAsset>();
            ((AudioPlayableAsset)clip.asset).clip = sound.audio;
            clip.displayName = sound.audio.name;
            clip.start = clipStart + sound.frame / fps / clipSpeeds[sound.clip];
            clip.duration = AudioLength(sound.audio);
            EditorUtility.SetDirty(clip.asset);
        }
    }

    static double AudioLength(AudioClip audio)
    {
        return audio != null ? (double)audio.samples / audio.frequency : 0;
    }

    void Save()
    {
        foreach (TrackAsset track in timeline.GetOutputTracks()) EditorUtility.SetDirty(track);
        EditorUtility.SetDirty(timeline);
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssetIfDirty(timeline);
        AssetDatabase.SaveAssetIfDirty(this);
        if (TimelineEditor.inspectedAsset == timeline)
            TimelineEditor.Refresh(RefreshReason.ContentsAddedOrRemoved);
    }

    public static void SyncAll()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(FoodNarration)))
            AssetDatabase.LoadAssetAtPath<FoodNarration>(AssetDatabase.GUIDToAssetPath(guid)).Sync();
    }
}

/// <summary>Syncs when an audio file is added, replaced, moved or deleted.</summary>
class FoodNarrationAudioWatcher : AssetPostprocessor
{
    static readonly string[] AudioTypes = { ".wav", ".mp3", ".ogg", ".aif", ".aiff" };

    static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        if (!imported.Concat(deleted).Concat(moved).Any(p => AudioTypes.Contains(Path.GetExtension(p).ToLowerInvariant()))) return;
        EditorApplication.delayCall -= FoodNarration.SyncAll;
        EditorApplication.delayCall += FoodNarration.SyncAll;
    }
}

[CustomEditor(typeof(FoodNarration))]
class FoodNarrationEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var narration = (FoodNarration)target;
        serializedObject.Update();
        EditorGUI.BeginChangeCheck();
        DrawPropertiesExcluding(serializedObject, "m_Script", "steps");

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Narration", EditorStyles.boldLabel);
        SerializedProperty steps = serializedObject.FindProperty("steps");
        for (int i = 0; i < steps.arraySize; i++)
        {
            SerializedProperty step = steps.GetArrayElementAtIndex(i);
            string clip = step.FindPropertyRelative("clip").stringValue;
            SerializedProperty audio = step.FindPropertyRelative("audio");
            var file = audio.objectReferenceValue as AudioClip;
            EditorGUILayout.PropertyField(audio, new GUIContent(clip + (file != null ? $"  ({file.length:0.0} s)" : "")));
        }
        EditorGUILayout.Space();
        EditorGUILayout.PropertyField(steps, new GUIContent("Clip list (only needed for a new food)"), true);

        bool changed = EditorGUI.EndChangeCheck();
        serializedObject.ApplyModifiedProperties();
        if (GUILayout.Button("Line up Timeline now") || changed) narration.Sync();
    }
}
