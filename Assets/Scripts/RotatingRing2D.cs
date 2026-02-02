using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RotatingRing2D : MonoBehaviour
{
    [Tooltip("Degrees per second. Positive = CCW, negative = CW.")]
    public float angularSpeed = 45f;

    [Tooltip("Use Rigidbody2D.angularVelocity instead of transform.Rotate.")]
    public bool usePhysicsRotation = false;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (usePhysicsRotation && rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void Update()
    {
        if (usePhysicsRotation || rb == null)
            return;

        // Rotate using transform
        float delta = angularSpeed * Time.deltaTime;
        transform.Rotate(0f, 0f, delta);
    }

    private void FixedUpdate()
    {
        if (!usePhysicsRotation || rb == null)
            return;

        // Degrees/sec → rad/sec for angularVelocity
        rb.angularVelocity = angularSpeed;
    }
}
