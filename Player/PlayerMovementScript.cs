using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementScript : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float acceleration = 80f;
    [SerializeField] private float deceleration = 90f;
    [SerializeField] private Animator animator;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float jumpBufferTime = 0.12f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float feetCheckInset = 0.03f;
    [SerializeField] private float feetCheckRadius = 0.1f;
    [SerializeField] private float feetCheckDistance = 0.08f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float suppressJumpAfterCrateActionTime = 0.15f;

    [Header("Better jump")]
    [SerializeField] private float fallGravityMultiplier = 2.2f;
    [SerializeField] private float lowJumpGravityMultiplier = 2.8f;
    [SerializeField] private float maxFallSpeed = -24f;

    [Header("Wall fix")]
    [SerializeField] private bool useZeroFrictionMaterial = true;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Audio")]
    [SerializeField] private AudioClip walkLoopClip;
    [SerializeField] private AudioSource walkLoopSource;
    [SerializeField, Range(0f, 1f)] private float walkLoopVolume = 1f;
    [SerializeField] private float minWalkSpeedForSound = 0.1f;

    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[4];

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private float horizontalInput;
    private float jumpBufferCounter;
    private float coyoteCounter;
    private float suppressJumpUntil;
    private float freezeUntil;
    private float movingPlatformGroundedUntil;
    private Vector2 movingPlatformVelocity;
    private bool jumpedSinceGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (useZeroFrictionMaterial && bodyCollider != null)
        {
            bodyCollider.sharedMaterial = new PhysicsMaterial2D("PlayerZeroFriction")
            {
                friction = 0f,
                bounciness = 0f,
            };
        }
    }

    private void Update()
    {
        ReadInput();
        UpdateSpriteDirection();
    }

    private void FixedUpdate()
    {
        if (Time.time < freezeUntil)
        {
            StopWalkLoop();
            horizontalInput = 0f;
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            ApplyBetterGravity();
            return;
        }

        bool jumpSuppressed = Time.time < suppressJumpUntil;
        bool grounded = IsGrounded();

        jumpBufferCounter = Mathf.Max(0f, jumpBufferCounter - Time.fixedDeltaTime);

        if (jumpSuppressed)
        {
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }
        else if (grounded)
        {
            coyoteCounter = coyoteTime;
            jumpedSinceGrounded = false;
        }
        else
        {
            coyoteCounter = Mathf.Max(0f, coyoteCounter - Time.fixedDeltaTime);
        }

        Move();
        TryJump();
        UpdateWalkLoop(grounded && !jumpedSinceGrounded);
        ApplyBetterGravity();

    }

    private void OnDisable()
    {
        StopWalkLoop();
    }

    private void ReadInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            horizontalInput = 0f;
            return;
        }

        if (OneShotInfoPopupZoneScript.ShouldBlockGameplayInput)
        {
            horizontalInput = 0f;
            return;
        }

        if (Time.time < freezeUntil)
        {
            horizontalInput = 0f;
            return;
        }

        horizontalInput = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        {
            horizontalInput -= 1f;
        }

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            horizontalInput += 1f;
        }

        if (Time.time < suppressJumpUntil)
        {
            return;
        }

        if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame ||
            keyboard.spaceKey.wasPressedThisFrame)
        {
            jumpBufferCounter = jumpBufferTime;
        }
    }

    private void Move()
    {
        Vector2 platformVelocity = GetActiveMovingPlatformVelocity();
        float targetX = horizontalInput * moveSpeed + platformVelocity.x;
        float rate = Mathf.Abs(horizontalInput) > 0.01f ? acceleration : deceleration;
        Vector2 velocity = rb.linearVelocity;
        velocity.x = Mathf.MoveTowards(velocity.x, targetX, rate * Time.fixedDeltaTime);

        if (platformVelocity.y > 0f && velocity.y < platformVelocity.y)
        {
            velocity.y = platformVelocity.y;
        }

        rb.linearVelocity = velocity;
    }

    private void TryJump()
    {
        if (jumpBufferCounter <= 0f || coyoteCounter <= 0f || jumpedSinceGrounded)
        {
            return;
        }

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        movingPlatformVelocity = Vector2.zero;
        movingPlatformGroundedUntil = 0f;
        jumpBufferCounter = 0f;
        coyoteCounter = 0f;
        jumpedSinceGrounded = true;
    }

    public void NotifyCratePickupSuppressJumpSpam()
    {
        CancelBufferedJump();
        suppressJumpUntil = Mathf.Max(suppressJumpUntil, Time.time + suppressJumpAfterCrateActionTime);
    }

    public void CancelBufferedJump()
    {
        jumpBufferCounter = 0f;
        coyoteCounter = 0f;
    }

    public void FreezeMovement(float seconds)
    {
        freezeUntil = Mathf.Max(freezeUntil, Time.time + Mathf.Max(0f, seconds));
        CancelBufferedJump();
    }

    private void ApplyBetterGravity()
    {
        Vector2 velocity = rb.linearVelocity;
        float multiplier = 1f;

        if (velocity.y < 0f)
        {
            multiplier = fallGravityMultiplier;
        }
        else if (velocity.y > 0f && !IsJumpHeld())
        {
            multiplier = lowJumpGravityMultiplier;
        }

        velocity += Physics2D.gravity * rb.gravityScale * ((multiplier - 1f) * Time.fixedDeltaTime);
        velocity.y = Mathf.Max(velocity.y, maxFallSpeed);
        rb.linearVelocity = velocity;
    }

    private bool IsGrounded()
    {
        if (Time.time <= movingPlatformGroundedUntil)
        {
            return true;
        }

        if (bodyCollider == null || groundLayer.value == 0)
        {
            return false;
        }

        Bounds bounds = bodyCollider.bounds;
        Vector2 feet = new Vector2(bounds.center.x, bounds.min.y + feetCheckInset);
        ContactFilter2D contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(groundLayer);
        contactFilter.useTriggers = false;
        Vector2 feetCheckSize = GetFeetCheckSize(bounds);

        int count = Physics2D.CapsuleCast(
            feet,
            feetCheckSize,
            CapsuleDirection2D.Horizontal,
            0f,
            Vector2.down,
            contactFilter,
            groundHits,
            feetCheckDistance);

        for (int i = 0; i < count; i++)
        {
            if (groundHits[i].normal.y > 0.5f)
            {
                return true;
            }
        }

        return false;
    }

    private Vector2 GetFeetCheckSize(Bounds bounds)
    {
        float height = feetCheckRadius * 2f;
        float width = Mathf.Max(height, bounds.size.x - feetCheckInset * 2f);
        return new Vector2(width, height);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        RefreshMovingPlatformGrounded(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        RefreshMovingPlatformGrounded(collision);
    }

    private void RefreshMovingPlatformGrounded(Collision2D collision)
    {
        if (collision.collider == null)
        {
            return;
        }

        ConveyorPlatformMechanismScript platform =
            collision.collider.GetComponentInParent<ConveyorPlatformMechanismScript>();
        if (platform == null)
        {
            return;
        }

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                movingPlatformGroundedUntil = Time.time + coyoteTime;
                movingPlatformVelocity = platform.CurrentVelocity;
                return;
            }
        }
    }

    private Vector2 GetActiveMovingPlatformVelocity()
    {
        return Time.time <= movingPlatformGroundedUntil ? movingPlatformVelocity : Vector2.zero;
    }

    private void UpdateSpriteDirection()
    {
        if (spriteRenderer == null || Mathf.Abs(horizontalInput) < 0.01f)
        {
            return;
        }

        spriteRenderer.flipX = horizontalInput < 0f;
    }

    private void UpdateWalkLoop(bool grounded)
    {
        bool shouldPlay = grounded &&
                          Mathf.Abs(horizontalInput) > 0.01f &&
                          Mathf.Abs(rb.linearVelocity.x) > minWalkSpeedForSound;

        if (!shouldPlay)
        {
            StopWalkLoop();
            return;
        }

        EnsureWalkLoopSource();
        if (walkLoopSource == null || walkLoopClip == null)
        {
            return;
        }

        if (!walkLoopSource.isPlaying)
        {
            walkLoopSource.Play();
        }
    }

    private void EnsureWalkLoopSource()
    {
        if (walkLoopClip == null)
        {
            return;
        }

        if (walkLoopSource == null)
        {
            walkLoopSource = gameObject.AddComponent<AudioSource>();
        }

        if (GameAudioManagerScript.Instance != null)
        {
            GameAudioManagerScript.Instance.ConfigureSfxAudioSource(walkLoopSource);
        }

        walkLoopSource.clip = walkLoopClip;
        walkLoopSource.loop = true;
        walkLoopSource.volume = walkLoopVolume;
    }

    private void StopWalkLoop()
    {
        if (walkLoopSource != null && walkLoopSource.isPlaying)
        {
            walkLoopSource.Stop();
        }
    }

    private static bool IsJumpHeld()
    {
        Keyboard keyboard = Keyboard.current;
        return keyboard != null &&
               (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed || keyboard.spaceKey.isPressed);
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D selectedCollider = bodyCollider != null ? bodyCollider : GetComponent<Collider2D>();
        if (selectedCollider == null)
        {
            return;
        }

        Bounds bounds = selectedCollider.bounds;
        Vector2 feet = new Vector2(bounds.center.x, bounds.min.y + feetCheckInset);
        Vector2 feetCheckSize = GetFeetCheckSize(bounds);
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(feet, feetCheckSize);
        Gizmos.DrawLine(feet, feet + Vector2.down * feetCheckDistance);
    }
}
