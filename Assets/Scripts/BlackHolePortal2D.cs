using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BlackHolePortal2D : MonoBehaviour
{
    [Tooltip("The other black hole this one is linked to.")]
    public BlackHolePortal2D targetPortal;

    [Tooltip("Distance in front of the target where the body will appear.")]
    public float exitOffset = 0.8f;

    [Tooltip("Multiply speed when exiting (1 = same, >1 = boost).")]
    public float velocityBoost = 1.0f;

    [Tooltip("Minimum time before a body can be teleported again by the same portal.")]
    public float reenterDelay = 0.15f;

    [Tooltip("Only affect these layers (e.g., Player, PhysicsObjects).")]
    public LayerMask affectedLayers = ~0;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (targetPortal == null) return;

        // Layer filter
        if ((affectedLayers.value & (1 << other.gameObject.layer)) == 0)
            return;

        Rigidbody2D rb = other.attachedRigidbody;
        if (rb == null) return;

        // Traveler info (to avoid instant ping-pong)
        var traveler = other.GetComponent<PortalTraveler2D>();
        if (traveler == null)
            traveler = other.gameObject.AddComponent<PortalTraveler2D>();

        if (traveler.lastPortal == this && Time.time - traveler.lastTeleportTime < reenterDelay)
            return;

        Teleport(rb, traveler);
    }

    private void Teleport(Rigidbody2D rb, PortalTraveler2D traveler)
    {
        Vector2 inVelocity = rb.linearVelocity;
        float speed = inVelocity.magnitude;

        // If velocity is almost zero, give a default "up" direction
        if (speed < 0.01f)
        {
            inVelocity = Vector2.up;
            speed = 1f;
        }

        Vector2 exitDir = ComputeExitDirection(inVelocity);

        // New position: offset out of the target portal along exitDir
        Vector2 newPos = (Vector2)targetPortal.transform.position + exitDir * exitOffset;
        rb.position = newPos;

        // New velocity: same speed, along exitDir, with optional boost
        rb.linearVelocity = exitDir * speed * velocityBoost;

        traveler.lastPortal = targetPortal;
        traveler.lastTeleportTime = Time.time;
    }

    /// <summary>
    /// Decide exit direction based on how we entered:
    /// - If vertical is dominant: ALWAYS UP (never down).
    /// - If horizontal is dominant: keep left/right direction.
    /// </summary>
    private Vector2 ComputeExitDirection(Vector2 inVel)
    {
        Vector2 v = inVel.normalized;
        float absX = Mathf.Abs(v.x);
        float absY = Mathf.Abs(v.y);

        // Vertical-dominant entry → always exit UP
        if (absY > absX)
        {
            return Vector2.up;
        }
        else
        {
            // Horizontal-dominant entry → preserve left/right
            if (v.x >= 0f)
                return Vector2.right;  // came moving right → exit right
            else
                return Vector2.left;   // came moving left → exit left
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        var col = GetComponent<Collider2D>();
        Gizmos.color = Color.magenta;

        if (col is CircleCollider2D c2d)
        {
            Gizmos.DrawWireSphere(transform.position + (Vector3)c2d.offset, c2d.radius);
        }
        else
        {
            Gizmos.DrawWireSphere(transform.position, 0.5f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (targetPortal == null) return;

        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(transform.position, targetPortal.transform.position);
    }
#endif
}
