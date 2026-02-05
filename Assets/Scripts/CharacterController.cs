using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class CharacterController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 6f;
    [SerializeField] private float runSpeed = 9f;
    [SerializeField] private float acceleration = 40f;
    [SerializeField] private float airControlMultiplier = 0.6f;
    [SerializeField] private float gravityUpSmoothSpeed = 10f; // how fast up follows gravity
    private Vector2 smoothedUp = Vector2.up;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 14f;
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.12f;
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private float groundCheckDistance = 0.06f;

    [Header("Misc")]
    [SerializeField] private Transform groundCheckOrigin;
    [SerializeField] private float skinWidth = 0.02f;

    // input
    private Vector2 moveInput;
    private bool runPressed;
    private bool jumpPressed;
    private float lastJumpPressedTime = -10f;
    private float lastOnGroundTime = -10f;

    // components
    private Rigidbody2D rb;
    private CapsuleCollider2D capsule;
    private Animator anim;
    private SpriteRenderer sprite;

    [Header("Ground check")]
    private GroundCheck groundCheck;

    private int groundContacts = 0;
    public bool IsGroundedBool => groundContacts > 0;

    // --- LADDER ---
    [Header("Ladder")]
    [SerializeField] private float climbSpeed = 4f;
    [SerializeField] private float ladderJumpForceMultiplier = 1.3f;

    // ladder overlap counter
    private int ladderOverlapCount = 0;
    public bool InLadderZone => ladderOverlapCount > 0;

    // --- ZERO-G BUBBLE ---
    [Header("Zero-G Bubble")]
    [SerializeField] private float bubbleMaxSpeed = 25f; // cap inside bubble

    private bool inZeroBubble = false;
    private ZeroGravityBubble2D currentBubble;
    private Vector2 bubbleEntryVelocity;

    public bool IsInZeroBubble => inZeroBubble;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        capsule = GetComponent<CapsuleCollider2D>();
        groundCheck = GetComponentInChildren<GroundCheck>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        rb.gravityScale = 0f;

        smoothedUp = Vector2.up;
    }

    private void Update()
    {
        if (inZeroBubble)
        {
            // Inside bubble: we don't buffer jumps or update grounded timers
            return;
        }

        // jump buffering: record when jump was pressed
        if (jumpPressed)
        {
            lastJumpPressedTime = Time.time;
            jumpPressed = false;
        }

        // update grounded "coyote time" timer
        if (IsGrounded())
        {
            lastOnGroundTime = Time.time;
        }
    }

    private void FixedUpdate()
    {
        groundContacts = groundCheck.groundContacts;
        float dt = Time.fixedDeltaTime;

        // ===================== ZERO-G BUBBLE MODE =====================
        if (inZeroBubble && currentBubble != null)
        {
            // NO gravity, NO walking/jumping/ladder, just time-bubble float.

            // Target float velocity = entry velocity scaled down
            Vector2 targetVel = bubbleEntryVelocity * currentBubble.velocityMultiplier;

            // Smooth blend toward target velocity
            rb.linearVelocity = Vector2.Lerp(
                rb.linearVelocity,
                targetVel,
                currentBubble.velocityBlendSpeed * dt
            );

            // Clamp insane speeds
            if (rb.linearVelocity.magnitude > bubbleMaxSpeed)
                rb.linearVelocity = rb.linearVelocity.normalized * bubbleMaxSpeed;

            // Animation: in air, not walking
            anim.SetBool("isWalking", false);
            anim.SetBool("IsGrounded", false);

            // No alignment here: keep current rotation so it feels "frozen in time"
            return;
        }

        // ===================== NORMAL MODE (OUTSIDE BUBBLE) =====================

        // --- 1. Get planet gravity + local up (raw) ---
        Vector2 gravity = MoonGravitySource2D.GetStrongestGravity(rb.position, out var source);
        Vector2 rawUp = source ? source.GetUpDirection(rb.position) : Vector2.up;

        // Smooth the up vector so gravity direction changes gradually
        smoothedUp = Vector2.Lerp(smoothedUp, rawUp, gravityUpSmoothSpeed * dt);
        Vector2 up = smoothedUp.normalized;

        // Apply gravity (still uses real gravity vector)
        rb.AddForce(gravity, ForceMode2D.Force);

        // --- 2. Compute planet tangent (movement direction) ---
        Vector2 tangent = new Vector2(up.y, -up.x);
        float horizontal = moveInput.x;

        // pick speed
        float speed = runPressed ? runSpeed : walkSpeed;

        // --- 3. Horizontal movement along tangent ---
        float control = IsGrounded() ? 1f : airControlMultiplier;

        float currentSpeed = Vector2.Dot(rb.linearVelocity, tangent);
        float targetSpeed = horizontal * speed;
        float newSpeed = Mathf.Lerp(currentSpeed, targetSpeed, acceleration * dt * control);

        Vector2 upVelocity = Vector2.Dot(rb.linearVelocity, up) * up;
        Vector2 tangentVelocity = tangent * newSpeed;

        // --- 3b. Ladder climbing ---
        if (InLadderZone && Mathf.Abs(moveInput.y) > 0.01f)
        {
            float climbInput = moveInput.y;
            upVelocity = up * (climbInput * climbSpeed);
            lastOnGroundTime = Time.time;
        }

        rb.linearVelocity = upVelocity + tangentVelocity;

        // --- 4. Jumping ---
        bool canUseCoyote = (Time.time - lastOnGroundTime) <= coyoteTime;
        bool jumpBuffered = (Time.time - lastJumpPressedTime) <= jumpBufferTime;

        if (jumpBuffered && canUseCoyote)
        {
            rb.linearVelocity -= Vector2.Dot(rb.linearVelocity, up) * up;

            float effectiveJumpForce = jumpForce;
            if (InLadderZone)
                effectiveJumpForce *= ladderJumpForceMultiplier;

            rb.AddForce(up * effectiveJumpForce, ForceMode2D.Impulse);

            lastJumpPressedTime = -10f;
            lastOnGroundTime = -10f;
        }

        // --- 5. Rotate player to align feet to planet ---
        Quaternion targetRot =
            Quaternion.FromToRotation(transform.up, up) * transform.rotation;
        transform.rotation =
            Quaternion.Slerp(transform.rotation, targetRot, 10f * dt);

        // --- 6. Animator flags ---
        anim.SetBool("isWalking", Mathf.Abs(horizontal) > 0.01f);
        anim.SetBool("IsGrounded", IsGroundedBool);

        // --- 7. Flip character ---
        if (horizontal == -1f)
            transform.localScale = new Vector3(-1f, 1f, 1f);
        else if (horizontal == 1f)
            transform.localScale = new Vector3(1f, 1f, 1f);
    }

    // Input System callbacks
    public void OnMove(InputAction.CallbackContext context)
    {
        if (inZeroBubble)
        {
            moveInput = Vector2.zero;
            return;
        }

        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (inZeroBubble)
            return;

        if (context.started)
            jumpPressed = true;
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (inZeroBubble)
            return;

        if (context.started) runPressed = true;
        if (context.canceled) runPressed = false;
    }

    #region Ground Check
    private bool IsGrounded()
    {
        return IsGroundedBool;
    }
    #endregion

    // --- LADDER API ---
    public void SetLadderZone(bool entering)
    {
        if (entering)
            ladderOverlapCount++;
        else
            ladderOverlapCount--;

        if (ladderOverlapCount < 0)
            ladderOverlapCount = 0; // safety

        // Debug if needed:
        // Debug.Log("Ladder count = " + ladderOverlapCount);
    }

    // --- ZERO-G API (called by ZeroGravityBubble2D) ---
    public void EnterZeroGravityBubble(ZeroGravityBubble2D bubble)
    {
        if (inZeroBubble) return;

        inZeroBubble = true;
        currentBubble = bubble;
        bubbleEntryVelocity = rb.linearVelocity; // direction & speed we had entering
    }

    public void ExitZeroGravityBubble(ZeroGravityBubble2D bubble)
    {
        if (!inZeroBubble || bubble != currentBubble) return;

        inZeroBubble = false;
        currentBubble = null;
    }
}
