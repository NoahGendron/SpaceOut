using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FloatingPlatform2D : MonoBehaviour
{
    [Header("Anchor / Home Position")]
    [Tooltip("If set, the platform will float around this transform. If null, uses its initial position.")]
    public Transform anchor;

    [Tooltip("Maximum distance the platform can drift away from its anchor/home position (due to wobble).")]
    public float maxDistance = 0.5f;

    [Header("Spring Settings")]
    [Tooltip("How strongly the platform is pulled back toward its home position.")]
    public float springStrength = 10f;

    [Tooltip("How fast movement is damped. Higher = less wobble.")]
    public float damping = 4f;

    [Header("Player Interaction")]
    [Tooltip("Tag used by the player object.")]
    public string playerTag = "Player";

    [Tooltip("Impulse applied when the player lands or bumps into the platform.")]
    public float collisionImpulse = 2f;

    [Tooltip("Extra force pushing the platform opposite the contact normal while the player stands on it.")]
    public float standForce = 1f;

    [Header("Floating Motion")]
    [Tooltip("Direction the platform slowly floats in (e.g., (1,0) horizontal)")]
    public Vector2 floatDirection = Vector2.up;

    [Tooltip("Amplitude of the sinusoidal float motion.")]
    public float floatAmplitude = 0.3f;

    [Tooltip("Speed of the sinusoidal float motion.")]
    public float floatSpeed = 0.5f;

    private Rigidbody2D rb;
    public Vector2 basePosition;
    private float phaseOffset;
    private int playerContacts = 0;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Zero gravity, no rotation → space behavior
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        basePosition = anchor != null ? (Vector2)anchor.position : rb.position;

        // For randomized drift between platforms
        phaseOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    private void FixedUpdate()
    {
        // Update anchor live if assigned
        if (anchor != null)
        {
            basePosition = anchor.position;
        }

        // --- SINE-WAVE FLOAT MOTION ---
        Vector2 driftDir = floatDirection.sqrMagnitude > 0.01f
            ? floatDirection.normalized
            : Vector2.up;

        float time = Time.time * floatSpeed + phaseOffset;
        Vector2 floatOffset = driftDir * (Mathf.Sin(time) * floatAmplitude);

        Vector2 floatTarget = basePosition + floatOffset;

        // --- SPRING + DAMPING (WOBBLE) ---
        Vector2 pos = rb.position;
        Vector2 toHome = floatTarget - pos;

        Vector2 springForce = toHome * springStrength;
        Vector2 dampingForce = -rb.linearVelocity * damping;

        rb.AddForce((springForce + dampingForce) * rb.mass, ForceMode2D.Force);

        // Clamp drift radius
        if (toHome.magnitude > maxDistance)
        {
            rb.position = floatTarget - toHome.normalized * maxDistance;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag(playerTag))
            return;

        playerContacts++;

        Vector2 relative = collision.relativeVelocity;
        if (relative.sqrMagnitude > 0.01f)
        {
            rb.AddForce(relative * collisionImpulse, ForceMode2D.Impulse);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag(playerTag))
            return;

        foreach (var contact in collision.contacts)
        {
            rb.AddForce(-contact.normal * standForce, ForceMode2D.Force);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag(playerTag))
            return;

        playerContacts = Mathf.Max(0, playerContacts - 1);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Vector2 center;

        if (anchor != null)
            center = anchor.position;
        else
            center = Application.isPlaying ? basePosition : (Vector2)transform.position;

        Gizmos.color = Color.cyan;

        Vector2 dir = floatDirection.sqrMagnitude > 0.01f
            ? floatDirection.normalized
            : Vector2.up;

        Vector2 endA = center + dir * floatAmplitude;
        Vector2 endB = center - dir * floatAmplitude;

        Gizmos.DrawLine(endA, endB);
        Gizmos.DrawSphere(endA, 0.05f);
        Gizmos.DrawSphere(endB, 0.05f);

        // Show wobble limit
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(center, maxDistance);
    }
#endif
}