using UnityEngine;

public class BlasterAbilityScript : MonoBehaviour, IPlayerAbility
{
    [Header("Ability")]
    [SerializeField] private int chargeCost = 0;
    [SerializeField] private float fireCooldown = 0.2f;

    [Header("Bullet")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed = 12f;
    [SerializeField] private Vector2 muzzleOffset = new Vector2(0.55f, 0.05f);

    [Header("Audio")]
    [SerializeField] private AudioClip shootClip;

    [Header("Facing")]
    [SerializeField] private SpriteRenderer playerSpriteRenderer;

    private float nextFireTime;

    public int ChargeCost => chargeCost;

    private void Awake()
    {
        if (playerSpriteRenderer == null)
        {
            playerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    public bool CanUseAbility()
    {
        return bulletPrefab != null && Time.time >= nextFireTime;
    }

    public void UseAbility()
    {
        if (!CanUseAbility())
        {
            return;
        }

        Vector2 direction = GetFacingDirection();
        Vector3 spawnPosition = GetSpawnPosition(direction);
        Quaternion spawnRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

        GameObject bulletObject = Instantiate(bulletPrefab, spawnPosition, spawnRotation);
        if (bulletObject.TryGetComponent(out BulletScript bullet))
        {
            bullet.Initialize(direction, bulletSpeed, gameObject);
        }

        nextFireTime = Time.time + fireCooldown;
        GameAudioManagerScript.Instance?.PlaySfxClip(shootClip);
    }

    private Vector3 GetSpawnPosition(Vector2 direction)
    {
        float offsetX = Mathf.Abs(muzzleOffset.x) * direction.x;
        return transform.position + new Vector3(offsetX, muzzleOffset.y, 0f);
    }

    private Vector2 GetFacingDirection()
    {
        if (playerSpriteRenderer != null && playerSpriteRenderer.flipX)
        {
            return Vector2.left;
        }

        return Vector2.right;
    }
}
