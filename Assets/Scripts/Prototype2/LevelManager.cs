using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("References")]
    public BoardGenerator board;
    public TimerUI timerUI;
    public UIController uiController;

    [Header("Level Settings")]
    public int startCols = 5;
    public int startRows = 5;
    public float startCellSize = 1f;
    public int currentLevel = 1;

    private int totalArrows = 0;
    private int arrowsCleared = 0;
    private bool levelActive = false;
    [Header("Grid System")]
    public GridLinesRuntime gridLines;
    public DottedOverlayRuntime dotted;
    public GridToggle gridToggle;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;
    }

    private void Start()
    {
        if (board == null) Debug.LogError("LevelManager: Board not assigned.");
        if (timerUI == null) Debug.LogError("LevelManager: TimerUI not assigned.");
        if (uiController == null) Debug.LogError("LevelManager: UIController not assigned.");

        StartLevel(currentLevel);
    }

    public void StartLevel(int level)
    {
        currentLevel = level;

        board.cols = startCols + (currentLevel - 1);
        board.rows = startRows + (currentLevel - 1);
        board.cellSize = startCellSize;

        ClearBoard();
        ArrowRegistry.ClearAll();

        board.GenerateBoard();

        StartCoroutine(BuildVisualsAndCount());

        arrowsCleared = 0;
        levelActive = true;

        timerUI.StartTimer(30f);
        uiController.HideAll();
    }

    private IEnumerator BuildVisualsAndCount()
    {

        yield return null;
        yield return null;

        gridLines.BuildGrid();
        dotted.BuildDots();
        gridToggle.Apply();

        CountArrows();
    }


    private void CountArrows()
    {
        var all = FindObjectsByType<ArrowController>(FindObjectsSortMode.None);

        totalArrows = all.Length;
        arrowsCleared = 0;

        uiController.SetRemaining(totalArrows);
    }




    public void OnArrowCleared()
    {
        arrowsCleared++;

        int remaining = Mathf.Max(0, totalArrows - arrowsCleared);
        uiController.SetRemaining(remaining);

        if (remaining <= 0 && levelActive)
            OnLevelWon();
    }



    private void OnLevelWon()
    {
        levelActive = false;
        timerUI.StopTimer();
        SoundManager.Instance.Play(SoundManager.Instance.winSound);

        uiController.ShowWin(() =>
        {
        });
    }
    private System.Collections.IEnumerator DelayedBuildGridAndDots()
    {

        yield return null;

        if (gridLines == null) Debug.LogError("LevelManager: gridLines reference not set.");
        if (dotted == null) Debug.LogError("LevelManager: dotted reference not set.");
        if (gridToggle == null) Debug.LogError("LevelManager: gridToggle reference not set.");

        // Rebuild
        gridLines.BuildGrid();
        dotted.BuildDots();


        gridToggle.Apply();

        Debug.Log($"LevelManager: Built grid & dots for level {currentLevel} (cols={board.cols}, rows={board.rows})");
    }

    public void OnLevelLost()
    {
        levelActive = false;
        timerUI.StopTimer();
        SoundManager.Instance.Play(SoundManager.Instance.loseSound);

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

        for (int i = board.transform.childCount - 1; i >= 0; i--)
        {
            var child = board.transform.GetChild(i);
            Destroy(child.gameObject);
        }


        ArrowRegistry.ClearAll();

    }

    private void ArrowRegistryInternalClear()
    {

        System.Type t = typeof(ArrowRegistry);
        var fi = t.GetField("occupiedCells", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        if (fi != null)
        {
            var hs = fi.GetValue(null) as System.Collections.ICollection;
            if (hs != null)
            {
                fi.SetValue(null, Activator.CreateInstance(fi.FieldType));
            }
        }
    }

    public void OnTimerExpired()
    {
        if (!levelActive) return;

        int remaining = Mathf.Max(0, totalArrows - arrowsCleared);
        if (remaining <= 0) OnLevelWon();
        else OnLevelLost();
    }
}
