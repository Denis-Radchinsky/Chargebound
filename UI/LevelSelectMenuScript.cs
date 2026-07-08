using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectMenuScript : MonoBehaviour
{
    [SerializeField] private Button[] levelButtons = new Button[SaveServiceScript.TotalLevels];
    [SerializeField] private GameObject allLevelsCompletedMessage;
    [SerializeField] private Button resetProgressButton;
    [SerializeField] private string levelScenePrefix = "Level_";

    private void Awake()
    {
        EnsureButtonsArray();
        RegisterLevelButtons();

        if (resetProgressButton != null)
        {
            resetProgressButton.onClick.AddListener(ResetProgress);
        }
    }

    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        EnsureButtonsArray();
        for (int i = 0; i < levelButtons.Length; i++)
        {
            Button button = levelButtons[i];
            if (button != null)
            {
                button.interactable = SaveServiceScript.IsLevelUnlocked(i + 1);
            }
        }

        if (allLevelsCompletedMessage != null)
        {
            allLevelsCompletedMessage.SetActive(SaveServiceScript.AreAllLevelsCompleted);
        }
    }

    public void ResetProgress()
    {
        SaveServiceScript.ResetLevelProgress();
        Refresh();
    }

    public void LoadLevel(int levelNumber)
    {
        if (!SaveServiceScript.IsLevelUnlocked(levelNumber))
        {
            return;
        }

        SceneManager.LoadScene(levelScenePrefix + levelNumber);
    }

    private void RegisterLevelButtons()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            Button button = levelButtons[i];
            if (button == null)
            {
                continue;
            }

            int levelNumber = i + 1;
            button.onClick.AddListener(() => LoadLevel(levelNumber));
        }
    }

    private void EnsureButtonsArray()
    {
        if (levelButtons == null || levelButtons.Length != SaveServiceScript.TotalLevels)
        {
            System.Array.Resize(ref levelButtons, SaveServiceScript.TotalLevels);
        }
    }

    private void OnValidate()
    {
        EnsureButtonsArray();
    }
}
