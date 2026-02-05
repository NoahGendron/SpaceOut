using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GravityGun : MonoBehaviour
{
    [Header("Settings")]
    public float maxGrabDistance = 10f;
    public float holdDistance = 2f;
    public float followSpeed = 15f;
    public LayerMask debrisMask;

    [SerializeField]
    private float alphaGrab = .5f;

    private SpriteRenderer[] grabbedSprites;
    private Color[] originalColors;

    private bool isRotating = false;

    private LineRenderer beam;
    private Camera cam;
    private Rigidbody2D grabbedBody = null;
    private Collider2D[] grabbedColliders;

    // NEW: remember original physics state of grabbed object
    private RigidbodyType2D grabbedOriginalBodyType;
    private float grabbedOriginalGravityScale;

    [Header("Charge Settings")]
    public float maxCharge = 100f;
    public float drainRate = 90f;      // per second while holding
    public float rechargeRate = 50f;   // per second while not holding
    public float rechargeDelay = 0.5f; // delay before recharge starts

    private float currentCharge;
    private float rechargeTimer = 0f;

    // Gun fill bar
    private Transform gunFill;
    private Vector3 gunFillOriginalScale;
    private Vector3 gunFillOriginalPos;

    [Header("Cursor Icons")]
    public Texture2D cursorInRange;
    public Texture2D cursorOutOfRange;

    [Tooltip("Hotspot of the cursor (usually center or top-left).")]
    public Vector2 cursorHotspot = Vector2.zero;

    private FloatingPlatform2D heldPlatformFloat;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        cam = Camera.main;
        currentCharge = maxCharge;

        gunFill = transform.Find("Ammo");
        print(gunFill);

        if (gunFill != null)
        {
            gunFillOriginalScale = gunFill.localScale;
            gunFillOriginalPos = gunFill.localPosition;
        }

        beam = GameObject.Find("Gun").GetComponent<LineRenderer>();
        if (beam != null)
            beam.enabled = false;
    }

    public void OnAttack(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
            TryGrab();

        if (ctx.canceled)
            Release();
    }

    public void OnRotate(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
            isRotating = true;

        if (ctx.canceled)
            isRotating = false;
    }

    private void TryGrab()
    {
        if (currentCharge <= 0f) return;

        Vector2 mouseWorld = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        Collider2D col = Physics2D.OverlapPoint(mouseWorld, debrisMask);
        if (col == null || !col.CompareTag("Debris")) return;

        grabbedBody = col.attachedRigidbody;
        if (grabbedBody == null) return;

        // 🔹 Remember original physics settings so we can restore them on Release
        grabbedOriginalBodyType = grabbedBody.bodyType;
        grabbedOriginalGravityScale = grabbedBody.gravityScale;

        // Kill momentum
        grabbedBody.linearVelocity = Vector2.zero;
        grabbedBody.angularVelocity = 0f;

        // Disable colliders while held
        grabbedColliders = grabbedBody.GetComponentsInChildren<Collider2D>();
        foreach (var c in grabbedColliders)
            c.enabled = false;

        // Make kinematic while held & kill gravity
        grabbedBody.bodyType = RigidbodyType2D.Kinematic;
        grabbedBody.gravityScale = 0f;

        // Disable floating platform script if present
        heldPlatformFloat = grabbedBody.GetComponent<FloatingPlatform2D>();
        if (heldPlatformFloat != null)
            heldPlatformFloat.enabled = false;

        // Fade object while held
        grabbedSprites = grabbedBody.GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[grabbedSprites.Length];
        for (int i = 0; i < grabbedSprites.Length; i++)
        {
            originalColors[i] = grabbedSprites[i].color;
            Color faded = grabbedSprites[i].color;
            faded.a = alphaGrab;
            grabbedSprites[i].color = faded;
        }

        // Enable beam
        if (beam != null)
            beam.enabled = true;
    }

    private void Release()
    {
        if (grabbedBody == null) return;

        // 🔹 Restore original body type & gravity
        grabbedBody.bodyType = grabbedOriginalBodyType;
        grabbedBody.gravityScale = grabbedOriginalGravityScale;

        // Re-enable colliders
        if (grabbedColliders != null)
        {
            foreach (var col in grabbedColliders)
            {
                if (col != null)
                    col.enabled = true;
            }
        }

        // Restore floating script
        if (heldPlatformFloat)
        {
            heldPlatformFloat.enabled = true;
            // Keep its new dropped position as base
            heldPlatformFloat.basePosition = grabbedBody.transform.position;
        }
        heldPlatformFloat = null;

        // Restore original alpha
        if (grabbedSprites != null && originalColors != null)
        {
            for (int i = 0; i < grabbedSprites.Length; i++)
            {
                if (grabbedSprites[i] != null)
                    grabbedSprites[i].color = originalColors[i];
            }
        }

        grabbedBody = null;
        grabbedColliders = null;
        grabbedSprites = null;
        originalColors = null;

        // Turn off beam
        if (beam != null)
            beam.enabled = false;

        rechargeTimer = rechargeDelay;
    }

    private void FixedUpdate()
    {
        UpdateCursorIcon();

        if (grabbedBody != null)
        {
            // Drain charge while holding
            currentCharge -= drainRate * Time.fixedDeltaTime;
            if (currentCharge <= 0f)
            {
                currentCharge = 0f;
                Release();
            }
        }
        else
        {
            // No object held: wait before recharging
            if (rechargeTimer > 0f)
            {
                rechargeTimer -= Time.fixedDeltaTime;
            }
            else
            {
                // Recharge fast
                currentCharge += rechargeRate * Time.fixedDeltaTime;
                if (currentCharge > maxCharge)
                    currentCharge = maxCharge;
            }
        }

        UpdateChargeBar();

        if (grabbedBody == null) return;

        Vector2 mouseWorld = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 newPos = Vector2.Lerp(grabbedBody.position, mouseWorld, followSpeed * Time.fixedDeltaTime);

        grabbedBody.MovePosition(newPos);

        // Rotate while right click is held
        if (isRotating)
            grabbedBody.MoveRotation(grabbedBody.rotation + 180f * Time.fixedDeltaTime);

        // Update beam line
        if (beam != null)
        {
            beam.SetPosition(0, transform.position);
            beam.SetPosition(1, grabbedBody.position);
        }
    }

    private void UpdateCursorIcon()
    {
        Vector2 mouseWorld = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        float dist = Vector2.Distance(transform.position, mouseWorld);

        // Check object under mouse
        Collider2D col = Physics2D.OverlapPoint(mouseWorld, debrisMask);

        bool canGrab = dist <= maxGrabDistance
                       && currentCharge > 0f;

        // if (canGrab)
        //     Cursor.SetCursor(cursorInRange, cursorHotspot, CursorMode.Auto);
        // else
        //     Cursor.SetCursor(cursorOutOfRange, cursorHotspot, CursorMode.Auto);
    }

    private void UpdateChargeBar()
    {
        if (gunFill == null) return;

        float t = Mathf.Clamp01(currentCharge / maxCharge);

        // Scale horizontally (X axis)
        gunFill.localScale = new Vector3(
            gunFillOriginalScale.x * t,
            gunFillOriginalScale.y,
            gunFillOriginalScale.z
        );

        // Shift position so the bar shrinks from one side
        float offset = (gunFillOriginalScale.x - gunFill.localScale.x) * 0.5f;

        gunFill.localPosition = new Vector3(
            gunFillOriginalPos.x - offset,
            gunFillOriginalPos.y,
            gunFillOriginalPos.z
        );
    }
}
