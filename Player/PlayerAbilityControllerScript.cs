using System;
using UnityEngine;
using UnityEngine.InputSystem;

public interface IPlayerAbility
{
    int ChargeCost { get; }
    bool CanUseAbility();
    void UseAbility();
}

public class PlayerAbilityControllerScript : MonoBehaviour
{
    private const int AbilityCount = 4;

    [Header("Ability slots")]
    [SerializeField] private MonoBehaviour[] abilityScripts = new MonoBehaviour[AbilityCount];
    [SerializeField] private bool[] abilityAvailable = { false, false, false, false };

    [Header("State")]
    [SerializeField, Range(1, AbilityCount)] private int selectedAbilityNumber = 1;
    [SerializeField] private PlayerChargeSystemScript chargeSystem;
    [SerializeField] private PlayerNotificationHudScript notificationHud;

    public event Action<int> SelectedAbilityChanged;
    public event Action<int, bool> AbilityAvailabilityChanged;

    public int SelectedAbilityNumber => selectedAbilityNumber;

    private void Awake()
    {
        EnsureSlotArrays();

        if (chargeSystem == null)
        {
            chargeSystem = GetComponent<PlayerChargeSystemScript>();
        }

        if (notificationHud == null)
        {
            notificationHud = FindAnyObjectByType<PlayerNotificationHudScript>();
        }

        selectedAbilityNumber = Mathf.Clamp(selectedAbilityNumber, 1, AbilityCount);
        if (!IsAbilityAvailable(selectedAbilityNumber))
        {
            selectedAbilityNumber = GetFirstAvailableAbilityNumber();
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
        {
            SelectAbility(1);
        }
        else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame)
        {
            SelectAbility(2);
        }
        else if (keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame)
        {
            SelectAbility(3);
        }
        else if (keyboard.digit4Key.wasPressedThisFrame || keyboard.numpad4Key.wasPressedThisFrame)
        {
            SelectAbility(4);
        }

        if (keyboard.zKey.wasPressedThisFrame)
        {
            TryUseSelectedAbility();
        }
    }

    public void SelectAbility(int abilityNumber)
    {
        int clampedAbilityNumber = Mathf.Clamp(abilityNumber, 1, AbilityCount);
        if (!IsAbilityAvailable(clampedAbilityNumber))
        {
            return;
        }

        if (selectedAbilityNumber == clampedAbilityNumber)
        {
            return;
        }

        selectedAbilityNumber = clampedAbilityNumber;
        SelectedAbilityChanged?.Invoke(selectedAbilityNumber);
    }

    public bool TryUseSelectedAbility()
    {
        int index = selectedAbilityNumber - 1;
        if (!IsAbilityAvailable(selectedAbilityNumber))
        {
            return false;
        }

        IPlayerAbility ability = GetAbility(index);
        if (ability == null)
        {
            return false;
        }

        int chargeCost = Mathf.Max(0, ability.ChargeCost);
        if (chargeCost > 0 && (chargeSystem == null || !chargeSystem.CanSpendCharges(chargeCost)))
        {
            notificationHud?.ShowInsufficientCharges();
            return false;
        }

        if (!ability.CanUseAbility())
        {
            return false;
        }

        ability.UseAbility();

        if (chargeCost > 0)
        {
            chargeSystem.SpendCharges(chargeCost);
        }

        return true;
    }

    public bool IsAbilityAvailable(int abilityNumber)
    {
        if (abilityNumber < 1 || abilityNumber > AbilityCount)
        {
            return false;
        }

        EnsureSlotArrays();
        return abilityAvailable[abilityNumber - 1];
    }

    public void SetAbilityAvailable(int abilityNumber, bool isAvailable)
    {
        if (abilityNumber < 1 || abilityNumber > AbilityCount)
        {
            return;
        }

        EnsureSlotArrays();
        int index = abilityNumber - 1;
        if (abilityAvailable[index] == isAvailable)
        {
            return;
        }

        abilityAvailable[index] = isAvailable;
        AbilityAvailabilityChanged?.Invoke(abilityNumber, isAvailable);

        if (!isAvailable && selectedAbilityNumber == abilityNumber)
        {
            int previous = selectedAbilityNumber;
            selectedAbilityNumber = GetFirstAvailableAbilityNumber();
            if (selectedAbilityNumber != previous)
            {
                SelectedAbilityChanged?.Invoke(selectedAbilityNumber);
            }
        }
    }

    public int GetAbilityChargeCost(int abilityNumber)
    {
        if (abilityNumber < 1 || abilityNumber > AbilityCount)
        {
            return 0;
        }

        IPlayerAbility ability = GetAbility(abilityNumber - 1);
        return ability == null ? 0 : Mathf.Max(0, ability.ChargeCost);
    }

    private IPlayerAbility GetAbility(int index)
    {
        EnsureSlotArrays();
        if (index < 0 || index >= abilityScripts.Length)
        {
            return null;
        }

        return abilityScripts[index] as IPlayerAbility;
    }

    private void EnsureSlotArrays()
    {
        if (abilityScripts == null || abilityScripts.Length != AbilityCount)
        {
            Array.Resize(ref abilityScripts, AbilityCount);
        }

        if (abilityAvailable == null || abilityAvailable.Length != AbilityCount)
        {
            bool[] resizedAvailability = new bool[AbilityCount];
            if (abilityAvailable != null)
            {
                Array.Copy(abilityAvailable, resizedAvailability, Mathf.Min(abilityAvailable.Length, AbilityCount));
            }

            abilityAvailable = resizedAvailability;
        }
    }

    private int GetFirstAvailableAbilityNumber()
    {
        EnsureSlotArrays();
        for (int i = 0; i < AbilityCount; i++)
        {
            if (abilityAvailable[i])
            {
                return i + 1;
            }
        }

        return 1;
    }

    private void OnValidate()
    {
        EnsureSlotArrays();
        selectedAbilityNumber = Mathf.Clamp(selectedAbilityNumber, 1, AbilityCount);
        if (!IsAbilityAvailable(selectedAbilityNumber))
        {
            selectedAbilityNumber = GetFirstAvailableAbilityNumber();
        }
    }
}
