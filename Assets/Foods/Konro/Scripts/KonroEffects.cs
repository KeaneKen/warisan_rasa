using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The parts of the konro animation that an FBX can't carry: the broth turning from clear to black,
/// the steam, the broth splashes and the lime juice.
/// Put this on the imported Konro model (the "Model" object of the Konro prefab).
/// The FBX animation drives it through the scale of these empties, so it follows the Timeline by itself:
///   KuahBlend   scale = 1 + how black the broth is (0 to 1)
///   FX_...      scale 1 while the effect is on, ~0 while it is off; its position is where the effect starts
/// Everything runs in the model's own space, so it scales and tilts together with the card.
/// </summary>
[DisallowMultipleComponent]
[AddComponentMenu("Konro/Konro Effects")]
public class KonroEffects : MonoBehaviour
{
    [Header("Broth")]
    public Material clearBroth;
    public Material blackBroth;
    [Tooltip("Same as Black Broth but transparent; only used while the colour changes")]
    public Material blackBrothFade;

    [Header("Steam (metres and seconds, at model scale 1)")]
    public Material steamMaterial;
    [Range(0f, 1f)] public float steamOpacity = 0.05f;
    public float steamPerSecond = 30f;
    public Vector2 steamLifetime = new Vector2(2f, 3.2f);
    public Vector2 steamSize = new Vector2(0.07f, 0.11f);
    public Vector2 steamRiseSpeed = new Vector2(0.035f, 0.055f);
    [Tooltip("The steam comes out of a disc this big on the broth")]
    public float steamRadius = 0.045f;
    public float steamTurbulence = 0.006f;

    [Header("Splashes and lime juice")]
    public Material splashMaterial;
    public Material limeMaterial;
    public Mesh dropMesh;

    const float Gravity = 9.81f;
    const float SplashRadius = 0.014f, SplashSeconds = 2f / 30f;

    class Effect
    {
        public Transform driver;
        public ParticleSystem particles;
        public int count;           // drops in one splash
        public float speed, spread; // metres per second
        public int left;
        public float carry;
        public bool wasOn;
    }

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    Transform brothDriver, steamDriver, limeDriver;
    MeshRenderer broth, brothFade;
    MaterialPropertyBlock fadeColor;
    ParticleSystem steam, lime;
    float steamCarry, limeCarry, shownBlend = -1f;
    readonly List<Effect> splashes = new List<Effect>();

    void Awake()
    {
        brothDriver = Find("KuahBlend");
        steamDriver = Find("FX_Asap");
        limeDriver = Find("FX_Peras_Jeruk");
        Transform brothObject = Find("Kuah");
        if (brothObject != null) broth = brothObject.GetComponent<MeshRenderer>();
        if (brothDriver == null || steamDriver == null || limeDriver == null || broth == null)
        {
            enabled = false;
            return;
        }

        var fade = new GameObject("Kuah_Fade");
        fade.transform.SetParent(broth.transform, false);
        fade.transform.position += transform.up * (0.0001f * transform.lossyScale.y);   // just above the clear broth
        fade.AddComponent<MeshFilter>().sharedMesh = broth.GetComponent<MeshFilter>().sharedMesh;
        brothFade = fade.AddComponent<MeshRenderer>();
        brothFade.sharedMaterial = blackBrothFade;
        brothFade.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        fadeColor = new MaterialPropertyBlock();

        steam = MakeSteam();
        ParticleSystem drops = MakeDrops("Kuah_Drops", splashMaterial);
        lime = MakeDrops("Jeruk_Drops", limeMaterial);
        AddSplash("FX_Percikan_Kluwak", drops, 22, 0.45f, 0.20f);
        AddSplash("FX_Percikan_Iga_1", drops, 55, 0.75f, 0.34f);
        AddSplash("FX_Percikan_Iga_2", drops, 55, 0.75f, 0.34f);
        AddSplash("FX_Percikan_Jeruk", drops, 20, 0.40f, 0.18f);
        AddSplash("FX_Percikan_Iga_1_Kembali", drops, 22, 0.45f, 0.22f);
        AddSplash("FX_Percikan_Iga_1_Turun", drops, 30, 0.45f, 0.22f);
    }

    void LateUpdate()
    {
        ShowBroth(Mathf.Clamp01(brothDriver.localScale.x - 1f));

        float dt = Time.deltaTime;
        if (IsOn(steamDriver)) EmitSteam(dt);
        if (IsOn(limeDriver)) EmitLime(dt);
        foreach (Effect splash in splashes) EmitSplash(splash, dt);
    }

