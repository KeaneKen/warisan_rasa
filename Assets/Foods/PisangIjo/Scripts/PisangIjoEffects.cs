using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// The parts of the pisang ijo animation that an FBX can't carry: the syrup and milk drizzles growing,
/// the bubur and the shaved ice turning red with syrup, the steam over the warm bubur and the cold mist over the ice.
/// Put this on the imported PisangIjo model (the "Model" object of the PisangIjo prefab).
/// The FBX animation drives it through the scale of these empties, so it follows the Timeline by itself:
///   Grow_[name]   scale.x = 1 + how much of the drizzle is drawn (0 to 1); each vertex has in UV.x when it appears
///   BuburBlend, EsBlend   scale.x = 1 + how far the colour change is (0 to 1)
///   FX_...        scale 1 while the effect is on, ~0 while it is off; its position is where the effect starts
/// Made by export_pisang_ijo.py (food_animations/Pisang Ijo/unity_export). Everything runs in the model's
/// own space, so it scales and tilts together with the card.
/// </summary>
[DisallowMultipleComponent]
[AddComponentMenu("Pisang Ijo/Pisang Ijo Effects")]
public class PisangIjoEffects : MonoBehaviour
{
    [Serializable]
    public class ColourChange
    {
        [Tooltip("Empty whose scale.x - 1 says how far the change is")]
        public string driver;
        public MeshRenderer[] renderers = new MeshRenderer[0];
        [Tooltip("Material of each renderer once the change is done (same order)")]
        public Material[] after = new Material[0];
        [Tooltip("Transparent copy of After, only used while the colour changes (same order)")]
        public Material[] afterFade = new Material[0];

        [NonSerialized] public Transform driverTransform;
        [NonSerialized] public Material[] before;
        [NonSerialized] public MeshRenderer[] fades;
        [NonSerialized] public float shown = -1f;
    }

    [Header("Drizzles and colour")]
    [Tooltip("Objects whose triangles appear as their Grow_ empty says")]
    public string[] growing = { "Jejak_Sirup", "Jejak_Susu" };
    public ColourChange[] colourChanges = new ColourChange[0];

    [Header("Steam over the bubur (metres and seconds, at model scale 1)")]
    public Material steamMaterial;
    [Range(0f, 1f)] public float steamOpacity = 0.045f;
    public float steamPerSecond = 26f;
    public Vector2 steamLifetime = new Vector2(1.8f, 2.8f);
    public Vector2 steamSize = new Vector2(0.06f, 0.1f);
    public Vector2 steamRiseSpeed = new Vector2(0.03f, 0.05f);
    [Tooltip("The steam comes out of an oval this big over the bubur (x along the plate, z across)")]
    public Vector2 steamArea = new Vector2(0.13f, 0.05f);

    [Header("Cold mist over the shaved ice")]
    [Range(0f, 1f)] public float mistOpacity = 0.06f;
    public float mistPerSecond = 18f;
    public Vector2 mistLifetime = new Vector2(2.2f, 3.4f);
    public Vector2 mistSize = new Vector2(0.04f, 0.07f);
    [Tooltip("Cold air sinks: it drifts out sideways and a little down")]
    public Vector2 mistDriftSpeed = new Vector2(0.008f, 0.018f);
    public Vector2 mistArea = new Vector2(0.09f, 0.03f);
    public float turbulence = 0.006f;

    class Growth
    {
        public Transform driver;
        public Mesh mesh;
        public int[] sortedTriangles;   // by when they appear
        public float[] appearAt;        // per triangle, same order
        public int shownCount = -1;
    }

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    readonly List<Growth> growths = new List<Growth>();
    Transform steamDriver, mistDriver;
    ParticleSystem steam, mist;
    float steamCarry, mistCarry;
    MaterialPropertyBlock fadeColor;

