using UnityEngine;

public class PulsarAIScript : MonoBehaviour
{
    [Header("Flying patrol")]
    [SerializeField] private Transform[] pathPoints;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float pointReachDistance = 0.08f;
    [SerializeField] private bool loop = true;

    [Header("Impulse")]
    [SerializeField] private float impulseCooldown = 4f;
    [SerializeField] private float impulseRadius = 2.5f;
    [SerializeField] private float robotDisableSeconds = 5f;
    [SerializeField] private float playerFreezeSeconds = 5f;
    [SerializeField] private LayerMask robotLayer;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask coilLayer;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Audio")]
    [SerializeField] private AudioClip impulseClip;

    [Header("UI")]
    [SerializeField] private PlayerNotificationHudScript playerNotificationHud;

    private Vector2 startPoint;
    private int targetIndex;
    private int direction = 1;
    private float nextImpulseTime;

    private void Awake()
    {
        startPoint = transform.position;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (playerNotificationHud == null)
        {
            playerNotificationHud = FindAnyObjectByType<PlayerNotificationHudScript>();
        }

        targetIndex = pathPoints != null && pathPoints.Length > 0 ? 1 : 0;
        nextImpulseTime = Time.time + impulseCooldown;
    }

    private void Update()
    {
        Patrol();

        if (Time.time >= nextImpulseTime)
        {
            UseImpulse();
            nextImpulseTime = Time.time + impulseCooldown;
        }
    }

    private void Patrol()
    {
        if (pathPoints == null || pathPoints.Length == 0)
        {
            return;
        }

        Vector2 current = transform.position;
        Vector2 target = GetTargetPoint();
        Vector2 next = Vector2.MoveTowards(current, target, moveSpeed * Time.deltaTime);
        Vector2 delta = next - current;

        transform.position = next;

        if (spriteRenderer != null && Mathf.Abs(delta.x) > 0.01f)
        {
            spriteRenderer.flipX = delta.x < 0f;
        }

        if (Vector2.Distance(next, target) <= pointReachDistance)
        {
            SelectNextTarget();
        }
    }

    private void UseImpulse()
    {
        GameAudioManagerScript.Instance?.PlaySfxClip(impulseClip);

        RobotHealthScript[] robots = FindObjectsByType<RobotHealthScript>(FindObjectsSortMode.None);
        foreach (RobotHealthScript robot in robots)
        {
            if (robot != null && !robot.IsDead && robot.gameObject != gameObject &&
                Vector2.Distance(transform.position, robot.transform.position) <= impulseRadius)
            {
                robot.DisableTemporarily(robotDisableSeconds);
            }
        }

        bool pulsarMessageShown = false;
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, impulseRadius, playerLayer))
        {
            PlayerMovementScript player = hit.GetComponentInParent<PlayerMovementScript>();
            if (player != null)
            {
                player.FreezeMovement(playerFreezeSeconds);
                if (!pulsarMessageShown)
                {
                    playerNotificationHud?.ShowPulsarSystemOffline();
                    pulsarMessageShown = true;
                }
            }
        }

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, impulseRadius, coilLayer))
        {
            CoilTriggerScript coil = hit.GetComponentInParent<CoilTriggerScript>();
            if (coil != null)
            {
                coil.ActivateByImpulse();
            }
        }
    }

    private Vector2 GetTargetPoint()
    {
        if (targetIndex == 0)
        {
            return startPoint;
        }

        Transform point = pathPoints[targetIndex - 1];
        return point != null ? (Vector2)point.position : startPoint;
    }

    private void SelectNextTarget()
    {
        if (loop)
        {
            targetIndex = (targetIndex + 1) % (pathPoints.Length + 1);
            return;
        }

        if (targetIndex == pathPoints.Length)
        {
            direction = -1;
        }
        else if (targetIndex == 0)
        {
            direction = 1;
        }

        targetIndex += direction;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, impulseRadius);
    }
}
