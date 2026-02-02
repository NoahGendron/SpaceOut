using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FreeFloatingPlatform2D : MonoBehaviour
{
    [Header("Initial Drift")]
    [Tooltip("Speed of the initial slow drift in world units/second.")]
    public float initialDriftSpeed = 0.5f;

    [Tooltip("If true, picks a random direction at start. If false, uses initialDirection.")]
    public bool randomizeInitialDirection = true;

    [Tooltip("Direction used if randomizeInitialDirection is false.")]
    public Vector2 initialDirection = Vector2.right;

    [Header("Damping (Fake Frictionless)")]
    [Tooltip("How quickly velocity decays each second. Smaller = more floaty, larger = stops faster.")]
    public float linearDamping = 0.2f;

    [Tooltip("Maximum speed this platform can have.")]
    public float maxSpeed = 5f;

    [Header("Player Interaction")]
    [Tooltip("Tag of the player object.")]
    public string playerTag = "Player";

    [Tooltip("How much the platform's velocity is kept when the player hits it. 1 = full, 0.1 = very little reaction.")]
    [Range(0f, 1f)]
    public float playerInfluenceMultiplier = 0.2f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Space behavior: no gravity, no rotation
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        // Make it feel heavy so the player doesn't move it much just by jumping on it
        rb.mass = 100f; // you can tweak this
    }

    private void Start()
    {
        // --- Initial slow drift ---
        Vector2 dir;
        if (randomizeInitialDirection)
        {
            dir = Random.insideUnitCircle.normalized;
            if (dir.sqrMagnitude < 0.0001f)
                dir = Vector2.right;
        }
        else
        {
            dir = initialDirection.sqrMagnitude > 0.0001f
                ? initialDirection.normalized
                : Vector2.right;
        }

        rb.linearVelocity = dir * initialDriftSpeed;
    }

    private void FixedUpdate()
    {
        Vector2 v = rb.linearVelocity;
        float speed = v.magnitude;

        if (speed > 0.0001f)
        {
            // Custom damping: v *= (1 - damping * dt)
            float dampFactor = 1f - linearDamping * Time.fixedDeltaTime;
            dampFactor = Mathf.Clamp01(dampFactor);

            v *= dampFactor;

            // Snap to zero when really small so it doesn't jitter forever
            if (v.magnitude < 0.01f)
                v = Vector2.zero;
        }

        // Clamp max speed (in case something hits it hard)
        if (v.magnitude > maxSpeed)
            v = v.normalized * maxSpeed;

        rb.linearVelocity = v;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If the player hits it, reduce how much the platform reacts
        if (!collision.collider.CompareTag(playerTag))
            return;

        // Scale down whatever velocity the collision gave us
        rb.linearVelocity *= playerInfluenceMultiplier;
    }
}