    void Awake()
    {
        fadeColor = new MaterialPropertyBlock();
        foreach (string objectName in growing) AddGrowth(objectName);
        foreach (ColourChange change in colourChanges) SetUpColourChange(change);

        steamDriver = Find("FX_Uap_Bubur");
        mistDriver = Find("FX_Kabut_Es");
        steam = MakeSteam("Steam", steamOpacity);
        mist = MakeSteam("Cold_Mist", mistOpacity);
    }

    void LateUpdate()
    {
        foreach (Growth growth in growths) ShowGrowth(growth);
        foreach (ColourChange change in colourChanges) ShowColour(change);

        float dt = Time.deltaTime;
        if (steamDriver != null && IsOn(steamDriver)) EmitSteam(dt);
        if (mistDriver != null && IsOn(mistDriver)) EmitMist(dt);
    }

    // ------------------------------------------------------------ drizzles

    void AddGrowth(string objectName)
    {
        Transform part = Find(objectName);
        Transform driver = Find("Grow_" + objectName);
        if (part == null || driver == null) return;
        var filter = part.GetComponent<MeshFilter>();
        if (filter == null || filter.sharedMesh == null) return;

        Mesh mesh = Instantiate(filter.sharedMesh);
        mesh.name = filter.sharedMesh.name + " (growing)";
        filter.sharedMesh = mesh;
        var uv = new List<Vector2>();
        mesh.GetUVs(0, uv);
        int[] triangles = mesh.triangles;
        int count = triangles.Length / 3;
        var order = new int[count];
        var appear = new float[count];
        for (int t = 0; t < count; t++)
        {
            order[t] = t;
            appear[t] = Mathf.Max(uv[triangles[3 * t]].x, uv[triangles[3 * t + 1]].x, uv[triangles[3 * t + 2]].x);
        }
        Array.Sort((float[])appear.Clone(), order);
        var sorted = new int[triangles.Length];
        var sortedAppear = new float[count];
        for (int t = 0; t < count; t++)
        {
            int from = order[t];
            sorted[3 * t] = triangles[3 * from];
            sorted[3 * t + 1] = triangles[3 * from + 1];
            sorted[3 * t + 2] = triangles[3 * from + 2];
            sortedAppear[t] = appear[from];
        }
        mesh.triangles = sorted;    // full mesh, in growing order; bounds stay those of the whole drizzle
        growths.Add(new Growth { driver = driver, mesh = mesh, sortedTriangles = sorted, appearAt = sortedAppear });
    }

    static void ShowGrowth(Growth growth)
    {
        float progress = growth.driver.localScale.x - 1f;
        int count = UpperBound(growth.appearAt, progress + 0.0001f);
        if (count == growth.shownCount) return;
        growth.shownCount = count;
        growth.mesh.SetTriangles(growth.sortedTriangles, 0, count * 3, 0, false);
    }

    static int UpperBound(float[] sorted, float value)
    {
        int lo = 0, hi = sorted.Length;
        while (lo < hi)
        {
            int mid = (lo + hi) / 2;
            if (sorted[mid] <= value) lo = mid + 1; else hi = mid;
        }
        return lo;
    }

    // ------------------------------------------------------------ syrup colour

    void SetUpColourChange(ColourChange change)
    {
        change.driverTransform = Find(change.driver);
        change.before = new Material[change.renderers.Length];
        change.fades = new MeshRenderer[change.renderers.Length];
        for (int i = 0; i < change.renderers.Length; i++)
        {
            MeshRenderer r = change.renderers[i];
            if (r == null) continue;
            change.before[i] = r.sharedMaterial;
            var fade = new GameObject(r.name + "_Fade");
            fade.transform.SetParent(r.transform, false);
            fade.AddComponent<MeshFilter>().sharedMesh = r.GetComponent<MeshFilter>().sharedMesh;
            var fr = fade.AddComponent<MeshRenderer>();
            fr.sharedMaterial = change.afterFade[i];
            fr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            fr.enabled = false;
            change.fades[i] = fr;
        }
    }

