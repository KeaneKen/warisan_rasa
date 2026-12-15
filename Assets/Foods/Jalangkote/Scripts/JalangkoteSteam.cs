using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Steam rising out of the torn-open jalangkote.
/// Put this on the imported Jalangkote model (the top object of the FBX).
/// The FBX animation switches the steam on: the empties "SteamPoint_L" / "SteamPoint_R"
/// are scaled to ~0 while the jalangkote is closed and to 1 from the moment it tears open,
/// so the steam stays in sync with Timeline or an Animator without any extra setup.
/// </summary>
[DisallowMultipleComponent]
[AddComponentMenu("Jalangkote/Jalangkote Steam")]
public class JalangkoteSteam : MonoBehaviour
{
    [Tooltip("Created automatically in Assets/JalangkoteSteam when you add this component. Keep it assigned so the shader is included in phone builds.")]
    public Material steamMaterial;

    [Header("Look (sizes and speeds are in metres at model scale 1)")]
    [Range(0f, 1f)] public float opacity = 0.09f;
    [Tooltip("Steam puffs per second, for each open half")]
    public float particlesPerSecond = 36f;
    public Vector2 lifetime = new Vector2(1.3f, 1.9f);
    public Vector2 startSize = new Vector2(0.026f, 0.042f);
    public Vector2 riseSpeed = new Vector2(0.030f, 0.050f);
    [Tooltip("Speed out of the open face, before the steam turns upward")]
    public Vector2 outSpeed = new Vector2(0.002f, 0.006f);
    [Tooltip("How much the steam wobbles sideways. Keep it small: from about 0.02 the puffs fly all over the place")]
    public float turbulence = 0.003f;

    [Header("Burst when it tears open")]
    [Tooltip("Extra steam right after it tears: particles per second are multiplied by this")]
    public float burstMultiplier = 3f;
    [Tooltip("How long the burst lasts (seconds)")]
    public float burstDuration = 0.8f;
    [Tooltip("The burst rises this much faster")]
    public float burstRiseBoost = 1.6f;

    static readonly string[] PointNames = { "SteamPoint_L", "SteamPoint_R" };
    static readonly string[] DirNames = { "SteamDir_L", "SteamDir_R" };

    class Emitter
    {
        public Transform point;
        public Transform dir;
        public ParticleSystem ps;
        public float carry;
        public float onTime = -1f;     // seconds since the steam switched on (-1 = off)
    }

    Emitter[] emitters = new Emitter[0];

    void Start()
    {
        if (steamMaterial == null)
            steamMaterial = BuildMaterial(BuildPuffTexture());

        var list = new System.Collections.Generic.List<Emitter>();
        for (int i = 0; i < PointNames.Length; i++)
        {
            Transform p = FindDeep(transform, PointNames[i]);
            Transform d = FindDeep(transform, DirNames[i]);
            if (p == null || d == null)
            {
                Debug.LogWarning("JalangkoteSteam: could not find '" + PointNames[i] + "' or '" + DirNames[i] +
                                 "' under '" + name + "'. Put this script on the imported Jalangkote model.", this);
                continue;
            }
            var go = new GameObject("Steam_" + PointNames[i].Substring(PointNames[i].Length - 1));
            go.transform.SetParent(transform, false);
            var e = new Emitter();
            e.point = p;
            e.dir = d;
            e.ps = go.AddComponent<ParticleSystem>();
            SetupParticles(e.ps);
            list.Add(e);
        }
        emitters = list.ToArray();
    }

    void SetupParticles(ParticleSystem ps)
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 5f;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Local;
        main.startSpeed = 0f;
        main.gravityModifier = 0f;
        main.maxParticles = 600;

