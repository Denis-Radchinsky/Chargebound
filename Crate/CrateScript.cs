using UnityEngine;

public class CrateScript : MonoBehaviour, IInteractable, IDamageable
{
    [SerializeField] private bool destroyableByBullet;
    [SerializeField] private Vector2 dropCheckScale = new Vector2(0.9f, 0.9f);

    private Rigidbody2D crateRigidbody;
    private Collider2D crateCollider;
    private Vector2 dropCheckSize = Vector2.one;
    private readonly RaycastHit2D[] castHits = new RaycastHit2D[4];
    private bool isHeld;

    private void Awake()
    {
        crateRigidbody = GetComponent<Rigidbody2D>();
        crateCollider = GetComponent<Collider2D>();

        if (crateCollider != null)
        {
            dropCheckSize = crateCollider.bounds.size;
        }
    }

    public bool CanInteract(PlayerInteractionScript player)
    {
        return !isHeld && player != null && !player.HasHeldCrate;
    }

    public void Interact(PlayerInteractionScript player)
    {
        if (!CanInteract(player) || !player.TryPickUpCrate(this))
        {
            return;
        }

        isHeld = true;

        if (crateRigidbody != null)
        {
            crateRigidbody.linearVelocity = Vector2.zero;
            crateRigidbody.simulated = false;
        }

        if (crateCollider != null)
        {
            crateCollider.enabled = false;
        }

        MoveWhileHeld(player.GetHoldPosition());
    }

    public bool CanDrop(LayerMask blockedDropLayer)
    {
        if (blockedDropLayer.value == 0)
        {
            return true;
        }

        Vector2 checkSize = Vector2.Scale(dropCheckSize, dropCheckScale);
        return Physics2D.OverlapBox(transform.position, checkSize, transform.eulerAngles.z, blockedDropLayer) == null;
    }

    public void MoveWhileHeld(Vector3 position)
    {
        if (isHeld)
        {
            transform.position = position;
        }
    }

    public void Drop()
    {
        isHeld = false;

        if (crateCollider != null)
        {
            crateCollider.enabled = true;
        }

        if (crateRigidbody != null)
        {
            crateRigidbody.simulated = true;
            crateRigidbody.linearVelocity = Vector2.zero;
        }
    }

    public bool HasObstacleInDirection(Vector2 direction, LayerMask obstacleLayer, float distance)
    {
        if (crateCollider == null || obstacleLayer.value == 0)
        {
            return false;
        }

        ContactFilter2D filter = new ContactFilter2D
        {
            useLayerMask = true,
            useTriggers = false,
        };
        filter.SetLayerMask(obstacleLayer);

        return crateCollider.Cast(direction.normalized, filter, castHits, distance) > 0;
    }

    public void TakeDamage(int damage)
    {
        if (destroyableByBullet && damage > 0)
        {
            Destroy(gameObject);
        }
    }

    public void DestroyCrate()
    {
        Destroy(gameObject);
    }
}