    void ShowColour(ColourChange change)
    {
        if (change.driverTransform == null) return;
        float blend = Mathf.Clamp01(change.driverTransform.localScale.x - 1f);
        if (Mathf.Approximately(blend, change.shown)) return;
        change.shown = blend;
        fadeColor.SetColor(BaseColor, new Color(1f, 1f, 1f, blend));
        for (int i = 0; i < change.renderers.Length; i++)
        {
            if (change.renderers[i] == null) continue;
            change.renderers[i].sharedMaterial = blend > 0.999f ? change.after[i] : change.before[i];
            change.fades[i].enabled = blend > 0.001f && blend <= 0.999f;
            change.fades[i].SetPropertyBlock(fadeColor);
        }
    }

    // ------------------------------------------------------------ steam and mist

    void EmitSteam(float dt)
    {
        steamCarry += steamPerSecond * dt;
        for (; steamCarry >= 1f; steamCarry -= 1f)
        {
            Vector2 spot = Random.insideUnitCircle;
            var p = new ParticleSystem.EmitParams();
            p.position = LocalPosition(steamDriver) + new Vector3(spot.x * steamArea.x, 0.015f, spot.y * steamArea.y);
            p.velocity = Vector3.up * Random.Range(steamRiseSpeed.x, steamRiseSpeed.y);
            p.startSize = Random.Range(steamSize.x, steamSize.y);
            p.startLifetime = Random.Range(steamLifetime.x, steamLifetime.y);
            p.rotation = Random.Range(0f, 360f);
            p.startColor = new Color(1f, 1f, 1f, steamOpacity);
            steam.Emit(p, 1);
        }
    }

    void EmitMist(float dt)
    {
        mistCarry += mistPerSecond * dt;
        for (; mistCarry >= 1f; mistCarry -= 1f)
        {
            Vector2 spot = Random.insideUnitCircle;
            var p = new ParticleSystem.EmitParams();
            p.position = LocalPosition(mistDriver) + new Vector3(spot.x * mistArea.x, 0f, spot.y * mistArea.y);
            Vector3 outwards = new Vector3(spot.x, 0f, spot.y).normalized;
            p.velocity = (outwards - Vector3.up * 0.35f) * Random.Range(mistDriftSpeed.x, mistDriftSpeed.y);
            p.startSize = Random.Range(mistSize.x, mistSize.y);
            p.startLifetime = Random.Range(mistLifetime.x, mistLifetime.y);
            p.rotation = Random.Range(0f, 360f);
            p.startColor = new Color(0.93f, 0.97f, 1f, mistOpacity);
            mist.Emit(p, 1);
        }
    }

    ParticleSystem MakeSteam(string objectName, float opacity)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.startSpeed = 0f;
        main.maxParticles = 200;
        var emission = ps.emission;     // particles are emitted from LateUpdate instead
        emission.enabled = false;
        var shape = ps.shape;
        shape.enabled = false;
        var color = ps.colorOverLifetime;
        color.enabled = true;
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0.5f, 0.6f), new GradientAlphaKey(0f, 1f) });
        color.color = new ParticleSystem.MinMaxGradient(g);
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.45f), new Keyframe(1f, 1.3f)));
        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-0.35f, 0.35f);
        var noise = ps.noise;
        noise.enabled = true;
        noise.damping = false;
        noise.quality = ParticleSystemNoiseQuality.Medium;
        noise.separateAxes = true;      // sideways only
        noise.strengthX = turbulence;
        noise.strengthY = 0f;
        noise.strengthZ = turbulence;
        noise.frequency = 10f;
        noise.scrollSpeed = 0.3f;
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = steamMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        ps.Play();
        return ps;
    }

    Vector3 LocalPosition(Transform t) => transform.InverseTransformPoint(t.position);

    static bool IsOn(Transform driver) => driver.localScale.x > 0.5f;

    Transform Find(string objectName)
    {
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
            if (t.name == objectName) return t;
        Debug.LogWarning($"PisangIjoEffects: no '{objectName}' under '{name}'. Put this script on the imported PisangIjo model.", this);
        return null;
    }
}
