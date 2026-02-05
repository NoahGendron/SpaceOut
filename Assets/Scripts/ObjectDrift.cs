using UnityEngine;

public class ObjectDrift : MonoBehaviour
{
    [Header("Movement Settings")]
    public float forceStrength = 3f;     // How strong the push is
    public ForceMode2D forceMode = ForceMode2D.Force;
    public float maxSpeed = 10f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        // Apply continuous force to the left
        rb.AddForce(Vector2.left * forceStrength, forceMode);

        // Cap horizontal speed
        if (rb.linearVelocity.x < -maxSpeed)
            rb.linearVelocity = new Vector2(-maxSpeed, rb.linearVelocity.y);
    }
}