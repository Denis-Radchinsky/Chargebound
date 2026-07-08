using UnityEngine;

public class WorkerAIScript : MonoBehaviour
{
    [Header("Crate handling")]
    [SerializeField] private LayerMask crateLayer;
    [SerializeField] private LayerMask blockedPlaceLayer;
    [SerializeField] private float crateCheckDistance = 0.45f;
    [SerializeField] private Vector2 crateCheckSize = new Vector2(0.45f, 0.55f);
    [SerializeField] private Vector2 placeBehindOffset = new Vector2(0.75f, 0f);
    [SerializeField] private Vector2 placeCheckScale = new Vector2(0.9f, 0.9f);
    [SerializeField] private float actionCooldown = 0.35f;

    [Header("Links")]
    [SerializeField] private RobotPatrolScript patrol;
    [SerializeField] private RobotHealthScript health;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private float nextActionTime;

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

        if (Time.time < nextActionTime)
        {
            return;
        }

        CrateScript crate = FindCrateInFront();
        if (crate != null && TryMoveCrateBehind(crate))
        {
            nextActionTime = Time.time + actionCooldown;
        }
    }

    private CrateScript FindCrateInFront()
    {
        Vector2 facing = GetFacingDirection();
        Vector2 center = (Vector2)transform.position + facing * crateCheckDistance;
        Collider2D hit = Physics2D.OverlapBox(center, crateCheckSize, 0f, crateLayer);
        return hit != null ? hit.GetComponentInParent<CrateScript>() : null;
    }

    private bool TryMoveCrateBehind(CrateScript crate)
    {
        Collider2D crateCollider = crate.GetComponentInChildren<Collider2D>();
        if (crateCollider == null)
        {
            return false;
        }

        Vector2 facing = GetFacingDirection();
        Vector3 targetPosition = transform.position -
            new Vector3(Mathf.Abs(placeBehindOffset.x) * facing.x, -placeBehindOffset.y, 0f);

        Vector2 checkSize = Vector2.Scale(crateCollider.bounds.size, placeCheckScale);
        if (Physics2D.OverlapBox(targetPosition, checkSize, crate.transform.eulerAngles.z, blockedPlaceLayer) != null)
        {
            return false;
        }

        Rigidbody2D crateRigidbody = crate.GetComponent<Rigidbody2D>();
        if (crateRigidbody != null)
        {
            crateRigidbody.linearVelocity = Vector2.zero;
            crateRigidbody.position = targetPosition;
        }
        else
        {
            crate.transform.position = targetPosition;
        }

        return true;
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

    private void OnDrawGizmosSelected()
    {
        Vector2 facing = spriteRenderer != null && spriteRenderer.flipX ? Vector2.left : Vector2.right;
        Vector2 center = (Vector2)transform.position + facing * crateCheckDistance;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(center, crateCheckSize);
    }
}
