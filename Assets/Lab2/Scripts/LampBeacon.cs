using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class LampBeacon : MonoBehaviour
{
    [Header("Light")]
    public Light pointLight;              // keep disabled in prefab
    public float targetIntensity = 4f;
    public float fadeInTime = 0.35f;
    public float range = 10f;

    [Header("Emissive (optional)")]
    public Renderer[] emissiveRenderers;
    public Color emissiveColor = new Color(1f, 0.9f, 0.6f);
    public float emissiveBoost = 3.5f;

    [Header("FX (optional)")]
    public ParticleSystem vfxIgnite;

    [Header("Sound")]
    public AudioClip igniteClip;          // drag a clip here
    [Range(0f, 1f)] public float igniteVolume = 1f;

    [HideInInspector] public bool isLit;

    MaterialPropertyBlock mpb;
    int emissionID, baseColorID, colorID;
    AudioSource _src;                     // created on Awake

    void Awake()
    {
        mpb = new MaterialPropertyBlock();
        emissionID  = Shader.PropertyToID("_EmissionColor");
        baseColorID = Shader.PropertyToID("_BaseColor");
        colorID     = Shader.PropertyToID("_Color");

        // Light defaults
        if (pointLight)
        {
            pointLight.enabled = false;
            pointLight.intensity = 0f;
            pointLight.range = range;
        }
        ApplyEmissive(0f);

        // Ensure an AudioSource exists and is configured for 3D one-shots
        _src = GetComponent<AudioSource>();
        if (_src == null) _src = gameObject.AddComponent<AudioSource>();
        _src.playOnAwake = false;
        _src.spatialBlend = 1f;                  // 3D
        _src.rolloffMode = AudioRolloffMode.Linear;
        _src.minDistance = 2f;
        _src.maxDistance = 18f;
    }

    void OnEnable()
    {
        LampManager.Instance?.Register(this);
    }

    public void Ignite()
    {
        if (isLit) return;
        isLit = true;

        StopAllCoroutines();
        StartCoroutine(FadeIn());

        if (vfxIgnite) vfxIgnite.Play();
        if (igniteClip) _src.PlayOneShot(igniteClip, igniteVolume);

        LampManager.Instance?.NotifyLit(this);
    }

    IEnumerator FadeIn()
    {
        if (pointLight)
        {
            pointLight.gameObject.SetActive(true);
            pointLight.type = LightType.Point;
            pointLight.shadows = LightShadows.None; // cheaper
            pointLight.renderMode = LightRenderMode.ForcePixel;
            pointLight.intensity = 0f;
            pointLight.range = range;
            pointLight.enabled = true;
            Debug.Log($"[LampBeacon] Enabling light on {name}");
        }

        float t = 0f;
        while (t < fadeInTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / fadeInTime);
            if (pointLight) pointLight.intensity = Mathf.Lerp(0f, targetIntensity, k);
            ApplyEmissive(k);
            yield return null;
        }

        if (pointLight) pointLight.intensity = targetIntensity;
        ApplyEmissive(1f);
        yield break;
    }

    void ApplyEmissive(float k)
    {
        if (emissiveRenderers == null) return;
        Color e = emissiveColor * (emissiveBoost * k);
        foreach (var r in emissiveRenderers)
        {
            if (!r) continue;
            r.GetPropertyBlock(mpb);
            if (r.sharedMaterial && r.sharedMaterial.HasProperty(emissionID))
                mpb.SetColor(emissionID, e);
            else if (r.sharedMaterial && r.sharedMaterial.HasProperty(baseColorID))
                mpb.SetColor(baseColorID, new Color(e.r, e.g, e.b, k));
            else
                mpb.SetColor(colorID, new Color(e.r, e.g, e.b, k));
            r.SetPropertyBlock(mpb);
        }
    }

    // Visualize the lamp's catch radius (if you added a trigger collider on it)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        float r = 0.5f;
        var sc = GetComponent<SphereCollider>();
        if (sc) r = sc.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z);
        Gizmos.DrawWireSphere(transform.position, r);
    }
}
