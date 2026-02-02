using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BouncyPlatform2D : MonoBehaviour
{
    [Header("Bounce Settings")]
    [Tooltip("Force of the bounce impulse applied to the player.")]
    public float bounceForce = 18f;

    [Tooltip("If true, clears player's velocity along bounce direction before applying the impulse.")]
    public bool overrideVerticalVelocity = true;

    [Tooltip("Tag used by the player object.")]
    public string playerTag = "Player";

    private void Reset()
    {
        // Make sure collider is not a trigger (we want real collisions)
        var col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only bounce the player
        if (!collision.collider.CompareTag(playerTag))
            return;

        Rigidbody2D playerRb = collision.collider.attachedRigidbody;
        if (playerRb == null)
            return;

        // Try to get your CharacterController to know the proper "up" direction
        CharacterController controller = collision.collider.GetComponent<CharacterController>();

        Vector2 bounceDir;

        if (controller != null)
        {
            // Your CharacterController keeps transform.up aligned to gravity up,
            // so we can use that as the bounce direction.
            bounceDir = controller.transform.up;
        }
        else
        {
            // Fallback: use contact normal (platform surface normal)
            // collision.contacts[0].normal points from platform to player,
            // so bounce should be along that.
            if (collision.contactCount > 0)
                bounceDir = collision.GetContact(0).normal;
            else
                bounceDir = Vector2.up;
        }

        bounceDir = bounceDir.normalized;

        // Optionally remove current velocity along bounce direction for a clean bounce
        if (overrideVerticalVelocity)
        {
            Vector2 vel = playerRb.linearVelocity;
            float alongBounce = Vector2.Dot(vel, bounceDir);
            vel -= bounceDir * alongBounce; // remove all velocity along bounce axis
            playerRb.linearVelocity = vel;
        }

        // Apply bounce impulse
        playerRb.AddForce(bounceDir * bounceForce, ForceMode2D.Impulse);
    }
}