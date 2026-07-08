using UnityEngine;

public class RobotPatrolScript : MonoBehaviour
{
    [Header("Patrol")]
    [SerializeField] private Transform secondPoint;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float pointReachDistance = 0.12f;

    [Header("Obstacle handling")]
    [SerializeField] private bool allowJump = true;
    [SerializeField] private float jumpVelocity = 7f;
    [SerializeField] private float jumpCooldown = 0.25f;
    [SerializeField] private float stuckCheckTime = 0.8f;
    [SerializeField] private float minProgressDistance = 0.08f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask frontObstacleLayer;
    [SerializeField] private LayerMask crateBlockingLayer;
    [SerializeField] private float groundCheckDistance = 0.08f;
    [SerializeField] private float frontCheckDistance = 0.08f;
    [SerializeField] private float cratePushCheckDistance = 0.08f;
    [SerializeField] private bool useZeroFrictionMaterial = true;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private readonly RaycastHit2D[] castHits = new RaycastHit2D[8];

    private Rigidbody2D robotRigidbody;
    private Collider2D robotCollider;
    private Vector2 firstPoint;
    private Vector2 currentTarget;
    private Vector2 lastProgressPosition;
    private float stuckTimer;
    private float nextJumpTime;
    private bool paused;

    public Vector2 MoveDirection { get; private set; } = Vector2.right;
    public bool IsPaused => paused;

    private void Awake()
    {
        robotRigidbody = GetComponent<Rigidbody2D>();
        robotCollider = GetComponent<Collider2D>();

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (useZeroFrictionMaterial && robotCollider != null)
        {
            robotCollider.sharedMaterial = new PhysicsMaterial2D("RobotZeroFriction")
            {
                friction = 0f,
                bounciness = 0f,
            };
        }

        firstPoint = transform.position;
        currentTarget = secondPoint != null ? (Vector2)secondPoint.position : firstPoint;
        lastProgressPosition = transform.position;
    }

    private void FixedUpdate()
    {
        if (paused || robotRigidbody == null)
        {
            StopHorizontalMovement();
            return;
        }

        Patrol();
    }

    public void SetPaused(bool isPaused)
    {
        paused = isPaused;
        if (paused)
        {
            StopHorizontalMovement();
        }
    }

    private void Patrol()
    {
        Vector2 position = robotRigidbody.position;
        float distanceToTarget = Mathf.Abs(currentTarget.x - position.x);

        if (distanceToTarget <= pointReachDistance)
        {
            SwitchTarget();
            return;
        }

        float directionX = Mathf.Sign(currentTarget.x - position.x);
        MoveDirection = new Vector2(directionX, 0f);

        bool canMoveForward = CanMoveForward(MoveDirection, out bool shouldJump);
        Vector2 velocity = robotRigidbody.linearVelocity;
        velocity.x = canMoveForward ? directionX * moveSpeed : 0f;

        if (shouldJump)
        {
            velocity.y = jumpVelocity;
            nextJumpTime = Time.time + jumpCooldown;
        }

        robotRigidbody.linearVelocity = velocity;

        UpdateSpriteDirection(directionX);
        CheckStuck(position);
    }

    private bool CanMoveForward(Vector2 direction, out bool shouldJump)
    {
        shouldJump = false;

        if (!TryGetFrontHit(direction, out RaycastHit2D hit))
        {
            return true;
        }

        if (IsCrateBlockedByWall(hit.collider, direction))
        {
            return false;
        }

        if (allowJump && IsGrounded() && Time.time >= nextJumpTime)
        {
            shouldJump = true;
        }

        return true;
    }

    private bool TryGetFrontHit(Vector2 direction, out RaycastHit2D frontHit)
    {
        frontHit = default;
        if (robotCollider == null)
        {
            return false;
        }

        LayerMask obstacleMask = frontObstacleLayer.value != 0 ? frontObstacleLayer : groundLayer;
        ContactFilter2D filter = new ContactFilter2D
        {
            useLayerMask = true,
            useTriggers = false,
        };
        filter.SetLayerMask(obstacleMask);

        int hitCount = robotCollider.Cast(direction.normalized, filter, castHits, frontCheckDistance);
        for (int i = 0; i < hitCount; i++)
        {
            if (castHits[i].collider != null)
            {
                frontHit = castHits[i];
                return true;
            }
        }

        return false;
    }

    private bool IsCrateBlockedByWall(Collider2D hitCollider, Vector2 direction)
    {
        if (hitCollider == null || crateBlockingLayer.value == 0)
        {
            return false;
        }

        CrateScript crate = hitCollider.GetComponentInParent<CrateScript>();
        return crate != null &&
               crate.HasObstacleInDirection(direction, crateBlockingLayer, cratePushCheckDistance);
    }

    private void CheckStuck(Vector2 currentPosition)
    {
        float progress = Mathf.Abs(currentPosition.x - lastProgressPosition.x);
        if (progress >= minProgressDistance)
        {
            lastProgressPosition = currentPosition;
            stuckTimer = 0f;
            return;
        }

        stuckTimer += Time.fixedDeltaTime;
        if (stuckTimer >= stuckCheckTime)
        {
            SwitchTarget();
        }
    }

    private void SwitchTarget()
    {
        Vector2 second = secondPoint != null ? (Vector2)secondPoint.position : firstPoint;
        currentTarget = Vector2.Distance(currentTarget, firstPoint) < Vector2.Distance(currentTarget, second)
            ? second
            : firstPoint;
        lastProgressPosition = robotRigidbody != null ? robotRigidbody.position : (Vector2)transform.position;
        stuckTimer = 0f;
    }

    private bool IsGrounded()
    {
        if (robotCollider == null)
        {
            return false;
        }

        Bounds bounds = robotCollider.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y + 0.02f);
        return Physics2D.Raycast(origin, Vector2.down, groundCheckDistance, groundLayer).collider != null;
    }

    private void StopHorizontalMovement()
    {
        if (robotRigidbody == null)
        {
            return;
        }

        Vector2 velocity = robotRigidbody.linearVelocity;
        velocity.x = 0f;
        robotRigidbody.linearVelocity = velocity;
    }

    private void UpdateSpriteDirection(float directionX)
    {
        if (spriteRenderer != null && Mathf.Abs(directionX) > 0.01f)
        {
            spriteRenderer.flipX = directionX < 0f;
        }
    }
}
