using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAbilityHudScript : MonoBehaviour
{
    private const int AbilityCount = 4;

    [SerializeField] private PlayerAbilityControllerScript abilityController;
    [SerializeField] private GameObject[] abilitySlotRoots = new GameObject[AbilityCount];

    private Image[] normalIcons;
    private Image[] selectedIcons;

    private void Awake()
    {
        if (abilityController == null)
        {
            abilityController = FindAnyObjectByType<PlayerAbilityControllerScript>();
        }

        EnsureRootsArray();
        CacheSlotImages();
    }

    private void OnEnable()
    {
        Subscribe();
        RefreshAllSlots();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        if (abilityController == null)
        {
            return;
        }

        abilityController.SelectedAbilityChanged -= OnSelectedAbilityChanged;
        abilityController.AbilityAvailabilityChanged -= OnAbilityAvailabilityChanged;
        abilityController.SelectedAbilityChanged += OnSelectedAbilityChanged;
        abilityController.AbilityAvailabilityChanged += OnAbilityAvailabilityChanged;
    }

    private void Unsubscribe()
    {
        if (abilityController == null)
        {
            return;
        }

        abilityController.SelectedAbilityChanged -= OnSelectedAbilityChanged;
        abilityController.AbilityAvailabilityChanged -= OnAbilityAvailabilityChanged;
    }

    private void OnSelectedAbilityChanged(int selectedAbilityNumber)
    {
        RefreshAllSlots();
    }

    private void OnAbilityAvailabilityChanged(int abilityNumber, bool isAvailable)
    {
        RefreshAllSlots();
    }

    private void RefreshAllSlots()
    {
        for (int abilityNumber = 1; abilityNumber <= AbilityCount; abilityNumber++)
        {
            RefreshSlot(abilityNumber);
        }
    }

    private void RefreshSlot(int abilityNumber)
    {
        int index = abilityNumber - 1;
        if (abilityController == null)
        {
            return;
        }

        GameObject root = abilitySlotRoots[index];
        if (root == null)
        {
            return;
        }

        Image normal = normalIcons != null ? normalIcons[index] : null;
        Image selected = selectedIcons != null ? selectedIcons[index] : null;
        if (normal == null || selected == null)
        {
            return;
        }

        bool isAvailable = abilityController.IsAbilityAvailable(abilityNumber);
        if (!isAvailable)
        {
            root.SetActive(false);
            return;
        }

        root.SetActive(true);
        bool isSelected = abilityNumber == abilityController.SelectedAbilityNumber;
        normal.gameObject.SetActive(!isSelected);
        selected.gameObject.SetActive(isSelected);
    }

    private void CacheSlotImages()
    {
        normalIcons = new Image[AbilityCount];
        selectedIcons = new Image[AbilityCount];
        for (int i = 0; i < AbilityCount; i++)
        {
            GameObject root = abilitySlotRoots[i];
            if (root == null)
            {
                continue;
            }

            Transform t = root.transform;
            if (t.childCount < 2)
            {
                Debug.LogWarning(
                    $"PlayerAbilityHudScript: у '{root.name}' должно быть 2 дочерних объекта с Image: сначала обычная иконка, затем выделенная.",
                    this);
                continue;
            }

            Image normal = t.GetChild(0).GetComponent<Image>();
            Image selected = t.GetChild(1).GetComponent<Image>();
            if (normal == null || selected == null)
            {
                Debug.LogWarning(
                    $"PlayerAbilityHudScript: у '{root.name}' у первых двух дочерних объектов должны быть компоненты Image.",
                    this);
                continue;
            }

            normalIcons[i] = normal;
            selectedIcons[i] = selected;
        }
    }

    private void EnsureRootsArray()
    {
        if (abilitySlotRoots == null || abilitySlotRoots.Length != AbilityCount)
        {
            Array.Resize(ref abilitySlotRoots, AbilityCount);
        }
    }

    private void OnValidate()
    {
        EnsureRootsArray();
    }
}
