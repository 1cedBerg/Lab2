using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[DisallowMultipleComponent]
public class LampManager : MonoBehaviour
{
    public static LampManager Instance { get; private set; }

    [Header("UI (optional)")]
    public TextMeshProUGUI messageText;
    public float messageShowSeconds = 2f;

    public event Action<int,int> OnLampCountsChanged; // lit, total

    readonly HashSet<LampBeacon> all = new HashSet<LampBeacon>();
    int litCount;

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        var lamps = FindObjectsByType<LampBeacon>(FindObjectsSortMode.None);
        foreach (var lamp in lamps) Register(lamp);
        UpdateHud(false);
    }

    public void Register(LampBeacon lamp)
    {
        if (!lamp) return;
        if (all.Add(lamp))
        {
            Recount();
        }
    }

    public void NotifyLit(LampBeacon _)
    {
        Recount();
        UpdateHud(true);
    }

    void Recount()
    {
        int total = 0, lit = 0;
        foreach (var l in all) { if (!l) continue; total++; if (l.isLit) lit++; }
        litCount = lit;

        OnLampCountsChanged?.Invoke(litCount, total);
    }

    void UpdateHud(bool flash)
    {
        if (!messageText) return;
        int total = 0; foreach (var l in all) if (l) total++;

        messageText.text = $"You’ve illuminated {litCount} of {total} lamps";
        messageText.alpha = 1f;
        StopAllCoroutines();
        if (flash) StartCoroutine(FadeOut());

        // if you prefer it to always stay, comment the fade
    }

    System.Collections.IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(messageShowSeconds);
        float t=0f, dur=0.4f;
        while (t<dur) { t+=Time.deltaTime; messageText.alpha = 1f - (t/dur); yield return null; }
        messageText.alpha = 0f;
    }

    public (int lit, int total) GetCounts()
    {
        int total=0, lit=0;
        foreach (var l in all) { if (!l) continue; total++; if (l.isLit) lit++; }
        return (lit,total);
    }

    public bool AllLit()
    {
        var (lit,total) = GetCounts();
        return total > 0 && lit >= total;
    }
}
