using UnityEditor;
using UnityEngine;

/// <summary>
/// Konro's FBX has a key on every frame. Unity's smooth curves overshoot where something switches on or off
/// in one frame (parts briefly shrink, flip or jerk), so this makes every curve go straight from key to key.
/// Runs by itself when a konro, pisang ijo or pisang epe FBX is imported (they switch parts on and off the same way).
/// </summary>
class KonroImport : AssetPostprocessor
{
    void OnPostprocessAnimation(GameObject root, AnimationClip clip)
    {
        if (!assetPath.StartsWith("Assets/Foods/Konro/") && !assetPath.StartsWith("Assets/Foods/PisangIjo/")
            && !assetPath.StartsWith("Assets/Foods/PisangEpe/")) return;
        EditorCurveBinding[] bindings = AnimationUtility.GetCurveBindings(clip);
        var curves = new AnimationCurve[bindings.Length];
        for (int i = 0; i < bindings.Length; i++)
        {
            Keyframe[] keys = AnimationUtility.GetEditorCurve(clip, bindings[i]).keys;
            for (int k = 0; k < keys.Length; k++)
            {
                if (k > 0) keys[k].inTangent = Slope(keys[k - 1], keys[k]);
                if (k < keys.Length - 1) keys[k].outTangent = Slope(keys[k], keys[k + 1]);
                keys[k].weightedMode = WeightedMode.None;
            }
            if (keys.Length > 0)
            {
                keys[0].inTangent = 0f;
                keys[keys.Length - 1].outTangent = 0f;
            }
            curves[i] = new AnimationCurve(keys);
        }
        AnimationUtility.SetEditorCurves(clip, bindings, curves);
    }

    static float Slope(Keyframe a, Keyframe b) => (b.value - a.value) / (b.time - a.time);
}
