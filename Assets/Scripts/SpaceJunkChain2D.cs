using UnityEngine;

/// <summary>
/// A free-floating chain/cluster of space junk:
/// - Each body is connected by wire-like distance constraints.
/// - A LineRenderer draws the wires visually.
/// - The whole chain gently drifts in space.
/// - Optionally, one body can have an anchor spring (like a floating platform)
///   so the cluster doesn't wander infinitely.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class SpaceJunkChain2D : MonoBehaviour
{
    [Header("Junk Bodies (ordered chain)")]
    [Tooltip("Rigidbodies linked together in order (0→1→2).")]
    public Rigidbody2D[] bodies;

    [Header("Wire Settings")]
    [Tooltip("Slack multiplier on wire distance (1.05 = 5% slack).")]
    public float wireSlackMultiplier = 1.05f;

    [Tooltip("Spring force between neighbors (soft constraint).")]
    public float wireSpringStrength = 5f;

    [Tooltip("Damping relative velocity between neighbors.")]
    public float wireDamping = 3f;

    [Header("Floating Drift")]
    public float driftForce = 0.3f;
    public float driftSpeed = 0.4f;

    [Header("Optional Soft Anchor")]
    public Rigidbody2D anchoredBody;
    public float anchorSpringStrength = 8f;
    public float anchorDamping = 4f;
    public float anchorMaxDistance = 2f;

    // Internal
    private float[] restDistances;
    private LineRenderer line;
    private Vector2 anchorHomePosition;

    private void Awake()
    {
        if (bodies == null || bodies.Length < 2)
        {
            Debug.LogWarning("SpaceJunkChain2D: Need at least 2 bodies.", this);
            return;
        }

        // Prepare rest distances
        restDistances = new float[bodies.Length - 1];

        for (int i = 0; i < bodies.Length - 1; i++)
        {
            Rigidbody2D a = bodies[i];
            Rigidbody2D b = bodies[i + 1];
            if (a == null || b == null) continue;

            float d = Vector2.Distance(a.position, b.position);
            restDistances[i] = d;

            // Add / configure the actual wire (DistanceJoint2D)
            DistanceJoint2D joint = b.GetComponent<DistanceJoint2D>();
            if (joint == null)
                joint = b.gameObject.AddComponent<DistanceJoint2D>();

            joint.connectedBody = a;
            joint.autoConfigureDistance = false;
            joint.distance = d * wireSlackMultiplier;
            joint.maxDistanceOnly = true;
            joint.enableCollision = false;
        }

        // Make the junk behave "in space"
        foreach (var rb in bodies)
        {
            if (rb == null) continue;
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        if (anchoredBody != null)
            anchorHomePosition = anchoredBody.position;

        // Setup visual wire renderer
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = bodies.Length;

        if (line.material == null)
            line.material = new Material(Shader.Find("Sprites/Default"));

        line.widthMultiplier = 0.05f;
    }

    private void FixedUpdate()
    {
        if (bodies == null || bodies.Length < 2) return;

        float dt = Time.fixedDeltaTime;

        // --- Gentle floating motion ---
        float t = Time.time * driftSpeed;
        Vector2 driftDir = new Vector2(Mathf.Sin(t), Mathf.Cos(t)).normalized;
        Vector2 drift = driftDir * driftForce;

        foreach (var rb in bodies)
        {
            if (rb == null) continue;
            rb.AddForce(drift * rb.mass, ForceMode2D.Force);
        }

        // --- Extra spring/damping between neighbors ---
        for (int i = 0; i < bodies.Length - 1; i++)
        {
            Rigidbody2D a = bodies[i];
            Rigidbody2D b = bodies[i + 1];
            if (a == null || b == null) continue;

            Vector2 current = b.position - a.position;
            if (current.sqrMagnitude < 0.0001f) continue;

            float rest = restDistances[i];
            float currentDist = current.magnitude;
            Vector2 dir = current / currentDist;

            // How far off the natural rest length we are
            float stretch = currentDist - rest;

            // Spring + damping
            Vector2 springForce = -dir * (stretch * wireSpringStrength);
            Vector2 relVel = b.linearVelocity - a.linearVelocity;
            Vector2 dampingForce = -relVel * wireDamping;

            Vector2 total = springForce + dampingForce;

            // Apply equally to both pieces
            a.AddForce(-total * 0.5f, ForceMode2D.Force);
            b.AddForce(total * 0.5f, ForceMode2D.Force);
        }

        // --- Optional soft anchor (like FloatingPlatform2D) ---
        if (anchoredBody != null)
        {
            Vector2 pos = anchoredBody.position;
            Vector2 toHome = anchorHomePosition - pos;
            float dist = toHome.magnitude;

            if (dist > 0.001f)
            {
                Vector2 spring = toHome * anchorSpringStrength;
                Vector2 damp = -anchoredBody.linearVelocity * anchorDamping;

                if (dist > anchorMaxDistance)
                {
                    float overflow = dist - anchorMaxDistance;
                    spring += toHome.normalized * (overflow * anchorSpringStrength);
                }

                anchoredBody.AddForce((spring + damp) * anchoredBody.mass, ForceMode2D.Force);
            }
        }
    }

    private void LateUpdate()
    {
        // --- Update wire visuals ---
        if (line == null) return;

        for (int i = 0; i < bodies.Length; i++)
        {
            if (bodies[i] != null)
                line.SetPosition(i, bodies[i].position);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (bodies == null || bodies.Length < 2) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < bodies.Length - 1; i++)
        {
            if (bodies[i] == null || bodies[i + 1] == null) continue;
            Gizmos.DrawLine(bodies[i].position, bodies[i + 1].position);
        }

        if (anchoredBody != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(anchoredBody.position, anchorMaxDistance);
        }
    }
#endif
}
