using UnityEngine;

public class ProjectorMechanismScript : MonoBehaviour
{
    [SerializeField] private MechanismBaseScript mechanism;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Collider2D targetCollider;
    [SerializeField] private string activeLayerName = "Player";

    private int initialLayer;
    private int activeLayer;
    private bool initialIsTrigger;

    public bool IsActiveTarget => mechanism != null && mechanism.IsOn;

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

        if (targetCollider == null)
        {
            targetCollider = GetComponentInChildren<Collider2D>();
        }

        initialLayer = gameObject.layer;
        activeLayer = LayerMask.NameToLayer(activeLayerName);
        if (activeLayer < 0)
        {
            activeLayer = initialLayer;
        }

        if (targetCollider != null)
        {
            initialIsTrigger = targetCollider.isTrigger;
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
        gameObject.layer = isOn ? activeLayer : initialLayer;

        if (targetCollider != null)
        {
            targetCollider.enabled = isOn;
            targetCollider.isTrigger = isOn || initialIsTrigger;
            targetCollider.gameObject.layer = gameObject.layer;
        }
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
}
