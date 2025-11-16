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
    public GameObject winPanel;      // assign Win panel (deactivated by default)
    public GameObject losePanel;     // assign Lose panel
    public TMP_Text remainingText;       // "Remaining: X"
    public Button restartButton;     // restart button inside lose or win
    public Button nextLevelButton;   // next level button inside win

    private void Start()
    {
        HideAll();

        if (restartButton != null)
            restartButton.onClick.AddListener(() => { LevelManager.Instance.RestartLevel(); });

        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(() => { LevelManager.Instance.NextLevel(); });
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