        var emission = ps.emission;     // particles are emitted from LateUpdate instead
        emission.enabled = false;
        var shape = ps.shape;
        shape.enabled = false;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f),
                new GradientAlphaKey(0.55f, 0.55f), new GradientAlphaKey(0f, 1f) });
        col.color = new ParticleSystem.MinMaxGradient(g);

        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.45f), new Keyframe(1f, 1.25f)));

        var rot = ps.rotationOverLifetime;
        rot.enabled = true;
        rot.z = new ParticleSystem.MinMaxCurve(-0.35f, 0.35f);   // radians per second

        var noise = ps.noise;
        noise.enabled = true;
        noise.damping = false;
        noise.separateAxes = true;
        noise.quality = ParticleSystemNoiseQuality.Medium;
        noise.scrollSpeed = 0.3f;

        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.sharedMaterial = steamMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        ps.Play();
    }

    void LateUpdate()
    {
        float s = Mathf.Abs(transform.lossyScale.x);   // overall model scale (e.g. scaled down to fit a card)
        if (s < 1e-6f) return;
        Vector3 up = transform.up;

        foreach (var e in emitters)
        {
            var noise = e.ps.noise;
            noise.strengthX = turbulence * s;
            noise.strengthY = 0f;      // never pushed down or away from the opening
            noise.strengthZ = turbulence * s;
            noise.frequency = 10f / s;

            // the animation scales SteamPoint to ~0 while closed and to 1 once torn open
            bool on = e.point.gameObject.activeInHierarchy &&
                      e.point.localScale.x > 0.5f * Mathf.Abs(e.dir.localScale.x);
            if (!on) { e.carry = 0f; e.onTime = -1f; continue; }
            e.onTime = e.onTime < 0f ? 0f : e.onTime + Time.deltaTime;
            bool burst = e.onTime < burstDuration;
            float rate = particlesPerSecond * (burst ? burstMultiplier : 1f);
            float rise = burst ? burstRiseBoost : 1f;

            Vector3 c = e.point.position;
            Vector3 n = e.dir.position - c;               // out of the open face
            if (n.sqrMagnitude < 1e-12f) continue;
            n.Normalize();
            Vector3 t1 = Vector3.Cross(n, up);
            if (t1.sqrMagnitude < 1e-6f) t1 = Vector3.Cross(n, transform.forward);
            t1.Normalize();
            Vector3 t2 = Vector3.Cross(n, t1);

            e.carry += rate * Time.deltaTime;
            int count = Mathf.FloorToInt(e.carry);
            e.carry -= count;
            for (int k = 0; k < count; k++)
            {
                Vector2 rnd = Random.insideUnitCircle;
                var ep = new ParticleSystem.EmitParams();
                ep.position = c + (t1 * (rnd.x * 0.012f) + t2 * (rnd.y * 0.006f) + n * 0.002f) * s;
                ep.velocity = (n * Random.Range(outSpeed.x, outSpeed.y) * rise + up * Random.Range(riseSpeed.x, riseSpeed.y) * rise) * s;
                ep.startSize = Random.Range(startSize.x, startSize.y) * s;
                ep.startLifetime = Random.Range(lifetime.x, lifetime.y);
                ep.rotation = Random.Range(0f, 360f);
                ep.startColor = new Color(1f, 1f, 1f, opacity);
                e.ps.Emit(ep, 1);
            }
        }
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

    static Texture2D BuildPuffTexture()
    {
        const int N = 64;
        var tex = new Texture2D(N, N, TextureFormat.RGBA32, false);
        tex.name = "JalangkoteSteamPuff";
        tex.wrapMode = TextureWrapMode.Clamp;
        var px = new Color32[N * N];
        for (int y = 0; y < N; y++)
        {
            for (int x = 0; x < N; x++)
            {
                float dx = (x + 0.5f) / N * 2f - 1f;
                float dy = (y + 0.5f) / N * 2f - 1f;
                float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                a = a * a * (3f - 2f * a);
                float w = 0.5f * Mathf.PerlinNoise(x * 0.11f, y * 0.11f) + 0.5f * Mathf.PerlinNoise(x * 0.27f + 13f, y * 0.27f + 7f);
                a *= Mathf.Lerp(0.75f, 1f, w);
                px[y * N + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        return tex;
    }

    static Material BuildMaterial(Texture2D tex)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (sh == null) sh = Shader.Find("Sprites/Default");
        var m = new Material(sh);
        m.name = "JalangkoteSteam";
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
        if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
        if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);          // transparent
        if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0f);              // alpha blending
        if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        if (m.HasProperty("_SrcBlendAlpha")) m.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        if (m.HasProperty("_DstBlendAlpha")) m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
        m.SetOverrideTag("RenderType", "Transparent");
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        return m;
    }

#if UNITY_EDITOR
    // Runs when the component is added in the Editor: saves the material as an asset,
    // so the steam shader is included when you build to a phone.
    void Reset()
    {
        CreateMaterialAsset();
    }

    [ContextMenu("Create steam material asset")]
    void CreateMaterialAsset()
    {
        if (steamMaterial != null) return;
        const string folder = "Assets/JalangkoteSteam";
        const string matPath = folder + "/JalangkoteSteam.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets", "JalangkoteSteam");
            Texture2D tex = BuildPuffTexture();
            AssetDatabase.CreateAsset(tex, folder + "/JalangkoteSteamPuff.asset");
            mat = BuildMaterial(tex);
            AssetDatabase.CreateAsset(mat, matPath);
            AssetDatabase.SaveAssets();
        }
        steamMaterial = mat;
        EditorUtility.SetDirty(this);
    }
#endif
}
