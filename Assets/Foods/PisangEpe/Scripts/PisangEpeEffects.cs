using System;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// The parts of the pisang epe animation that an FBX can't carry: the bananas browning on the grill and getting
/// glazed with palm-sugar sauce, the smoke off the charcoal, and the showcase plate changing colour per flavour.
/// Put this on the imported PisangEpe model (the "Model" object of the PisangEpe prefab).
/// The FBX animation drives it through the scale of these empties, so it follows the Timeline by itself:
///   P1_Bakar_[n], P2_Glaze_[n]   scale.x = 1 + how far the colour change is (0 to 1)
///   FX_Asap_Arang                 scale = how strong the smoke is (~0 = off); its position is where it starts
///   P3_PiringWarna                scale = the plate's colour (r, g, b)
/// Made by export_pisang_epe.py (food_animations/Pisang Epe/unity_export). Everything runs in the model's
/// own space, so it scales and tilts together with the card.
/// </summary>
[DisallowMultipleComponent]
[AddComponentMenu("Pisang Epe/Pisang Epe Effects")]
public class PisangEpeEffects : MonoBehaviour
{
    [Serializable]
    public class ColourChange
    {
        [Tooltip("Empty whose scale.x - 1 says how far the change is")]
        public string driver;
        public MeshRenderer renderer;
        [Tooltip("Material once the change is done")]
        public Material after;
        [Tooltip("Transparent copy of After, only used while the colour changes")]
        public Material afterFade;

        [NonSerialized] public Transform driverTransform;
        [NonSerialized] public Material before;
        [NonSerialized] public MeshRenderer fade;
        [NonSerialized] public float shown = -1f;
    }

    [Header("Browning and glaze")]
    public ColourChange[] colourChanges = new ColourChange[0];

    [Header("Showcase plate colour")]
    public MeshRenderer plate;
    public string plateDriver = "P3_PiringWarna";

    [Header("Smoke off the charcoal (metres and seconds, at model scale 1)")]
    public Material smokeMaterial;
    [Range(0f, 1f)] public float smokeOpacity = 0.09f;
    public Color smokeColor = new Color(0.62f, 0.6f, 0.57f);
    public float smokePerSecond = 30f;
    public Vector2 smokeLifetime = new Vector2(1.6f, 2.6f);
    public Vector2 smokeSize = new Vector2(0.03f, 0.06f);
    public Vector2 smokeRiseSpeed = new Vector2(0.035f, 0.06f);
    [Tooltip("The smoke comes out of an oval this big over the charcoal (x along the grill, z across)")]
    public Vector2 smokeArea = new Vector2(0.05f, 0.03f);
    public float turbulence = 0.006f;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    Transform smokeDriver, plateDriverTransform;
    ParticleSystem smoke;
    float smokeCarry;
    MaterialPropertyBlock fadeColor, plateColor;
    Vector3 plateShown = new Vector3(-1, -1, -1);

    void Awake()
    {
        fadeColor = new MaterialPropertyBlock();
        plateColor = new MaterialPropertyBlock();
        foreach (ColourChange change in colourChanges) SetUpColourChange(change);
        smokeDriver = Find("FX_Asap_Arang");
        plateDriverTransform = Find(plateDriver);
        smoke = MakeSmoke();
    }

    void LateUpdate()
    {
        foreach (ColourChange change in colourChanges) ShowColour(change);
        ShowPlate();
        if (smokeDriver != null)
        {
            float strength = smokeDriver.localScale.x;
            if (strength > 0.02f) EmitSmoke(Time.deltaTime, strength);
        }
    }

    // ------------------------------------------------------------ browning and glaze

    void SetUpColourChange(ColourChange change)
    {
        change.driverTransform = Find(change.driver);
        if (change.renderer == null) return;
        change.before = change.renderer.sharedMaterial;
        var fade = new GameObject(change.renderer.name + "_Fade");
        fade.transform.SetParent(change.renderer.transform, false);
        fade.AddComponent<MeshFilter>().sharedMesh = change.renderer.GetComponent<MeshFilter>().sharedMesh;
        var fr = fade.AddComponent<MeshRenderer>();
        fr.sharedMaterial = change.afterFade;
        fr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        fr.enabled = false;
        change.fade = fr;
    }

    void ShowColour(ColourChange change)
    {
        if (change.driverTransform == null || change.renderer == null) return;
        float blend = Mathf.Clamp01(change.driverTransform.localScale.x - 1f);
        if (Mathf.Approximately(blend, change.shown)) return;
        change.shown = blend;
        change.renderer.sharedMaterial = blend > 0.999f ? change.after : change.before;
        change.fade.enabled = blend > 0.001f && blend <= 0.999f;
        fadeColor.SetColor(BaseColor, new Color(1f, 1f, 1f, blend));
        change.fade.SetPropertyBlock(fadeColor);
    }

    // ------------------------------------------------------------ plate colour

    void ShowPlate()
    {
        if (plate == null || plateDriverTransform == null) return;
        Vector3 c = plateDriverTransform.localScale;
        if (c == plateShown) return;
        plateShown = c;
        plateColor.SetColor(BaseColor, new Color(c.x, c.y, c.z, 1f));
        plate.SetPropertyBlock(plateColor);
    }

    // ------------------------------------------------------------ smoke

    void EmitSmoke(float dt, float strength)
    {
        smokeCarry += smokePerSecond * strength * dt;
        Vector3 from = transform.InverseTransformPoint(smokeDriver.position);
        for (; smokeCarry >= 1f; smokeCarry -= 1f)
        {
            Vector2 spot = Random.insideUnitCircle;
            var p = new ParticleSystem.EmitParams();
            p.position = from + new Vector3(spot.x * smokeArea.x, 0.004f, spot.y * smokeArea.y);
            p.velocity = Vector3.up * Random.Range(smokeRiseSpeed.x, smokeRiseSpeed.y);
            p.startSize = Random.Range(smokeSize.x, smokeSize.y);
            p.startLifetime = Random.Range(smokeLifetime.x, smokeLifetime.y);
            p.rotation = Random.Range(0f, 360f);
            p.startColor = new Color(smokeColor.r, smokeColor.g, smokeColor.b, smokeOpacity * Mathf.Lerp(0.5f, 1f, strength));
            smoke.Emit(p, 1);
        }
    }

    ParticleSystem MakeSmoke()
    {
        var go = new GameObject("Smoke");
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
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0.5f, 0.6f), new GradientAlphaKey(0f, 1f) });
        color.color = new ParticleSystem.MinMaxGradient(g);
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.4f), new Keyframe(1f, 1.6f)));
        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);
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
        r.sharedMaterial = smokeMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        ps.Play();
        return ps;
    }

    Transform Find(string objectName)
    {
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
            if (t.name == objectName) return t;
        Debug.LogWarning($"PisangEpeEffects: no '{objectName}' under '{name}'. Put this script on the imported PisangEpe model.", this);
        return null;
    }
}
