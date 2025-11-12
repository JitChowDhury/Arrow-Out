using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private LevelDatabase levelDatabase;

    [Header("Settings")]
    [SerializeField] private float levelTime = 30f;

    private static int currentLevelIndex = 0;
    private float timer;
    private int totalArrows;
    private int arrowsCleared;
    private bool gameEnded = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {

        winPanel.SetActive(false);
        losePanel.SetActive(false);
        SetupLevel();
    }

    void Update()
    {
        if (gameEnded) return;

        timer -= Time.deltaTime;
        if (timerText)
            timerText.text = Mathf.CeilToInt(timer).ToString();

        if (timer <= 0)
            EndGame(false);
    }

    void SetupLevel()
    {
        if (levelDatabase == null || levelDatabase.levels.Length == 0)
        {
            Debug.LogError("No Level Database assigned!");
            return;
        }


        gridManager.ClearAll();
        gridManager.InitGrid();

        LevelData level = levelDatabase.levels[currentLevelIndex];
        timer = level.timeLimit;
        totalArrows = level.arrows.Length;
        arrowsCleared = 0;
        gameEnded = false;

        foreach (var arrow in level.arrows)
        {
            gridManager.PlaceArrow(arrow.x, arrow.y, arrow.direction);
        }

        if (levelText)
            levelText.text = $"{level.levelName}";


        if (UIManager.Instance != null)
            StartCoroutine(UIManager.Instance.SmoothBackgroundColor(currentLevelIndex));
    }

    public void OnArrowCleared()
    {
        arrowsCleared++;
        if (arrowsCleared >= totalArrows)
            EndGame(true);
    }

    void EndGame(bool won)
    {
        gameEnded = true;
        UIManager.Instance.PlayClick();


        DemoAdSimulator adSim = FindFirstObjectByType<DemoAdSimulator>();
        if (adSim != null)
        {
            adSim.PlayFakeAd(() =>
            {

                if (won)
                    StartCoroutine(UIManager.Instance.ShowPanelSmooth(winPanel, true));
                else
                    StartCoroutine(UIManager.Instance.ShowPanelSmooth(losePanel, false));
            });
        }

    }



    public void RetryLevel()
    {
        StartCoroutine(UIManager.Instance.FadeOut(() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }));
    }

    public void NextLevel()
    {
        currentLevelIndex++;
        if (currentLevelIndex >= levelDatabase.levels.Length)
        {
            Debug.Log("All levels complete! Restarting");
            currentLevelIndex = 0;
        }

        StartCoroutine(UIManager.Instance.FadeOut(() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }));
    }
}
