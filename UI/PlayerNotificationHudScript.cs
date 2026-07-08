using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNotificationHudScript : MonoBehaviour
{
    [SerializeField] private Text messageText;

    [Header("Длительность показа (мигание в течение всего времени)")]
    [SerializeField] private float insufficientChargesDurationSeconds = 1f;
    [SerializeField] private float pulsarMessageDurationSeconds = 2f;

    [Header("Мигание")]
    [SerializeField] private float blinkIntervalSeconds = 0.12f;
    [SerializeField] private float blinkDimAlpha = 0.35f;

    [Header("Цвета")]
    [SerializeField] private Color insufficientChargesColor = Color.red;
    [SerializeField] private Color pulsarMessageColor = Color.white;

    private Coroutine activeRoutine;

    private void Awake()
    {
        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }
    }

    public void ShowInsufficientCharges()
    {
        StopActiveRoutine();
        if (messageText == null)
        {
            return;
        }

        activeRoutine = StartCoroutine(
            BlinkingMessageRoutine("Нет зарядов!", insufficientChargesDurationSeconds, insufficientChargesColor));
    }

    public void ShowPulsarSystemOffline(string text = null)
    {
        StopActiveRoutine();
        if (messageText == null)
        {
            return;
        }

        string line = string.IsNullOrEmpty(text) ? "Сбой системы" : text;
        activeRoutine =
            StartCoroutine(BlinkingMessageRoutine(line, pulsarMessageDurationSeconds, pulsarMessageColor));
    }

    private void StopActiveRoutine()
    {
        if (activeRoutine != null)
        {
            StopCoroutine(activeRoutine);
            activeRoutine = null;
        }

        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }
    }

    private IEnumerator BlinkingMessageRoutine(string line, float durationSeconds, Color baseColor)
    {
        messageText.gameObject.SetActive(true);
        float end = Time.unscaledTime + Mathf.Max(0.01f, durationSeconds);
        bool bright = true;

        while (Time.unscaledTime < end)
        {
            Color c = baseColor;
            c.a = bright ? 1f : blinkDimAlpha;
            messageText.color = c;
            messageText.text = line;
            bright = !bright;
            yield return new WaitForSecondsRealtime(blinkIntervalSeconds);
        }

        messageText.gameObject.SetActive(false);
        activeRoutine = null;
    }
}
