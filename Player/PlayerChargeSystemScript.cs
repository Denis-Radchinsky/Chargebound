using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerChargeSystemScript : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxCharges = 4;
    [SerializeField] private int currentCharges = 4;

    [Header("Audio")]
    [SerializeField] private AudioClip damageClip;

    public int MaxCharges => maxCharges;
    public int CurrentCharges => currentCharges;
    public bool HasCharges => currentCharges > 0;

    private void Awake()
    {
        maxCharges = Mathf.Max(1, maxCharges);
        currentCharges = Mathf.Clamp(currentCharges, 0, maxCharges);
    }

    public bool CanSpendCharges(int amount)
    {
        return amount > 0 && currentCharges > amount;
    }

    public bool SpendCharges(int amount)
    {
        if (!CanSpendCharges(amount))
        {
            return false;
        }

        currentCharges -= amount;
        ReloadLevelIfEmpty();
        return true;
    }

    public void RestoreCharges(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        currentCharges = Mathf.Min(currentCharges + amount, maxCharges);
    }

    public void RestoreAllCharges()
    {
        currentCharges = maxCharges;
    }

    public void SetCharges(int amount)
    {
        currentCharges = Mathf.Clamp(amount, 0, maxCharges);
        ReloadLevelIfEmpty();
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        GameAudioManagerScript.Instance?.PlaySfxClip(damageClip);
        SetCharges(currentCharges - damage);
    }

    private void ReloadLevelIfEmpty()
    {
        if (currentCharges > 0)
        {
            return;
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
