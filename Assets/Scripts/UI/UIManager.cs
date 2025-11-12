using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Grid Toggle")]
    public GameObject gridOverlay;
    public GameObject dottedBackground;
    private bool gridVisible = true;

    [Header("Transitions")]
    public CanvasGroup fadeCanvas;
    public float fadeDuration = 0.6f;

    [Header("Panels")]
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip clickSound;
    public AudioClip winSound;
    public AudioClip loseSound;

    [Header("Camera Effects")]
    public Camera mainCamera;
    public Color[] levelColors;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {

        if (fadeCanvas != null)
        {
            fadeCanvas.alpha = 1;
            fadeCanvas.gameObject.SetActive(true);
            StartCoroutine(FadeIn());
        }


        if (winPanel) winPanel.SetActive(false);
        if (losePanel) losePanel.SetActive(false);

        // Default grid view
        if (gridOverlay) gridOverlay.SetActive(true);
        if (dottedBackground) dottedBackground.SetActive(false);
    }

    public void ToggleGrid()
    {
        gridVisible = !gridVisible;

        if (gridOverlay) gridOverlay.SetActive(gridVisible);
        if (dottedBackground) dottedBackground.SetActive(!gridVisible);

        PlayClick();
        Debug.Log($"Grid toggled: {(gridVisible ? "Lines" : "Dots")}");
    }


    public IEnumerator FadeIn()
    {
        fadeCanvas.gameObject.SetActive(true);
        fadeCanvas.alpha = 1;
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(1, 0, t / fadeDuration);
            yield return null;
        }
        fadeCanvas.alpha = 0;
        fadeCanvas.gameObject.SetActive(false);
    }

    public IEnumerator FadeOut(System.Action onComplete)
    {
        fadeCanvas.gameObject.SetActive(true);
        fadeCanvas.alpha = 0;
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
            yield return null;
        }
        fadeCanvas.alpha = 1;
        onComplete?.Invoke();
    }

    public IEnumerator ShowPanelSmooth(GameObject panel, bool isWin)
    {
        if (panel == null) yield break;


        if (fadeCanvas) fadeCanvas.gameObject.SetActive(false);

        panel.SetActive(true);


        CanvasGroup cg = panel.GetComponent<CanvasGroup>() ?? panel.AddComponent<CanvasGroup>();
        cg.alpha = 0;
        cg.interactable = false;
        cg.blocksRaycasts = false;


        panel.transform.localScale = Vector3.one * 0.8f;


        PlaySound(isWin ? winSound : loseSound);


        float duration = 0.4f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / duration);

            // Use smooth step for better easing
            float eased = Mathf.SmoothStep(0f, 1f, t);

            cg.alpha = eased;
            panel.transform.localScale = Vector3.Lerp(Vector3.one * 0.8f, Vector3.one, eased);

            yield return null;
        }


        cg.alpha = 1f;
        cg.interactable = true;
        cg.blocksRaycasts = true;
        panel.transform.localScale = Vector3.one;
    }

    public void PlayClick() => PlaySound(clickSound);
    public void PlayWin() => PlaySound(winSound);
    public void PlayLose() => PlaySound(loseSound);

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }

    public IEnumerator SmoothBackgroundColor(int levelIndex)
    {
        if (mainCamera == null || levelColors == null || levelColors.Length == 0)
            yield break;

        Color start = mainCamera.backgroundColor;
        Color target = levelColors[levelIndex % levelColors.Length];

        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime;
            mainCamera.backgroundColor = Color.Lerp(start, target, t);
            yield return null;
        }
    }
}