    void ShowBroth(float blend)
    {
        if (Mathf.Approximately(blend, shownBlend)) return;
        shownBlend = blend;
        broth.sharedMaterial = blend > 0.999f ? blackBroth : clearBroth;
        brothFade.enabled = blend > 0.001f && blend <= 0.999f;
        fadeColor.SetColor(BaseColor, new Color(1f, 1f, 1f, blend));
        brothFade.SetPropertyBlock(fadeColor);
    }

    void EmitSteam(float dt)
    {
        steamCarry += steamPerSecond * dt;
        for (; steamCarry >= 1f; steamCarry -= 1f)
        {
            Vector2 spot = Random.insideUnitCircle * steamRadius;
            var p = new ParticleSystem.EmitParams();
            p.position = LocalPosition(steamDriver) + new Vector3(spot.x, 0.02f, spot.y);
            p.velocity = Vector3.up * Random.Range(steamRiseSpeed.x, steamRiseSpeed.y);
            p.startSize = Random.Range(steamSize.x, steamSize.y);
            p.startLifetime = Random.Range(steamLifetime.x, steamLifetime.y);
            p.rotation = Random.Range(0f, 360f);
            p.startColor = new Color(1f, 1f, 1f, steamOpacity);
            steam.Emit(p, 1);
        }
    }

    void EmitLime(float dt)
    {
        limeCarry += 109f * dt;     // 80 drops in 22 frames
        for (; limeCarry >= 1f; limeCarry -= 1f)
        {
            Vector2 spot = Random.insideUnitCircle * 0.009f;
            EmitDrop(lime, LocalPosition(limeDriver) + new Vector3(spot.x, 0f, spot.y),
                Vector3.down * 0.18f + Random.insideUnitSphere * 0.05f, Random.Range(0.0017f, 0.0034f), 16f / 30f);
        }
    }

    void EmitSplash(Effect splash, float dt)
    {
        bool on = IsOn(splash.driver);
        if (on && !splash.wasOn)
        {
            splash.left = splash.count;
            splash.carry = 0f;
        }
        splash.wasOn = on;
        if (splash.left <= 0) return;

        splash.carry += splash.count / SplashSeconds * dt;
        for (; splash.carry >= 1f && splash.left > 0; splash.carry -= 1f, splash.left--)
        {
            Vector2 spot = Random.insideUnitCircle * SplashRadius;
            EmitDrop(splash.particles, LocalPosition(splash.driver) + new Vector3(spot.x, 0f, spot.y),
                Vector3.up * splash.speed + Random.insideUnitSphere * splash.spread,
                Random.Range(0.0015f, 0.0036f), 14f / 30f * Random.Range(0.7f, 1f));
        }
    }

    static void EmitDrop(ParticleSystem particles, Vector3 position, Vector3 velocity, float size, float lifetime)
    {
        var p = new ParticleSystem.EmitParams();
        p.position = position;
        p.velocity = velocity;
        p.startSize = size;
        p.startLifetime = lifetime;
        particles.Emit(p, 1);
    }

    void AddSplash(string driverName, ParticleSystem particles, int count, float speed, float spread)
    {
        Transform driver = Find(driverName);
        if (driver != null)
            splashes.Add(new Effect { driver = driver, particles = particles, count = count, speed = speed, spread = spread });
    }

    ParticleSystem MakeParticles(string objectName, Material material, int max)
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
        main.maxParticles = max;
        var emission = ps.emission;     // particles are emitted from LateUpdate instead
        emission.enabled = false;
        var shape = ps.shape;
        shape.enabled = false;
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        return ps;
    }

    ParticleSystem MakeDrops(string objectName, Material material)
    {
        ParticleSystem ps = MakeParticles(objectName, material, 250);
        var force = ps.forceOverLifetime;
        force.enabled = true;
        force.space = ParticleSystemSimulationSpace.Local;
        force.y = -Gravity;
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Mesh;
        r.alignment = ParticleSystemRenderSpace.Local;
        r.mesh = dropMesh;
        ps.Play();
        return ps;
    }

    ParticleSystem MakeSteam()
    {
        ParticleSystem ps = MakeParticles("Steam", steamMaterial, 200);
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
        noise.separateAxes = true;      // sideways only, so it never sinks back into the bowl
        noise.strengthX = steamTurbulence;
        noise.strengthY = 0f;
        noise.strengthZ = steamTurbulence;
        noise.frequency = 10f;
        noise.scrollSpeed = 0.3f;
        ps.Play();
        return ps;
    }

    Vector3 LocalPosition(Transform t) => transform.InverseTransformPoint(t.position);

    static bool IsOn(Transform driver) => driver.localScale.x > 0.5f;

    Transform Find(string objectName)
    {
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
            if (t.name == objectName) return t;
        Debug.LogWarning($"KonroEffects: no '{objectName}' under '{name}'. Put this script on the imported Konro model.", this);
        return null;
    }
}
