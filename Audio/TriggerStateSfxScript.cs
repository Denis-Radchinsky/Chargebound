using System.Collections;
using UnityEngine;

public class TriggerStateSfxScript : MonoBehaviour
{
    [SerializeField] private TriggerBaseScript trigger;
    [SerializeField] private AudioClip onClip;
    [SerializeField] private AudioClip offClip;
    [SerializeField] private bool skipInitialStateSound = true;

    private bool canPlayStateSounds;

    private void Awake()
    {
        if (trigger == null)
        {
            trigger = GetComponent<TriggerBaseScript>();
        }
    }

    private void OnEnable()
    {
        if (trigger != null)
        {
            trigger.StateChanged += OnStateChanged;
        }

        StartCoroutine(EnableStateSoundsNextFrameCoroutine());
    }

    private void OnDisable()
    {
        if (trigger != null)
        {
            trigger.StateChanged -= OnStateChanged;
        }

        canPlayStateSounds = false;
    }

    private IEnumerator EnableStateSoundsNextFrameCoroutine()
    {
        yield return null;
        canPlayStateSounds = true;
    }

    private void OnStateChanged(bool isOn)
    {
        if (skipInitialStateSound && !canPlayStateSounds)
        {
            return;
        }

        AudioClip clip = isOn ? onClip : offClip;
        GameAudioManagerScript.Instance?.PlaySfxClip(clip);
    }
}
