using UnityEngine;

/// <summary>
/// Plays the baked Blender fluid sauce (from Jalangkote_with_sauce.fbx).
/// Put this on the imported Jalangkote model (the same top object as JalangkoteSteam).
/// Each simulated frame is its own mesh (SauceFluid_000, SauceFluid_001, ...). The FBX animation drives an
/// empty called "SauceFluid_Frame": its scale = (sauce mesh number + 2). This script shows only that mesh,
/// so the sauce follows Timeline/Animator exactly. After the last frame it shows the settled sauce
/// (SauceOnHalf, which moves with the half, and SaucePuddle on the plate).
/// </summary>
[DisallowMultipleComponent]
[AddComponentMenu("Jalangkote/Jalangkote Fluid")]
public class JalangkoteFluid : MonoBehaviour
{
    Transform driver;
    GameObject[] frames = new GameObject[0];
    GameObject[] settled = new GameObject[0];
    int shown = int.MinValue;

    void Awake()
    {
        driver = FindDeep(transform, "SauceFluid_Frame");
        if (driver == null)
        {
            Debug.LogWarning("JalangkoteFluid: no 'SauceFluid_Frame' under '" + name +
                             "'. Use Jalangkote_with_sauce.fbx and put this script on its top object.", this);
            enabled = false;
            return;
        }
        var list = new System.Collections.Generic.List<GameObject>();
        for (int i = 0; ; i++)
        {
            Transform t = FindDeep(transform, "SauceFluid_" + i.ToString("000"));
            if (t == null) break;
            list.Add(t.gameObject);
        }
        frames = list.ToArray();
        var after = new System.Collections.Generic.List<GameObject>();
        foreach (string n in new string[] { "SauceOnHalf", "SaucePuddle" })
        {
            Transform t = FindDeep(transform, n);
            if (t != null) after.Add(t.gameObject);
        }
        settled = after.ToArray();
        Show(-1);
    }

    void LateUpdate()
    {
        int idx = Mathf.RoundToInt(Mathf.Abs(driver.localScale.x)) - 2;
        if (idx != shown) Show(idx);
    }

    void Show(int idx)
    {
        shown = idx;
        for (int i = 0; i < frames.Length; i++)
            frames[i].SetActive(i == idx);
        bool done = idx >= frames.Length;
        foreach (GameObject g in settled)
            g.SetActive(done);
    }

    static Transform FindDeep(Transform t, string n)
    {
        if (t.name == n) return t;
        for (int i = 0; i < t.childCount; i++)
        {
            Transform r = FindDeep(t.GetChild(i), n);
            if (r != null) return r;
        }
        return null;
    }
}
