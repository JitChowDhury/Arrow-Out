using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

/// <summary>
/// Manages Win/Lose panels and simple remaining counter.
/// Assign panels and buttons via inspector.
/// </summary>
public class UIController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject winPanel;
    public GameObject losePanel;
    public TMP_Text remainingText;
    public Button restartButton;
    public Button nextLevelButton;

    private void Start()
    {
        HideAll();

        if (restartButton != null)
            restartButton.onClick.AddListener(() =>
            {
                SoundManager.Instance.Play(SoundManager.Instance.clickButton);
                LevelManager.Instance.RestartLevel();
            });

        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(() =>
            {
                SoundManager.Instance.Play(SoundManager.Instance.clickButton);
                LevelManager.Instance.NextLevel();
            });
    }

    public void HideAll()
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    public void ShowWin(Action onComplete = null)
    {
        if (winPanel != null) winPanel.SetActive(true);
        if (losePanel != null) losePanel.SetActive(false);
        onComplete?.Invoke();
    }

    public void ShowLose()
    {
        if (losePanel != null) losePanel.SetActive(true);
        if (winPanel != null) winPanel.SetActive(false);
    }

    public void SetRemaining(int value)
    {
        if (remainingText != null)
            remainingText.text = $"Remaining: {value}";
    }
}
