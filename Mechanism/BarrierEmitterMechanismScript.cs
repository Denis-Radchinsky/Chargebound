using UnityEngine;

public class BarrierEmitterMechanismScript : MonoBehaviour
{
    [SerializeField] private MechanismBaseScript mechanism;
    [SerializeField] private SpriteRenderer emitterSpriteRenderer;
    [SerializeField] private Sprite emitterOffSprite;
    [SerializeField] private Sprite emitterOnSprite;

    [Header("Barrier")]
    [SerializeField] private GameObject barrierObject;
    [SerializeField] private SpriteRenderer barrierSpriteRenderer;
    [SerializeField] private Sprite barrierSprite;
    [SerializeField] private Collider2D[] barrierColliders;
    [SerializeField] private string activeBarrierLayerName = "GlassWall";

    private int initialBarrierLayer;
    private int activeBarrierLayer;

    private void Awake()
    {
        if (mechanism == null)
        {
            mechanism = GetComponent<MechanismBaseScript>();
        }

        if (emitterSpriteRenderer == null)
        {
            emitterSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (barrierObject != null)
        {
            initialBarrierLayer = barrierObject.layer;
        }

        activeBarrierLayer = LayerMask.NameToLayer(activeBarrierLayerName);
        if (activeBarrierLayer < 0)
        {
            activeBarrierLayer = initialBarrierLayer;
        }

        if (barrierSpriteRenderer == null && barrierObject != null)
        {
            barrierSpriteRenderer = barrierObject.GetComponentInChildren<SpriteRenderer>();
        }

        if ((barrierColliders == null || barrierColliders.Length == 0) && barrierObject != null)
        {
            barrierColliders = barrierObject.GetComponentsInChildren<Collider2D>(true);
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
        UpdateEmitterSprite(isOn);
        UpdateBarrier(isOn);
    }

    private void UpdateEmitterSprite(bool isOn)
    {
        if (emitterSpriteRenderer == null)
        {
            return;
        }

        Sprite nextSprite = isOn ? emitterOnSprite : emitterOffSprite;
        if (nextSprite != null)
        {
            emitterSpriteRenderer.sprite = nextSprite;
        }
    }

    private void UpdateBarrier(bool isOn)
    {
        if (barrierObject != null)
        {
            barrierObject.SetActive(isOn);
            barrierObject.layer = isOn ? activeBarrierLayer : initialBarrierLayer;
        }

        if (barrierSpriteRenderer != null)
        {
            barrierSpriteRenderer.enabled = isOn;
            if (barrierSprite != null)
            {
                barrierSpriteRenderer.sprite = barrierSprite;
            }
        }

        if (barrierColliders == null)
        {
            return;
        }

        foreach (Collider2D barrierCollider in barrierColliders)
        {
            if (barrierCollider != null)
            {
                barrierCollider.enabled = isOn;
                barrierCollider.gameObject.layer = isOn ? activeBarrierLayer : initialBarrierLayer;
            }
        }
    }
}
