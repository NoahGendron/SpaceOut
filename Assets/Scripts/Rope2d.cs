using UnityEngine;

public class Rope2D : MonoBehaviour
{
    [Header("Rope Setup")]
    [Tooltip("Top object the rope is attached to (e.g., a floating platform).")]
    public Rigidbody2D topAnchor;

    [Tooltip("Prefab of a single rope segment (must have Rigidbody2D + HingeJoint2D).")]
    public GameObject segmentPrefab;

    [Tooltip("Number of segments in the rope.")]
    public int segmentCount = 8;

    [Tooltip("Distance between segment centers (vertical spacing).")]
    public float segmentSpacing = 0.3f;

    [Header("Options")]
    [Tooltip("If true, connects the last segment back to this object's Rigidbody2D (optional).")]
    public bool attachEndToThis = false;

    private Rigidbody2D[] segments;

    private void Start()
    {
        if (topAnchor == null)
        {
            Debug.LogError("Rope2D: No topAnchor assigned.", this);
            return;
        }

        if (segmentPrefab == null)
        {
            Debug.LogError("Rope2D: No segmentPrefab assigned.", this);
            return;
        }

        BuildRope();
    }

    private void BuildRope()
    {
        segments = new Rigidbody2D[segmentCount];

        Rigidbody2D previousBody = topAnchor;

        // --- Determine spawn direction from gravity ---
        Vector2 gravity = MoonGravitySource2D.GetStrongestGravity(topAnchor.position, out var source);

        // If we have gravity, spawn the vine *opposite* the gravity direction
        // (upward from the ground, like a plant growing)
        Vector2 spawnDirection = Vector2.up; // fallback

        if (gravity != Vector2.zero)
            spawnDirection = -gravity.normalized;   // THIS is opposite of gravity → UP

        // Start from top anchor
        Vector2 spawnPos = topAnchor.position;

        for (int i = 0; i < segmentCount; i++)
        {
            // Place each new segment upwards
            spawnPos += spawnDirection * segmentSpacing;

            GameObject segObj = Instantiate(segmentPrefab, spawnPos, Quaternion.identity, transform);
            Rigidbody2D segRb = segObj.GetComponent<Rigidbody2D>();
            HingeJoint2D joint = segObj.GetComponent<HingeJoint2D>();

            if (segRb == null || joint == null)
            {
                Debug.LogError("Rope segment prefab must have Rigidbody2D and HingeJoint2D.", segObj);
                Destroy(segObj);
                return;
            }

            // Connect this segment to the previous one
            joint.connectedBody = previousBody;

            segments[i] = segRb;
            previousBody = segRb;
        }

        // Optional bottom attachment
        if (attachEndToThis)
        {
            var bottomJoint = segments[segmentCount - 1].GetComponent<HingeJoint2D>();
            if (bottomJoint != null)
            {
                var endAnchor = GetComponent<Rigidbody2D>();
                if (endAnchor == null)
                {
                    endAnchor = gameObject.AddComponent<Rigidbody2D>();
                    endAnchor.bodyType = RigidbodyType2D.Kinematic;
                }

                bottomJoint.connectedBody = endAnchor;
            }
        }
    }
}