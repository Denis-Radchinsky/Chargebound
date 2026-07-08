using UnityEngine;
using System;

public interface IMechanism
{
    bool IsOn { get; }
    void SetState(bool isOn);
}

public class MechanismBaseScript : MonoBehaviour, IMechanism
{
    [SerializeField] private bool startOn;

    public bool IsOn { get; private set; }
    public event Action<bool> StateChanged;

    private bool stateApplied;

    private void Awake()
    {
        SetState(startOn);
    }

    public void SetState(bool isOn)
    {
        if (stateApplied && IsOn == isOn)
        {
            return;
        }

        IsOn = isOn;
        stateApplied = true;
        StateChanged?.Invoke(IsOn);
    }
}

