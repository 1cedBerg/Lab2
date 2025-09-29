using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class WispLightBurst : MonoBehaviour
{
    
    [Header("References (auto-wires if left empty)")]
    public PlayerLook look;
    public FPSMovement move;
    public Camera cam;                 // use this camera for origin/forward
    public LightDotPool dotPool;

    [Header("Burst Settings")]
    public KeyCode burstKey = KeyCode.Mouse0;
    [Range(100, 4000)] public int raysPerBurst = 1200;
    [Range(2f, 40f)] public float maxDistance = 18f;
    public LayerMask hitMask = ~0;

    [Tooltip("If true, spray in all directions around the camera. If false, use a forward cone.")]
    public bool fullSphere = false;    // runtime-togglable
    [Range(1f, 160f)] public float coneAngle = 70f;
    [Tooltip("How long we emit rays and keep input frozen.")]
    public float emitDuration = 0.15f;

    [Header("Dots")]
    public float dotLifetime = 3.0f;
    public float dotSize = 0.04f;

    [Header("Cooldown")]
    public float burstCooldown = 1.25f;

    [Header("Audio")]
    [Tooltip("Played when bursting in CONE mode")]
    public AudioClip burstConeClip;
    [Tooltip("Played when bursting in SPHERE mode")]
    public AudioClip burstSphereClip;
    [Range(0f,1f)] public float burstVolume = 1f;

    [Tooltip("Played when toggling cone <-> sphere")]
    public AudioClip toggleClip;
    [Range(0f,1f)] public float toggleVolume = 1f;

    [Header("Controls")]
    public KeyCode toggleKey = KeyCode.Q;  // press to switch cone/full-sphere

    [Header("Debug UI")]
    public bool showModeHUD = true;        // small text top-left with mode/cooldown

    float lastBurstEnd = -999f;
    bool emitting;

    AudioSource _src; // internal audio source for one-shots

    void Reset() => AutoWire();
    void OnValidate() { if (!Application.isPlaying) AutoWire(); }
    void Awake() { AutoWire(); }

    void AutoWire()
    {
        if (!look)
            look = GetComponent<PlayerLook>() ?? GetComponentInParent<PlayerLook>() ?? FindFirstObjectByType<PlayerLook>();
        if (!move)
            move = GetComponent<FPSMovement>() ?? GetComponentInParent<FPSMovement>() ?? FindFirstObjectByType<FPSMovement>();

        if (!cam)
        {
            if (look && look.camTransform) cam = look.camTransform.GetComponent<Camera>();
            if (!cam) cam = Camera.main;
        }

        if (!dotPool)
            dotPool = FindFirstObjectByType<LightDotPool>();

        // Ensure we have a 3D one-shot source
        _src = GetComponent<AudioSource>();
        if (!_src) _src = gameObject.AddComponent<AudioSource>();
        _src.playOnAwake = false;
        _src.spatialBlend = 1f;                    // 3D
        _src.rolloffMode = AudioRolloffMode.Linear;
        _src.minDistance = 2f;
        _src.maxDistance = 20f;
    }


// ... inside Update():
void Update()
{
    // If the game is paused, do nothing (prevents input & mid-burst spamming)
    if (Time.timeScale == 0f) return;

    // Toggle cone <-> sphere
    if (Input.GetKeyDown(toggleKey))
    {
        fullSphere = !fullSphere;
        if (toggleClip) _src.PlayOneShot(toggleClip, toggleVolume);
    }

    // Fire burst
    bool canBurst = !emitting && Time.time >= lastBurstEnd + burstCooldown;
    if (canBurst && Input.GetKeyDown(burstKey))
        StartCoroutine(DoBurst());
}

public void CancelBurst()
{
    if (!emitting) return;
    emitting = false;
    StopAllCoroutines();
    if (look) look.inputLocked = false;
    if (move) move.inputLocked = false;
}


    // Replace the top of DoBurst() and the while condition:
IEnumerator DoBurst()
{
    emitting = true;

    if (look) look.inputLocked = true;
    if (move) move.inputLocked = true;

    if (fullSphere)
    {
        if (burstSphereClip) _src.PlayOneShot(burstSphereClip, burstVolume);
    }
    else
    {
        if (burstConeClip) _src.PlayOneShot(burstConeClip, burstVolume);
    }

    // Use unscaled time so short bursts finish even if you pause mid-burst
    float start = Time.unscaledTime;
    float endUnscaled = start + emitDuration;

    Transform camT = cam ? cam.transform : (look && look.camTransform ? look.camTransform : transform);
    int emitted = 0;

    while (emitting && Time.unscaledTime < endUnscaled)   // <-- unscaled + emitting flag
    {
        // If the game just got paused, bail out cleanly
        if (Time.timeScale == 0f) break;

        int remaining = raysPerBurst - emitted;
        int toEmit = Mathf.Clamp(
            Mathf.CeilToInt(remaining * (Time.deltaTime / Mathf.Max((endUnscaled - Time.unscaledTime), 0.0001f))),
            1, remaining
        );

        Vector3 origin = camT.position;
        Vector3 forward = camT.forward;

        for (int i = 0; i < toEmit; i++)
        {
            Vector3 dir = fullSphere ? Random.onUnitSphere
                                     : RandomDirectionInCone(forward, coneAngle * 0.5f);

            if (Physics.Raycast(origin, dir, out RaycastHit hit, maxDistance, hitMask, QueryTriggerInteraction.Ignore))
            {
                if (dotPool) dotPool.Spawn(hit.point, hit.normal, dotLifetime, dotSize);
#if UNITY_EDITOR
                Debug.DrawLine(origin, hit.point, Color.cyan, 0.15f);
#endif
            }
        }

        emitted += toEmit;
        yield return null;
    }

    emitting = false;
    lastBurstEnd = Time.time;

    if (look) look.inputLocked = false;
    if (move) move.inputLocked = false;
}

    Vector3 RandomDirectionInCone(Vector3 forward, float halfAngleDeg)
    {
        // Uniform-ish sample inside cone around 'forward'
        float u = Random.value;
        float v = Random.value;
        float theta = 2f * Mathf.PI * v;
        float cosHalf = Mathf.Cos(halfAngleDeg * Mathf.Deg2Rad);
        float z = Mathf.Lerp(1f, cosHalf, u);
        float r = Mathf.Sqrt(1f - z * z);
        Vector3 local = new Vector3(r * Mathf.Cos(theta), r * Mathf.Sin(theta), z);
        return Quaternion.FromToRotation(Vector3.forward, forward) * local;
    }

    // Tiny HUD so players (and you) see current mode/cooldown while testing
    void OnGUI()
    {
        if (!showModeHUD) return;
        GUI.Label(new Rect(10, 10, 560, 22), $"Mode: {(fullSphere ? "Full Sphere" : $"Cone {coneAngle:0}°")}  |  Toggle: {toggleKey}");
        float cd = Mathf.Max(0f, (lastBurstEnd + burstCooldown) - Time.time);
        GUI.Label(new Rect(10, 28, 560, 22), cd > 0f ? $"Cooldown: {cd:0.00}s" : $"Ready (press {burstKey})");
    }
}
