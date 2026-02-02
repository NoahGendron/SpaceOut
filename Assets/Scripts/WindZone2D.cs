using UnityEngine;

public class WindZoneRectangle2D : MonoBehaviour
{
    [Header("Wind Area")]
    [Tooltip("Wind direction = transform.up. Range is forward.")]
    public float range = 6f;

    [Tooltip("Half-width of the wind zone, perpendicular to transform.up.")]
    public float halfWidth = 3f;

    [Header("Wind Force")]
    [Tooltip("Wind strength at the source (near the platform).")]
    public float baseWindStrength = 20f;

    [Tooltip("Exponent for falloff. 1 = linear. 2-4 = stronger near start, weaker far away.")]
    public float falloffExponent = 1.5f;

    [Tooltip("Optional cap on speed along wind direction (0 = no cap).")]
    public float maxWindSpeed = 0f;

    [Header("Filter")]
    public LayerMask affectedLayers = ~0;

    private void FixedUpdate()
    {
        Vector2 n = transform.up;               // forward direction
        Vector2 t = new Vector2(-n.y, n.x);     // sideways
        Vector2 origin = transform.position;

        // OverlapBox center & rotation
        Vector2 center = origin + n * (range * 0.5f);
        Vector2 size = new Vector2(halfWidth * 2f, range);
        float angle = transform.eulerAngles.z;

        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, angle, affectedLayers);

        foreach (var h in hits)
        {
            Rigidbody2D rb = h.attachedRigidbody;
            if (rb == null) continue;

            Vector2 rel = rb.position - origin;

            // Forward distance (0 = at platform, range = at end)
            float dForward = Vector2.Dot(rel, n);
            if (dForward <= 0f || dForward > range) continue;

            // Side distance
            float dSide = Vector2.Dot(rel, t);
            if (Mathf.Abs(dSide) > halfWidth) continue;

            // ---- DISTANCE FALLOFF ----
            // t = 0 near source, t = 1 near far end
            float tNorm = dForward / range;

            // Shape falloff curve (exponential / smooth)
            float strengthFactor = Mathf.Pow(1f - tNorm, falloffExponent);

            float windStrength = baseWindStrength * strengthFactor;

            // Apply wind
            rb.AddForce(n * windStrength * rb.mass, ForceMode2D.Force);

            // Optional max speed
            if (maxWindSpeed > 0f)
            {
                float v = Vector2.Dot(rb.linearVelocity, n);
                if (v > maxWindSpeed)
                {
                    rb.linearVelocity -= n * (v - maxWindSpeed);
                }
            }
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Vector2 n = transform.up;
        Vector2 t = new Vector2(-n.y, n.x);
        Vector2 origin = transform.position;

        Vector2 a = origin + t * halfWidth;
        Vector2 b = origin - t * halfWidth;

        Vector2 a2 = a + n * range;
        Vector2 b2 = b + n * range;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawLine(a2, b2);
        Gizmos.DrawLine(a, a2);
        Gizmos.DrawLine(b, b2);

        // Direction arrow
        Vector2 mid = origin + n * (range * 0.5f);
        Gizmos.DrawLine(origin, origin + n * range);
        Gizmos.DrawSphere(mid, 0.1f);
    }
#endif
}
