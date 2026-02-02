using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CustomGravityBody2D : MonoBehaviour
{
    [Header("Global Gravity (main planet)")]
    public float globalGravityStrength = 9.81f;

    [Header("Common Settings")]
    public float gravityScale = 1f;

    [Header("Orientation")]
    public bool alignToGravity = true;
    public float alignSpeed = 8f;

    private Rigidbody2D rb;
    private MoonGravitySource2D currentMoon;

    // Zero-G bubble state
    private bool inZeroBubble = false;
    private ZeroGravityBubble2D currentBubble;
    private Vector2 bubbleEntryVelocity;
    private float savedDrag;

    // Exposed
    public Vector2 CurrentGravity { get; private set; } = Vector2.down * 9.81f;
    public bool IsInZeroBubble => inZeroBubble;

    public Vector2 GravityUp =>
        CurrentGravity == Vector2.zero ? Vector2.up : -CurrentGravity.normalized;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // we handle gravity manually
        savedDrag = rb.linearDamping;
    }

    // ---- called by ZeroGravityBubble2D ----
    public void EnterZeroGravityBubble(ZeroGravityBubble2D bubble)
    {
        if (inZeroBubble) return;

        inZeroBubble = true;
        currentBubble = bubble;
        bubbleEntryVelocity = rb.linearVelocity;   // direction & speed we had when entering
        savedDrag = rb.linearDamping;
        rb.linearDamping = 0f;                        // no air resistance inside (pure inertia feel)
    }

    public void ExitZeroGravityBubble(ZeroGravityBubble2D bubble)
    {
        if (!inZeroBubble || bubble != currentBubble) return;

        inZeroBubble = false;
        currentBubble = null;
        rb.linearDamping = savedDrag;
    }

    private void FixedUpdate()
    {
        Vector2 position = rb.position;

        // ----- ZERO-G BUBBLE OVERRIDE -----
        if (inZeroBubble && currentBubble != null)
        {
            // No gravity at all
            CurrentGravity = Vector2.zero;

            // Target float velocity = entry velocity scaled down
            Vector2 targetVel = bubbleEntryVelocity * currentBubble.velocityMultiplier;

            // Smoothly blend current velocity toward that target
            rb.linearVelocity = Vector2.Lerp(
                rb.linearVelocity,
                targetVel,
                currentBubble.velocityBlendSpeed * Time.fixedDeltaTime
            );

            ClampMaxSpeed();
            // Important: do NOT align to gravity, do NOT add forces
            return;
        }

        // ----- NORMAL GRAVITY (OUTSIDE BUBBLE) -----
        Vector2 moonGravity = MoonGravitySource2D.GetStrongestGravity(position, out currentMoon);

        if (currentMoon != null)
            CurrentGravity = moonGravity;
        else
            CurrentGravity = Vector2.down * globalGravityStrength;

        rb.AddForce(CurrentGravity * gravityScale * rb.mass, ForceMode2D.Force);

        if (alignToGravity && CurrentGravity != Vector2.zero)
            AlignToGravity(CurrentGravity);

        ClampMaxSpeed();
    }

    private void ClampMaxSpeed()
    {
        float maxSpeed = 25f;
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    private void AlignToGravity(Vector2 gravity)
    {
        Vector2 upDir = -gravity.normalized;
        float angle = Mathf.Atan2(upDir.y, upDir.x) * Mathf.Rad2Deg - 90f;
        float final = Mathf.LerpAngle(rb.rotation, angle, alignSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(final);
    }
}
