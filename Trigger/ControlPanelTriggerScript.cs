using System.Collections.Generic;
using UnityEngine;

public class ControlPanelTriggerScript : MonoBehaviour
{
    [SerializeField] private TriggerBaseScript trigger;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private Sprite onSprite;

    private readonly HashSet<Collider2D> activeColliders = new HashSet<Collider2D>();
    private readonly List<Collider2D> invalidColliders = new List<Collider2D>();

    private void Awake()
    {
        if (trigger == null)
        {
            trigger = GetComponent<TriggerBaseScript>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void OnEnable()
    {
        if (trigger != null)
        {
            trigger.StateChanged += UpdateSprite;
        }
    }

    private void OnDisable()
    {
        if (trigger != null)
        {
            trigger.StateChanged -= UpdateSprite;
        }
    }

    private void Start()
    {
        if (trigger != null)
        {
            UpdateSprite(trigger.IsOn);
        }
    }

    private void Update()
    {
        RefreshActivatorState();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsValidActivator(other))
        {
            return;
        }

        activeColliders.Add(other);
        RefreshActivatorState();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        activeColliders.Remove(other);
        RefreshActivatorState();
    }

    private void RefreshActivatorState()
    {
        invalidColliders.Clear();
        foreach (Collider2D activeCollider in activeColliders)
        {
            if (activeCollider == null || !IsValidActivator(activeCollider))
            {
                invalidColliders.Add(activeCollider);
            }
        }

        foreach (Collider2D invalidCollider in invalidColliders)
        {
            activeColliders.Remove(invalidCollider);
        }

        if (trigger != null)
        {
            trigger.SetState(activeColliders.Count > 0);
        }
    }

    private bool IsValidActivator(Collider2D other)
    {
        if (other == null)
        {
            return false;
        }

        if (other.GetComponentInParent<PlayerInteractionScript>() != null)
        {
            return true;
        }

        WorkerAIScript worker = other.GetComponentInParent<WorkerAIScript>();
        if (worker == null)
        {
            return false;
        }

        RobotHealthScript health = worker.GetComponent<RobotHealthScript>();
        return health != null && !health.IsDead;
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
