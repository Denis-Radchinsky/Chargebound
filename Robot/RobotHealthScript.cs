using System.Collections;
using UnityEngine;

public class RobotHealthScript : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 4;
    [SerializeField] private bool startDisabled;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite aliveSprite;
    [SerializeField] private Sprite deadSprite;
    [SerializeField] private Behaviour[] disableOnDeath;
    [SerializeField] private Rigidbody2D robotRigidbody;
    [SerializeField] private float aliveMass = 1000f;
    [SerializeField] private float deadMass = 2f;

    [Header("Audio")]
    [SerializeField] private AudioClip damageClip;
    [SerializeField] private AudioClip disabledClip;

    private int currentHealth;
    private bool isDead;
    private Coroutine disableRoutine;

    public bool IsDead => isDead;
    public bool IsDisabled => isDead;

    private void Awake()
    {
        currentHealth = Mathf.Max(1, maxHealth);

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (robotRigidbody == null)
        {
            robotRigidbody = GetComponent<Rigidbody2D>();
        }

        if (startDisabled)
        {
            isDead = true;
            ApplyDisabledState();
        }
        else
        {
            ApplyAliveState();
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
        {
            return;
        }

        currentHealth -= damage;
        GameAudioManagerScript.Instance?.PlaySfxClip(damageClip);
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void DisableTemporarily(float seconds)
    {
        if (isDead || seconds <= 0f)
        {
            return;
        }

        if (disableRoutine != null)
        {
            StopCoroutine(disableRoutine);
        }

        disableRoutine = StartCoroutine(TemporaryDisableRoutine(seconds));
    }

    public void ReviveFullHealth()
    {
        if (disableRoutine != null)
        {
            StopCoroutine(disableRoutine);
            disableRoutine = null;
        }

        isDead = false;
        currentHealth = Mathf.Max(1, maxHealth);
        ApplyAliveState();
        SetControlledBehavioursEnabled(true);
    }

    private void Die()
    {
        isDead = true;
        disableRoutine = null;
        GameAudioManagerScript.Instance?.PlaySfxClip(disabledClip);
        ApplyDisabledState();
    }

    private IEnumerator TemporaryDisableRoutine(float seconds)
    {
        isDead = true;
        GameAudioManagerScript.Instance?.PlaySfxClip(disabledClip);
        ApplyDisabledState();
        yield return new WaitForSeconds(seconds);
        ReviveFullHealth();
    }

    private void ApplyDisabledState()
    {
        if (spriteRenderer != null && deadSprite != null)
        {
            spriteRenderer.sprite = deadSprite;
        }

        SetControlledBehavioursEnabled(false);

        if (robotRigidbody != null)
        {
            robotRigidbody.linearVelocity = Vector2.zero;
            robotRigidbody.bodyType = RigidbodyType2D.Dynamic;
            robotRigidbody.mass = Mathf.Max(0.01f, deadMass);
        }
    }

    private void ApplyAliveState()
    {
        if (spriteRenderer != null && aliveSprite != null)
        {
            spriteRenderer.sprite = aliveSprite;
        }

        if (robotRigidbody != null)
        {
            robotRigidbody.bodyType = RigidbodyType2D.Dynamic;
            robotRigidbody.mass = Mathf.Max(0.01f, aliveMass);
            robotRigidbody.freezeRotation = true;
        }
    }

    private void SetControlledBehavioursEnabled(bool enabled)
    {
        foreach (Behaviour behaviour in disableOnDeath)
        {
            if (behaviour != null)
            {
                behaviour.enabled = enabled;
            }
        }
    }
}
