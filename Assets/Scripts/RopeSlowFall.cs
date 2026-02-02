using UnityEngine;

public class RopeSlowFall : MonoBehaviour
{
    public float slowFallGravityScale = 0.3f;
    public float maxDownwardSpeedOnRope = -5f;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Rigidbody2D rb = other.attachedRigidbody;
        if (rb == null) return;

        // Soften gravity while in the rope area
        rb.gravityScale = slowFallGravityScale;

        // Clamp the fall speed
        if (rb.linearVelocity.y < maxDownwardSpeedOnRope)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxDownwardSpeedOnRope);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Rigidbody2D rb = other.attachedRigidbody;
        if (rb == null) return;

        // Reset gravity when leaving the rope
        rb.gravityScale = 1f; // or whatever your normal value is
    }
}