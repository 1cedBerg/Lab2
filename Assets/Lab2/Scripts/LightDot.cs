using UnityEngine;

public class LightDot : MonoBehaviour
{
    Transform cam;
    Renderer rend;
    MaterialPropertyBlock mpb;
    Material mat;
    int baseColorID, colorID;

    public bool debugLampPing = true;

    float life, maxLife;

    [Header("Lamp Notify")]
    public LayerMask lampMask;         // set to Lamp layer
    public float notifyRadius = 0.35f; // small sphere to catch lamps

    void Awake()
    {
        cam = Camera.main ? Camera.main.transform : null;
        rend = GetComponent<Renderer>();
        mpb  = new MaterialPropertyBlock();
        mat  = rend ? rend.sharedMaterial : null;
        baseColorID = Shader.PropertyToID("_BaseColor");
        colorID     = Shader.PropertyToID("_Color");
        gameObject.SetActive(false);
    }

    public void Init(Vector3 pos, Vector3 normal, float lifeTime, float size)
    {
        if (!cam && Camera.main) cam = Camera.main.transform;

        transform.position = pos + normal * 0.006f;              // avoid z-fighting
        transform.localScale = Vector3.one * size;
        if (cam) transform.rotation = Quaternion.LookRotation(transform.position - cam.position);

        life = lifeTime;
        maxLife = lifeTime;
        ApplyAlpha(1f);
        gameObject.SetActive(true);

        // 🔔 Notify nearby lamps immediately
        if (notifyRadius > 0f)
        {
#if UNITY_EDITOR
            if (debugLampPing) Debug.DrawRay(pos, Vector3.up * 0.01f, Color.magenta, 0.15f);
#endif
            var hits = Physics.OverlapSphere(pos, notifyRadius, lampMask, QueryTriggerInteraction.Collide);
            if (debugLampPing) Debug.Log($"[LightDot] Overlap @ {pos} r={notifyRadius} → hits:{hits.Length}");

            for (int i = 0; i < hits.Length; i++)
            {
                var lamp = hits[i].GetComponentInParent<LampBeacon>() ?? hits[i].GetComponent<LampBeacon>();
                if (lamp)
                {
                    if (debugLampPing) Debug.Log($"[LightDot] Igniting lamp: {lamp.name}");
                    lamp.Ignite();
                }
            }
        }
    }

    void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f) { gameObject.SetActive(false); return; }

        if (cam) transform.rotation = Quaternion.LookRotation(transform.position - cam.position);

        float t = Mathf.Clamp01(life / maxLife);
        ApplyAlpha(t * t); // ease-out fade
    }

    // ⬇️ Make ApplyAlpha a normal method at class scope
    void ApplyAlpha(float a)
    {
        if (!rend) return;

        rend.GetPropertyBlock(mpb);

        // default white with variable alpha
        Color c = Color.white; c.a = a;

        // Prefer _BaseColor (URP), fall back to _Color (Built-in)
        if (mat != null && mat.HasProperty(baseColorID))
            mpb.SetColor(baseColorID, c);
        else
            mpb.SetColor(colorID, c);

        rend.SetPropertyBlock(mpb);
    }
}
