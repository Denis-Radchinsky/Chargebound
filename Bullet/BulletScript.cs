using UnityEngine;

public interface IDamageable
{
    void TakeDamage(int damage);
}

public class BulletScript : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifeTime = 3f;

    [Header("Damage")]
    [SerializeField] private int damage = 1;
    [SerializeField] private LayerMask damageLayers;
    [SerializeField] private bool destroyAfterDamage = true;

    [Header("Blocking")]
    [SerializeField] private LayerMask blockingLayers;

    private Rigidbody2D bulletRigidbody;
    private Collider2D bulletCollider;
    private Vector2 direction = Vector2.right;
    private GameObject owner;

    private void Awake()
    {
        bulletRigidbody = GetComponent<Rigidbody2D>();
        bulletCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        ApplyVelocity();
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (bulletRigidbody == null)
        {
            transform.position += (Vector3)(direction * speed * Time.deltaTime);
        }
    }

    public void Initialize(Vector2 moveDirection, float moveSpeed, GameObject ownerObject)
    {
        if (moveDirection.sqrMagnitude > Mathf.Epsilon)
        {
            direction = moveDirection.normalized;
        }

        speed = Mathf.Max(0f, moveSpeed);
        owner = ownerObject;

        IgnoreOwnerCollisions();
        ApplyVelocity();
    }

    private void ApplyVelocity()
    {
        if (bulletRigidbody != null)
        {
            bulletRigidbody.linearVelocity = direction * speed;
        }
    }

    private void IgnoreOwnerCollisions()
    {
        if (owner == null || bulletCollider == null)
        {
            return;
        }

        Collider2D[] ownerColliders = owner.GetComponentsInChildren<Collider2D>();
        foreach (Collider2D ownerCollider in ownerColliders)
        {
            if (ownerCollider != null)
            {
                Physics2D.IgnoreCollision(bulletCollider, ownerCollider, true);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.collider);
    }

    private void HandleHit(Collider2D other)
    {
        if (other == null || IsOwnerCollider(other))
        {
            return;
        }

        bool damaged = TryDamage(other);
        bool blocked = IsLayerInMask(other.gameObject.layer, blockingLayers);

        if ((damaged && destroyAfterDamage) || blocked)
        {
            Destroy(gameObject);
        }
    }

    private bool TryDamage(Collider2D other)
    {
        IDamageable damageable = other.GetComponentInParent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(damage);
            return true;
        }

        return false;
    }

    private bool IsOwnerCollider(Collider2D other)
    {
        if (owner == null)
        {
            return false;
        }

        Transform otherTransform = other.transform;
        Transform ownerTransform = owner.transform;
        return otherTransform == ownerTransform || otherTransform.IsChildOf(ownerTransform);
    }

    private static bool IsLayerInMask(int layer, LayerMask layerMask)
    {
        return (layerMask.value & (1 << layer)) != 0;
    }
}
