using UnityEngine;

public class GlowPulseScale : MonoBehaviour
{
    public float speed = 2f;       // hur snabbt den pulserar
    public float scaleAmount = 0.1f; // hur mycket den "andas" (10%)

    Vector3 baseScale;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        float t = (Mathf.Sin(Time.time * speed) + 1f) * 0.5f; // 0 → 1 → 0
        float scale = 1f + t * scaleAmount;

        transform.localScale = baseScale * scale;
    }
}
