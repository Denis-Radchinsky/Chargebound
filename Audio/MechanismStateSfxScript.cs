using System.Collections;
using UnityEngine;

public class MechanismStateSfxScript : MonoBehaviour
{
    [SerializeField] private MechanismBaseScript mechanism;
    [SerializeField] private AudioClip onClip;
    [SerializeField] private AudioClip offClip;
    [SerializeField] private bool skipInitialStateSound = true;

    private bool canPlayStateSounds;

    private void Awake()
    {
        if (mechanism == null)
        {
            mechanism = GetComponent<MechanismBaseScript>();
        }
    }

    private void OnEnable()
    {
        if (mechanism != null)
        {
            mechanism.StateChanged += OnStateChanged;
        }

        StartCoroutine(EnableStateSoundsNextFrameCoroutine());
    }

    private void OnDisable()
    {
        if (mechanism != null)
        {
            mechanism.StateChanged -= OnStateChanged;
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
