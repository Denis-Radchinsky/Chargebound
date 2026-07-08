using UnityEngine;

public class AbilityPickupScript : MonoBehaviour, IInteractable
{
    [SerializeField, Range(1, 4)] private int abilityNumberToUnlock = 3;
    [SerializeField] private bool selectAbilityAfterPickup = true;

    public bool CanInteract(PlayerInteractionScript player)
    {
        return player != null && player.GetComponent<PlayerAbilityControllerScript>() != null;
    }

    public void Interact(PlayerInteractionScript player)
    {
        if (player == null)
        {
            return;
        }

        PlayerAbilityControllerScript abilityController =
            player.GetComponent<PlayerAbilityControllerScript>();
        if (abilityController == null)
        {
            return;
        }

        abilityController.SetAbilityAvailable(abilityNumberToUnlock, true);

        if (selectAbilityAfterPickup)
        {
            abilityController.SelectAbility(abilityNumberToUnlock);
        }

        Destroy(gameObject);
    }
}
