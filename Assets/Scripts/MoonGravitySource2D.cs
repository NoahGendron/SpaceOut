using System.Collections.Generic;
using UnityEngine;

public class MoonGravitySource2D : MonoBehaviour
{
    [Header("Mode")]
    [Tooltip("Off = radial (planet) gravity. On = directional pad / magnetic panel.")]
    public bool useDirectionalPadMode = false;

    [Header("Radial Moon Gravity")]
    [Tooltip("Positive value, pulls toward moon center, e.g. 15, 25.")]
    public float gravityStrength = 20f;

    [Tooltip("How far this moon attracts the player.")]
    public float gravityRange = 20f;

    [Tooltip("Higher = takes priority over other moons.")]
    public int priority = 0;

    [Tooltip("Percentage of gravityRange where gravity stays at full strength (0–1).")]
    [Range(0f, 1f)]
    public float fullStrengthRadiusPercent = 0.7f;

    [Tooltip("Multiplier at the very edge of the gravity range (0 = almost no gravity, 1 = same as center).")]
    [Range(0f, 1f)]
    public float edgeMultiplier = 0.1f;

    [Tooltip("Curve exponent for the falloff. Higher = more exponential/steep near the edge.")]
    public float falloffExponent = 2f;

    [Header("Directional Pad Settings")]
    [Tooltip("How far along transform.up this pad attracts the player.")]
    public float padRange = 8f;

    [Tooltip("Half-width sideways around the pad center where gravity is active.")]
    public float padHalfWidth = 3f;

    [Tooltip("Gravity strength in pad mode (0 = use gravityStrength).")]
    public float padGravityStrength = 0f;

    private static readonly List<MoonGravitySource2D> moons = new();

    private void OnEnable()
    {
        if (!moons.Contains(this))
            moons.Add(this);
    }

    private void OnDisable()
    {
        moons.Remove(this);
    }

    // ---------- PUBLIC API ----------

    public Vector2 GetGravity(Vector2 position)
    {
        if (useDirectionalPadMode)
            return GetDirectionalPadGravity(position);
        else
            return GetRadialGravity(position);
    }

    public Vector2 GetUpDirection(Vector2 position)
    {
        if (useDirectionalPadMode)
        {
            // Up = feet direction = transform.up
            return ((Vector2)transform.up).normalized;
        }
        else
        {
            Vector2 toCenter = (Vector2)transform.position - position;
            if (toCenter.sqrMagnitude < 0.0001f)
                return Vector2.up;

            return -toCenter.normalized;
        }
    }

    public static Vector2 GetStrongestGravity(Vector2 position, out MoonGravitySource2D mainSource)
    {
        mainSource = null;
        Vector2 bestGravity = Vector2.zero;

        int bestPriority = int.MinValue;
        float bestSqrMag = 0f;

        foreach (var moon in moons)
        {
            Vector2 g = moon.GetGravity(position);
            float sqrMag = g.sqrMagnitude;

            if (sqrMag <= 0f)
                continue;

            if (moon.priority > bestPriority ||
                (moon.priority == bestPriority && sqrMag > bestSqrMag))
            {
                bestPriority = moon.priority;
                bestSqrMag = sqrMag;
                bestGravity = g;
                mainSource = moon;
            }
        }

        return bestGravity;
    }

    // ---------- INTERNAL ----------

    private Vector2 GetRadialGravity(Vector2 position)
    {
        Vector2 toCenter = (Vector2)transform.position - position;
        float distance = toCenter.magnitude;

        if (distance > gravityRange || distance <= Mathf.Epsilon)
            return Vector2.zero;

        Vector2 dir = toCenter / distance;

        float innerRadius = gravityRange * Mathf.Clamp01(fullStrengthRadiusPercent);
        if (distance <= innerRadius)
            return dir * gravityStrength;

        float t = Mathf.InverseLerp(innerRadius, gravityRange, distance);
        float shaped = Mathf.Pow(t, Mathf.Max(0.01f, falloffExponent));
        float factor = Mathf.Lerp(1f, edgeMultiplier, shaped);

        return dir * (gravityStrength * factor);
    }

    private Vector2 GetDirectionalPadGravity(Vector2 position)
    {
        // Feet direction = transform.up
        Vector2 n = ((Vector2)transform.up).normalized;
        Vector2 t = new Vector2(-n.y, n.x);

        Vector2 origin = transform.position;
        Vector2 rel = position - origin;

        // Forward distance
        float dForward = Vector2.Dot(rel, n);
        if (dForward <= 0f || dForward > padRange)
            return Vector2.zero;

        // Sideways distance
        float dSide = Vector2.Dot(rel, t);
        if (Mathf.Abs(dSide) > padHalfWidth)
            return Vector2.zero;

        float strength = padGravityStrength > 0f ? padGravityStrength : gravityStrength;

        // Gravity pulls INTO pad = opposite of transform.up
        return -n * strength;
    }

    // ---------- GIZMOS ----------

    private void OnDrawGizmos()
    {
        if (!useDirectionalPadMode)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, gravityRange);
        }
        else
        {
            DrawPadGizmos(Color.cyan);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!useDirectionalPadMode)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, gravityRange);
        }
        else
        {
            DrawPadGizmos(Color.yellow);
        }
    }

    private void DrawPadGizmos(Color color)
    {
        Gizmos.color = color;

        Vector2 n = ((Vector2)transform.up).normalized;
        Vector2 t = new Vector2(-n.y, n.x);
        Vector2 origin = transform.position;

        Vector2 a = origin + t * padHalfWidth;
        Vector2 b = origin - t * padHalfWidth;

        Vector2 a2 = a + n * padRange;
        Vector2 b2 = b + n * padRange;

        Gizmos.DrawLine(a, b);
        Gizmos.DrawLine(a2, b2);
        Gizmos.DrawLine(a, a2);
        Gizmos.DrawLine(b, b2);

        // Direction arrow
        Vector2 center = origin + n * (padRange * 0.5f);
        Gizmos.DrawLine(origin, origin + n * padRange);
        Gizmos.DrawSphere(center, 0.1f);
    }
}
