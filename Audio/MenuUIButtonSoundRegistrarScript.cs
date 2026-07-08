using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Подписывает все Button под Canvas на звук клика через GameAudioManagerScript (один компонент на Canvas).
/// </summary>
public class MenuUIButtonSoundRegistrarScript : MonoBehaviour
{
    private void Awake()
    {
        var buttons = GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            Button b = buttons[i];
            if (b != null)
            {
                b.onClick.AddListener(OnUiButtonClicked);
            }
        }
    }

    private static void OnUiButtonClicked()
    {
        if (GameAudioManagerScript.Instance != null)
            GameAudioManagerScript.Instance.PlayUiClickSound();
    }
}
