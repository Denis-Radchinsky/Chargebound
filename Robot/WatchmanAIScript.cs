using UnityEngine;

public class WatchmanAIScript : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float viewDistance = 6f;
    [SerializeField] private float viewHeight = 1.2f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float fireCooldown = 1.2f;
    [SerializeField] private Vector2 muzzleOffset = new Vector2(0.45f, 0.05f);

    [Header("Audio")]
    [SerializeField] private AudioClip shootClip;

    [Header("Links")]
    [SerializeField] private RobotPatrolScript patrol;
    [SerializeField] private RobotHealthScript health;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Transform visiblePlayer;
    private float nextFireTime;

    private void Awake()
    {
        if (patrol == null)
        {
            patrol = GetComponent<RobotPatrolScript>();
        }

        if (health == null)
        {
            health = GetComponent<RobotHealthScript>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Update()
    {
        if (health != null && health.IsDead)
        {
            return;
        }

        visiblePlayer = FindVisiblePlayer();
        bool hasTarget = visiblePlayer != null;

        if (patrol != null)
        {
            patrol.SetPaused(hasTarget);
        }

        if (hasTarget)
        {
            FaceTarget(visiblePlayer.position);
            TryShoot();
        }
    }

    private Transform FindVisiblePlayer()
    {
        Vector2 facing = GetFacingDirection();
        Vector2 center = (Vector2)transform.position + facing * (viewDistance * 0.5f);
        Vector2 size = new Vector2(viewDistance, viewHeight);

        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f, playerLayer);
        Transform fallbackPlayer = null;

        foreach (Collider2D hit in hits)
        {
            if (hit == null)
            {
                continue;
            }

            Vector2 toPlayer = hit.bounds.center - transform.position;
            if (Vector2.Dot(facing, toPlayer.normalized) <= 0f)
            {
                continue;
            }

            if (!HasObstacleBetween(hit.bounds.center))
            {
                ProjectorMechanismScript projector = hit.GetComponentInParent<ProjectorMechanismScript>();
                if (projector != null && projector.IsActiveTarget)
                {
                    return hit.transform;
                }

                if (fallbackPlayer == null)
                {
                    fallbackPlayer = hit.transform;
                }
            }
        }

        return fallbackPlayer;
    }

    private bool HasObstacleBetween(Vector2 targetPosition)
    {
        Vector2 origin = GetMuzzlePosition(GetFacingDirection());
        return Physics2D.Linecast(origin, targetPosition, obstacleLayer).collider != null;
    }

    private void FaceTarget(Vector3 targetPosition)
    {
        if (spriteRenderer == null)
        {
            return;
        }

        spriteRenderer.flipX = targetPosition.x < transform.position.x;
    }

    private void TryShoot()
    {
        if (bulletPrefab == null || Time.time < nextFireTime)
        {
            return;
        }

        Vector2 direction = GetFacingDirection();
        Vector3 spawnPosition = GetMuzzlePosition(direction);
        Quaternion spawnRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        GameObject bulletObject = Instantiate(bulletPrefab, spawnPosition, spawnRotation);

        if (bulletObject.TryGetComponent(out BulletScript bullet))
        {
            bullet.Initialize(direction, bulletSpeed, gameObject);
        }

        nextFireTime = Time.time + fireCooldown;
        GameAudioManagerScript.Instance?.PlaySfxClip(shootClip);
    }

    private Vector2 GetFacingDirection()
    {
        if (spriteRenderer != null)
        {
            return spriteRenderer.flipX ? Vector2.left : Vector2.right;
        }

        if (patrol != null && Mathf.Abs(patrol.MoveDirection.x) > 0.01f)
        {
            return patrol.MoveDirection.x < 0f ? Vector2.left : Vector2.right;
        }

        return Vector2.right;
    }

    private Vector3 GetMuzzlePosition(Vector2 direction)
    {
        float offsetX = Mathf.Abs(muzzleOffset.x) * direction.x;
        return transform.position + new Vector3(offsetX, muzzleOffset.y, 0f);
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 facing = spriteRenderer != null && spriteRenderer.flipX ? Vector2.left : Vector2.right;
        Vector2 center = (Vector2)transform.position + facing * (viewDistance * 0.5f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(center, new Vector3(viewDistance, viewHeight, 0f));
    }
}
