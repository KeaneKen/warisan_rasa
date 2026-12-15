using System;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// The parts of the coto animation that an FBX can't carry: the rice water browning, the broth fading in over it,
/// the steam and the spice powder (Ampah Patang Pulo) pouring in.
/// Put this on the imported Coto model (the "Model" object of the Coto prefab).
/// The FBX animation drives it through these empties, so it follows the Timeline by itself:
///   Coto_TajinWarna   scale = colour of the rice water (r, g, b)
///   Coto_KuahAlpha    scale.x = 1 + how much the broth has faded in (0 to 1)
///   FX_Uap            scale 1 while the steam is on, ~0 when off; position = middle of the broth surface
///   FX_Rempah         scale 1 while the spice powder pours, ~0 when off; position = where it starts falling
///   FX_Rempah_Dasar   position = where the powder lands; scale.x = how wide it pours (radius)
/// Made by export_coto.py (food_animations/Coto/unity_export). Everything runs in the model's own space.
/// </summary>
[DisallowMultipleComponent]
[AddComponentMenu("Coto/Coto Effects")]
public class CotoEffects : MonoBehaviour
{
    [Header("Rice water and broth")]
    [Tooltip("Everything with the rice-water material (the rice water and its splashes)")]
    public Renderer[] tajin = new Renderer[0];
    public MeshRenderer kuah;
    [Tooltip("Transparent copy of the broth material, used while it fades in")]
    public Material kuahFade;

    [Header("Steam (metres and seconds, at model scale 1)")]
    public Material particleMaterial;
    [Range(0f, 1f)] public float steamOpacity = 0.06f;
    public float steamPerSecond = 24f;
    public Vector2 steamLifetime = new Vector2(1.8f, 2.8f);
    public Vector2 steamSize = new Vector2(0.03f, 0.06f);
    public Vector2 steamRiseSpeed = new Vector2(0.025f, 0.045f);
    [Tooltip("Radius of the broth surface the steam rises from")]
    public float steamRadius = 0.07f;
    public float turbulence = 0.005f;

    [Header("Spice powder")]
    public float powderPerSecond = 260f;
    public Vector2 powderSize = new Vector2(0.0015f, 0.003f);
    public float powderFallSpeed = 0.22f;
    public Color[] powderColours =
    {
        new Color(0.45f, 0.25f, 0.1f), new Color(0.6f, 0.38f, 0.15f), new Color(0.32f, 0.17f, 0.07f),
        new Color(0.7f, 0.45f, 0.12f), new Color(0.25f, 0.12f, 0.05f),
    };

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    Transform tajinDriver, alphaDriver, steamDriver, powderDriver, powderBottom;
    ParticleSystem steam, powder;
    float steamCarry, powderCarry;
    MaterialPropertyBlock tajinBlock, kuahBlock;
    Material kuahSolid;
    Vector3 tajinShown = new Vector3(-1, -1, -1);
    float alphaShown = -1f;

    void Awake()
    {
        tajinBlock = new MaterialPropertyBlock();
        kuahBlock = new MaterialPropertyBlock();
        tajinDriver = Find("Coto_TajinWarna");
        alphaDriver = Find("Coto_KuahAlpha");
        steamDriver = Find("FX_Uap");
        powderDriver = Find("FX_Rempah");
        powderBottom = Find("FX_Rempah_Dasar");
        if (kuah != null) kuahSolid = kuah.sharedMaterial;
        steam = MakeParticles("Steam", 200, -0.0f);
        powder = MakeParticles("Spice_Powder", 600, 0f);
    }

    void LateUpdate()
    {
        ShowTajin();
        ShowKuah();
        float dt = Time.deltaTime;
        if (steamDriver != null && steamDriver.localScale.x > 0.5f) EmitSteam(dt);
        if (powderDriver != null && powderBottom != null && powderDriver.localScale.x > 0.5f) EmitPowder(dt);
    }

    void ShowTajin()
    {
        if (tajinDriver == null) return;
        Vector3 c = tajinDriver.localScale;
        if (c == tajinShown) return;
        tajinShown = c;
        tajinBlock.SetColor(BaseColor, new Color(c.x, c.y, c.z, 1f));
        foreach (Renderer r in tajin)
            if (r != null) r.SetPropertyBlock(tajinBlock);
    }

    void ShowKuah()
    {
        if (alphaDriver == null || kuah == null) return;
        float a = Mathf.Clamp01(alphaDriver.localScale.x - 1f);
        if (Mathf.Approximately(a, alphaShown)) return;
        alphaShown = a;
        kuah.enabled = a > 0.001f;
        if (a > 0.999f)
        {
            kuah.sharedMaterial = kuahSolid;
            kuah.SetPropertyBlock(null);
        }
        else
        {
            kuah.sharedMaterial = kuahFade;
            kuahBlock.SetColor(BaseColor, new Color(1f, 1f, 1f, a));
            kuah.SetPropertyBlock(kuahBlock);
        }
    }

    void EmitSteam(float dt)
    {
        steamCarry += steamPerSecond * dt;
        Vector3 from = transform.InverseTransformPoint(steamDriver.position);
        for (; steamCarry >= 1f; steamCarry -= 1f)
        {
            Vector2 spot = Random.insideUnitCircle * steamRadius;
            var p = new ParticleSystem.EmitParams();
            p.position = from + new Vector3(spot.x, 0.005f, spot.y);
            p.velocity = Vector3.up * Random.Range(steamRiseSpeed.x, steamRiseSpeed.y);
            p.startSize = Random.Range(steamSize.x, steamSize.y);
            p.startLifetime = Random.Range(steamLifetime.x, steamLifetime.y);
            p.rotation = Random.Range(0f, 360f);
            p.startColor = new Color(1f, 0.97f, 0.92f, steamOpacity);
            steam.Emit(p, 1);
        }
    }

    void EmitPowder(float dt)
    {
        powderCarry += powderPerSecond * dt;
        Vector3 top = transform.InverseTransformPoint(powderDriver.position);
        Vector3 bottom = transform.InverseTransformPoint(powderBottom.position);
        float radius = powderBottom.localScale.x;
        float height = Mathf.Max(0.01f, top.y - bottom.y);
        for (; powderCarry >= 1f; powderCarry -= 1f)
        {
            Vector2 spot = Random.insideUnitCircle * radius;
            float speed = powderFallSpeed * Random.Range(0.85f, 1.15f);
            var p = new ParticleSystem.EmitParams();
            p.position = top + new Vector3(spot.x, Random.Range(-0.01f, 0.01f), spot.y);
            p.velocity = Vector3.down * speed;
            p.startSize = Random.Range(powderSize.x, powderSize.y);
            p.startLifetime = height / speed;        // gone when it reaches the rice water
            p.rotation = Random.Range(0f, 360f);
            Color c = powderColours[Random.Range(0, powderColours.Length)];
            p.startColor = new Color(c.r, c.g, c.b, 1f);
            powder.Emit(p, 1);
        }
    }

    ParticleSystem MakeParticles(string objectName, int max, float unused)
    {
        bool isSteam = objectName == "Steam";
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
        if (isSteam)
        {
            var color = ps.colorOverLifetime;
            color.enabled = true;
            var g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0.5f, 0.6f), new GradientAlphaKey(0f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(g);
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.45f), new Keyframe(1f, 1.4f)));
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
        }
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = particleMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        ps.Play();
        return ps;
    }

    Transform Find(string objectName)
    {
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
            if (t.name == objectName) return t;
        Debug.LogWarning($"CotoEffects: no '{objectName}' under '{name}'. Put this script on the imported Coto model.", this);
        return null;
    }
}
