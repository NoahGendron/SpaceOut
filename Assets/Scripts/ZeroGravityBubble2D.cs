using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class ZeroGravityBubble2D : MonoBehaviour
{
    [Header("Bubble Settings")]
    [Tooltip("How much slower the velocity becomes inside the bubble (e.g. 0.4 = 40% of entry speed).")]
    public float velocityMultiplier = 0.4f;

    [Tooltip("How fast we blend toward the slowed velocity.")]
    public float velocityBlendSpeed = 5f;

    private void Reset()
    {
        var col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 👇 change this line
        var controller = other.GetComponent<CharacterController>();
        if (controller == null) return;

        controller.EnterZeroGravityBubble(this);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // 👇 and this one
        var controller = other.GetComponent<CharacterController>();
        if (controller == null) return;

        controller.ExitZeroGravityBubble(this);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        var col = GetComponent<CircleCollider2D>();
        if (!col) return;

        Gizmos.color = new Color(0f, 1f, 1f, 0.5f);
        Gizmos.DrawWireSphere(transform.position + (Vector3)col.offset, col.radius);
    }

    private void OnDrawGizmosSelected()
    {
        var col = GetComponent<CircleCollider2D>();
        if (!col) return;

        Gizmos.color = new Color(0f, 0.5f, 1f, 0.8f);
        Gizmos.DrawWireSphere(transform.position + (Vector3)col.offset, col.radius);
    }
#endif
}

