using UnityEngine;

public class OutOfBoundsDetector2D : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Amount the object must be outside before triggering (buffer in world units).")]
    public float outsidePadding = 0.1f;

    [Tooltip("Player rigidbody (if null, will try to find by tag 'Player').")]
    public Rigidbody2D playerRb;

    [Tooltip("Tag used to identify the player if auto-finding.")]
    public string playerTag = "Player";

    private Collider2D confinerCollider;

    // Latch: true = we already killed the player for this 'exit'
    private bool playerDeathLatched = false;

    private void Awake()
    {
        confinerCollider = GetComponent<Collider2D>();
        if (confinerCollider == null)
        {
            Debug.LogError("OutOfBoundsDetector2D needs a Collider2D on the same object (the confiner).", this);
        }

        if (playerRb == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
            if (playerObj != null)
                playerRb = playerObj.GetComponent<Rigidbody2D>();
        }

        if (playerRb == null)
        {
            Debug.LogWarning("OutOfBoundsDetector2D: No player Rigidbody2D assigned or found by tag.");
        }
    }

    private void FixedUpdate()
    {
        if (confinerCollider == null) return;

        // 1) Handle player death/reset with a latch
        if (playerRb != null)
        {
            HandlePlayerBounds(playerRb);
        }

        // 2) Handle all other rigidbodies wrapping
        Rigidbody2D[] bodies = FindObjectsOfType<Rigidbody2D>();
        foreach (var body in bodies)
        {
            if (body == playerRb)
                continue; // skip player here
            HandleWrap(body);
        }
    }

    private void HandlePlayerBounds(Rigidbody2D body)
    {
        Vector2 pos = body.position;

        // Quick shape check
        bool insideShape = confinerCollider.OverlapPoint(pos);

        // Shrunk bounds with padding
        Bounds shrunkBounds = confinerCollider.bounds;
        shrunkBounds.Expand(-outsidePadding);
        bool insideBounds = shrunkBounds.Contains(pos);

        bool safelyInside = insideShape || insideBounds;

        if (safelyInside)
        {
            // Once the player is safely inside, allow future deaths again
            playerDeathLatched = false;
            return;
        }

        // Player is outside: if we already processed death for this exit, do nothing
        if (playerDeathLatched)
            return;

        // First frame in death zone → latch + death + respawn
        playerDeathLatched = true;

        if (RunManager.Instance != null)
        {
            // Debug.Log("OutOfBounds: Player entered death zone, calling OnPlayerDeath()");
            RunManager.Instance.OnPlayerDeath();
        }
    }

    private void HandleWrap(Rigidbody2D body)
    {
        Vector2 pos = body.position;

        bool insideShape = confinerCollider.OverlapPoint(pos);
        if (insideShape)
            return;

        Bounds shrunkBounds = confinerCollider.bounds;
        shrunkBounds.Expand(-outsidePadding);

        if (shrunkBounds.Contains(pos))
            return;

        // Fully outside: wrap it
        WrapObject(body);
    }

    private void WrapObject(Rigidbody2D body)
    {
        Bounds bounds = confinerCollider.bounds;
        Vector2 p = body.position;

        float minX = bounds.min.x;
        float maxX = bounds.max.x;
        float minY = bounds.min.y;
        float maxY = bounds.max.y;

        if (p.x < minX) p.x = maxX;
        else if (p.x > maxX) p.x = minX;

        if (p.y < minY) p.y = maxY;
        else if (p.y > maxY) p.y = minY;

        body.position = p;
    }
}
