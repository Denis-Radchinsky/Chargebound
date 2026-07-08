using UnityEngine;

public class SteelDoorMechanismScript : MonoBehaviour
{
    [SerializeField] private MechanismBaseScript mechanism;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Collider2D[] blockingColliders;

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

        if (blockingColliders == null || blockingColliders.Length == 0)
        {
            blockingColliders = GetComponentsInChildren<Collider2D>();
        }
    }

    private void OnEnable()
    {
        if (mechanism != null)
        {
            mechanism.StateChanged += ApplyState;
        }
    }

    private void OnDisable()
    {
        if (mechanism != null)
        {
            mechanism.StateChanged -= ApplyState;
        }
    }

    private void Start()
    {
        if (mechanism != null)
        {
            ApplyState(mechanism.IsOn);
        }
    }

    private void ApplyState(bool isOn)
    {
        UpdateSprite(isOn);
        UpdateColliders(isOn);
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

    private void UpdateColliders(bool isOn)
    {
        if (blockingColliders == null)
        {
            return;
        }

        bool shouldBlock = !isOn;
        foreach (Collider2D blockingCollider in blockingColliders)
        {
            if (blockingCollider != null)
            {
                blockingCollider.enabled = shouldBlock;
            }
        }
    }
}
