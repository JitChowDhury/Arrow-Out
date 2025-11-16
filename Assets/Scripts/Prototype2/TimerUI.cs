using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple countdown timer that updates a Text and calls LevelManager.OnTimerExpired when 0.
/// </summary>
public class TimerUI : MonoBehaviour
{
    public TMP_Text timerText;      // assign UI Text
    private float remaining = 0f;
    private bool running = false;

    public void StartTimer(float seconds)
    {
        remaining = seconds;
        running = true;
        UpdateText();
    }

    public void StopTimer()
    {
        running = false;
    }

    private void Update()
    {
        if (!running) return;

        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            remaining = 0f;
            running = false;
            UpdateText();
            LevelManager.Instance.OnTimerExpired();
        }
        else
        {
            UpdateText();
        }
    }

    private void UpdateText()
    {
        if (timerText != null)
        {
            TimeSpan t = TimeSpan.FromSeconds(Mathf.CeilToInt(remaining));
            timerText.text = t.Seconds.ToString("00");
        }
    }
}
