using UnityEngine;

public class LightDotPool : MonoBehaviour
{
    public LightDot dotPrefab;
    [Range(512, 12000)] public int initialCount = 4000;

    LightDot[] pool;
    int index;

    void Awake()
    {
        pool = new LightDot[initialCount];
        for (int i = 0; i < initialCount; i++)
        {
            pool[i] = Instantiate(dotPrefab, transform);
            pool[i].gameObject.SetActive(false);
        }
    }

    public void Spawn(Vector3 pos, Vector3 normal, float life, float size)
    {
        index++;
        if (index >= pool.Length) index = 0;
        pool[index].Init(pos, normal, life, size);
    }
}
