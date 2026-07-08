using UnityEngine;
using UnityEngine.UI;

public class PlayerChargeHudScript : MonoBehaviour
{
    [SerializeField] private PlayerChargeSystemScript playerChargeSystem;
    [SerializeField] private Image chargeStateImage;
    [SerializeField] private Sprite[] chargeStateSprites = new Sprite[4];

    private int lastDisplayedCharges = -1;

    private void Awake()
    {
        if (playerChargeSystem == null)
        {
            playerChargeSystem = FindAnyObjectByType<PlayerChargeSystemScript>();
        }

        if (chargeStateImage == null)
        {
            chargeStateImage = GetComponent<Image>();
        }
    }

    private void OnEnable()
    {
        lastDisplayedCharges = -1;
        RefreshChargeState();
    }

    private void Update()
    {
        RefreshChargeState();
    }

    private void RefreshChargeState()
    {
        if (playerChargeSystem == null || chargeStateImage == null || chargeStateSprites == null || chargeStateSprites.Length == 0)
        {
            return;
        }

        int currentCharges = playerChargeSystem.CurrentCharges;
        if (lastDisplayedCharges == currentCharges)
        {
            return;
        }

        lastDisplayedCharges = currentCharges;
        int spriteIndex = Mathf.Clamp(currentCharges - 1, 0, chargeStateSprites.Length - 1);
        chargeStateImage.sprite = chargeStateSprites[spriteIndex];
    }
}
