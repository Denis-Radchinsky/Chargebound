using UnityEngine;

public class ChargingStationMechanismScript : MonoBehaviour
{
    [SerializeField] private MechanismBaseScript mechanism;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private Sprite onSprite;
    [SerializeField] private float chargeRadius = 1.5f;
    [SerializeField] private float secondsPerCharge = 2f;
    [SerializeField] private LayerMask playerLayer;

    private float chargeTimer;

    private void Awake()
    {
        if (mechanism == null)
        {
            mechanism = GetComponent<MechanismBaseScript>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void OnEnable()
    {
        if (mechanism != null)
        {
            mechanism.StateChanged += UpdateSprite;
        }
    }

    private void OnDisable()
    {
        if (mechanism != null)
        {
            mechanism.StateChanged -= UpdateSprite;
        }
    }

    private void Start()
    {
        if (mechanism != null)
        {
            UpdateSprite(mechanism.IsOn);
        }
    }

    private void Update()
    {
        if (mechanism == null || !mechanism.IsOn)
        {
            chargeTimer = 0f;
            return;
        }

        PlayerChargeSystemScript playerCharges = FindPlayerInRange();
        if (playerCharges == null)
        {
            chargeTimer = 0f;
            return;
        }

        chargeTimer += Time.deltaTime;
        if (chargeTimer >= secondsPerCharge)
        {
            chargeTimer = 0f;
            playerCharges.RestoreCharges(1);
        }
    }

    private PlayerChargeSystemScript FindPlayerInRange()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, chargeRadius, playerLayer);
        return hit != null ? hit.GetComponentInParent<PlayerChargeSystemScript>() : null;
    }

    private void UpdateSprite(bool isOn)
    {
        if (spriteRenderer == null)
        {
            return;
        }

        Sprite nextSprite = isOn ? onSprite : offSprite;
        if (nextSprite != null)
        {
            spriteRenderer.sprite = nextSprite;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, chargeRadius);
    }
}
