using UnityEngine;

public class TurretAIScript : MonoBehaviour
{
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float fireCooldown = 1f;
    [SerializeField] private Vector2 muzzleOffset = new Vector2(0.45f, 0.05f);

    [Header("Audio")]
    [SerializeField] private AudioClip shootClip;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private RobotHealthScript health;

    private Transform target;
    private float nextFireTime;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (health == null)
        {
            health = GetComponent<RobotHealthScript>();
        }
    }

    private void Update()
    {
        if (health != null && health.IsDead)
        {
            return;
        }

        target = FindTarget();
        if (target == null)
        {
            return;
        }

        FaceTarget(target.position);
        TryShoot();
    }

    private Transform FindTarget()
    {
        Transform projectorTarget = RobotTargetingHelper.FindBestActiveProjectorInRange(
            transform.position,
            detectionRadius,
            obstacleLayer,
            transform);
        if (projectorTarget != null)
        {
            return projectorTarget;
        }

        PlayerChargeSystemScript[] players = FindObjectsByType<PlayerChargeSystemScript>();
        foreach (PlayerChargeSystemScript player in players)
        {
            if (player == null)
            {
                continue;
            }

            Vector2 targetPosition = player.transform.position;
            if (Vector2.Distance(transform.position, targetPosition) <= detectionRadius &&
                RobotTargetingHelper.HasClearLine(transform.position, targetPosition, player.transform, transform, obstacleLayer))
            {
                return player.transform;
            }
        }

        return null;
    }

    private void FaceTarget(Vector3 targetPosition)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = targetPosition.x < transform.position.x;
        }
    }

    private void TryShoot()
    {
        if (bulletPrefab == null || Time.time < nextFireTime)
        {
            return;
        }

        Vector2 direction = spriteRenderer != null && spriteRenderer.flipX ? Vector2.left : Vector2.right;
        Vector3 spawnPosition = transform.position + new Vector3(Mathf.Abs(muzzleOffset.x) * direction.x, muzzleOffset.y, 0f);
        Quaternion rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        GameObject bulletObject = Instantiate(bulletPrefab, spawnPosition, rotation);

        if (bulletObject.TryGetComponent(out BulletScript bullet))
        {
            bullet.Initialize(direction, bulletSpeed, gameObject);
        }

        nextFireTime = Time.time + fireCooldown;
        GameAudioManagerScript.Instance?.PlaySfxClip(shootClip);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
