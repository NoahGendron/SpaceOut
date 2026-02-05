using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FreeFloatingPlatform2D : MonoBehaviour
{
    [Header("Initial Drift")]
    public float initialDriftSpeed = 0.5f;
    public bool randomizeInitialDirection = true;
    public Vector2 initialDirection = Vector2.right;

    [Header("Damping (Fake Frictionless)")]
    public float linearDamping = 0.2f;
    public float maxSpeed = 5f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // --- KEY CHANGE: Make platform unaffected by physics ---
        rb.bodyType = RigidbodyType2D.Kinematic;

        // No rotation changes
        rb.freezeRotation = true;
    }

    private void Start()
    {
        // Select initial drift direction
        Vector2 dir;

        if (randomizeInitialDirection)
        {
            dir = Random.insideUnitCircle.normalized;
            if (dir.sqrMagnitude < 0.001f)
                dir = Vector2.up;
        }
        else
        {
            dir = initialDirection.sqrMagnitude > 0.001f
                ? initialDirection.normalized
                : Vector2.up;
        }

        rb.linearVelocity = dir * initialDriftSpeed;
    }

    private void FixedUpdate()
    {
        Vector2 v = rb.linearVelocity;

        // fake frictionless drift
        float dampFactor = 1f - linearDamping * Time.fixedDeltaTime;
        dampFactor = Mathf.Clamp01(dampFactor);
        v *= dampFactor;

        if (v.magnitude < 0.01f)
            v = Vector2.zero;

        if (v.magnitude > maxSpeed)
            v = v.normalized * maxSpeed;

        rb.linearVelocity = v;
    }

    // Remove ALL collision reaction
    private void OnCollisionEnter2D(Collision2D col)
    {
        // Nothing here anymore
    }
}
