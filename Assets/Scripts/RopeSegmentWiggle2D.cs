using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RopeSegmentWiggle2D : MonoBehaviour
{
    [Header("Idle Wiggle")]
    [Tooltip("How strong the idle wiggle is (small values).")]
    public float idleWiggleForce = 0.3f;

    [Tooltip("How fast the idle wiggle oscillates.")]
    public float idleWiggleFrequency = 0.7f;

    [Tooltip("Random variation so each segment wiggles differently.")]
    public float idlePhaseRandomRange = 5f;

    [Header("Physics Feel")]
    [Tooltip("Linear drag for the vine segment (fake fluid resistance).")]
    public float linearDrag = 0.8f;

    [Tooltip("Angular drag for the vine segment.")]
    public float angularDrag = 0.8f;

    [Header("Interaction Boost")]
    [Tooltip("Tag of the player object.")]
    public string playerTag = "Player";

    [Tooltip("Extra impulse applied when the player hits the segment.")]
    public float interactionForceMultiplier = 2f;

    [Tooltip("Extra torque applied when the player hits the segment.")]
    public float interactionTorqueMultiplier = 1f;

    private Rigidbody2D rb;
    private float phaseOffset;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Completely ignore global gravity
        rb.gravityScale = 0f;

        // Make it feel like it's in a fluid
        rb.linearDamping = linearDrag;
        rb.angularDamping = angularDrag;

        // Random phase so segments don't wiggle in sync
        phaseOffset = Random.Range(0f, idlePhaseRandomRange);
    }

    private void FixedUpdate()
    {
        // --- IDLE WIGGLE ONLY (no gravity logic) ---
        float t = Time.time + phaseOffset;
        float wiggleFactor = Mathf.Sin(t * idleWiggleFrequency); // -1..1

        // Force sideways relative to the segment's local up
        Vector2 sideDir = transform.right;
        Vector2 wiggleForce = sideDir * (wiggleFactor * idleWiggleForce);

        rb.AddForce(wiggleForce, ForceMode2D.Force);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag(playerTag))
            return;

        // Use relative velocity to scale how strong we kick the rope
        Vector2 relativeVel = collision.relativeVelocity;

        // Average contact normal to know which way to push
        Vector2 avgNormal = Vector2.zero;
        for (int i = 0; i < collision.contactCount; i++)
        {
            avgNormal += collision.GetContact(i).normal;
        }
        if (collision.contactCount > 0)
            avgNormal /= collision.contactCount;
        else if (relativeVel.sqrMagnitude > 0.0001f)
            avgNormal = -relativeVel.normalized;
        else
            avgNormal = Vector2.up;

        // Push the segment away from the player impact
        float impactStrength = relativeVel.magnitude * interactionForceMultiplier;
        rb.AddForce(-avgNormal * impactStrength, ForceMode2D.Impulse);

        // Add a bit of spin too
        float torque = relativeVel.magnitude * interactionTorqueMultiplier;
        rb.AddTorque(torque, ForceMode2D.Impulse);
    }
}
