using System.Collections;
using UnityEngine;

public class CoilTriggerScript : MonoBehaviour
{
    [SerializeField] private TriggerBaseScript trigger;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private Sprite onSprite;
    [SerializeField] private float activeSeconds = 15f;

    private Coroutine activeRoutine;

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

    public void ActivateByImpulse()
    {
        if (activeRoutine != null)
        {
            StopCoroutine(activeRoutine);
        }

        activeRoutine = StartCoroutine(ActiveRoutine());
    }

    private IEnumerator ActiveRoutine()
    {
        trigger?.SetState(true);
        yield return new WaitForSeconds(activeSeconds);
        trigger?.SetState(false);
        activeRoutine = null;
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
