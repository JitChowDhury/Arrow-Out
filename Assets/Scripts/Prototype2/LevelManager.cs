using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// Controls level generation, arrow counting, win/lose flow and scene-level UI interactions.
/// Single-scene flow: regenerates the Board (BoardGenerator) for each level.
/// </summary>
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("References")]
    public BoardGenerator board;          // assign the Board GameObject (BoardGenerator component)
    public TimerUI timerUI;               // assign TimerUI component
    public UIController uiController;     // UI controller (win/lose panels)

    [Header("Level Settings")]
    public int startCols = 5;
    public int startRows = 5;
    public float startCellSize = 1f;
    public int currentLevel = 1;

    // runtime counts
    private int totalArrows = 0;
    private int arrowsCleared = 0;
    private bool levelActive = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;
    }

    private void Start()
    {
        // optional safety: verify references
        if (board == null) Debug.LogError("LevelManager: Board not assigned.");
        if (timerUI == null) Debug.LogError("LevelManager: TimerUI not assigned.");
        if (uiController == null) Debug.LogError("LevelManager: UIController not assigned.");

        StartLevel(currentLevel);
    }

    /// <summary>
    /// Starts a new level (regenerates board).
    /// </summary>
    public void StartLevel(int level)
    {
        currentLevel = level;
        // You can tune difficulty scaling here
        board.cols = startCols + (currentLevel - 1);   // increase grid size with level
        board.rows = startRows + (currentLevel - 1);
        board.cellSize = startCellSize;

        // Clear previous board children & registry
        ClearBoard();

        // Generate new board
        board.GenerateBoard();

        // Count arrows in scene
        CountArrows();

        // Reset counters
        arrowsCleared = 0;
        levelActive = true;

        // Start timer (30s default). You can make this vary with level
        timerUI.StartTimer(30f);

        // Ensure UI panels hidden
        uiController.HideAll();

        // Optional: background fade to level color
        var fader = Camera.main.GetComponent<BackgroundFader>();
        if (fader != null) fader.FadeToColorForLevel(currentLevel);
    }

    private void CountArrows()
    {
        var all = FindObjectsByType<ArrowController>(FindObjectsSortMode.None);
        totalArrows = all.Length;
        if (totalArrows == 0)
        {
            // no arrows - immediate win
            OnLevelWon();
        }
        else
        {
            uiController.SetRemaining(totalArrows - arrowsCleared);
        }
    }

    /// <summary>
    /// Called by ArrowMover when an arrow finishes (completely cleared).
    /// </summary>
    public void OnArrowCleared()
    {
        arrowsCleared++;
        int remaining = Mathf.Max(0, totalArrows - arrowsCleared);
        uiController.SetRemaining(remaining);

        if (remaining <= 0 && levelActive)
        {
            OnLevelWon();
        }
    }

    private void OnLevelWon()
    {
        levelActive = false;
        timerUI.StopTimer();
        uiController.ShowWin(() =>
        {
            // Next level button callback uses this to advance
        });
    }

    public void OnLevelLost()
    {
        levelActive = false;
        timerUI.StopTimer();
        uiController.ShowLose();
    }

    public void RestartLevel()
    {
        StartLevel(currentLevel);
    }

    public void NextLevel()
    {
        StartLevel(currentLevel + 1);
    }

    private void ClearBoard()
    {
        // Unregister everything
        // ArrowRegistry is static; we will attempt to clear it if method exists
        // If you added Unregister for all cells, call it. We'll just recreate a fresh registry by reflection:
        // Simpler: destroy all child arrow GameObjects under the board GameObject
        for (int i = board.transform.childCount - 1; i >= 0; i--)
        {
            var child = board.transform.GetChild(i);
            Destroy(child.gameObject);
        }

        // Reset ArrowRegistry occupied cells by recreating it:
        // If ArrowRegistry had UnregisterAll, call it; otherwise, recompile with this helper:
        // ArrowRegistryInternalClear();
        ArrowRegistry.ClearAll();

    }

    private void ArrowRegistryInternalClear()
    {
        // Attempt to clear internal set using reflection (safe)
        // This is defensive — ArrowRegistry provides only methods Add/Remove; if you implement UnregisterAll, prefer to call it instead.
        System.Type t = typeof(ArrowRegistry);
        var fi = t.GetField("occupiedCells", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        if (fi != null)
        {
            var hs = fi.GetValue(null) as System.Collections.ICollection;
            if (hs != null)
            {
                // if it's a HashSet<Vector2Int>
                fi.SetValue(null, Activator.CreateInstance(fi.FieldType));
            }
        }
    }

    /// <summary>
    /// Called by TimerUI when timer reaches zero.
    /// </summary>
    public void OnTimerExpired()
    {
        if (!levelActive) return;

        // If all arrows cleared already, treat as win; else lose
        int remaining = Mathf.Max(0, totalArrows - arrowsCleared);
        if (remaining <= 0) OnLevelWon();
        else OnLevelLost();
    }
}
