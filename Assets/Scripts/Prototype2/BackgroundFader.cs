using UnityEngine;

/// <summary>
/// Simple camera background color fader. FadeToColorForLevel uses a small palette.
/// Attach to Main Camera.
/// </summary>
public class BackgroundFader : MonoBehaviour
{
    public float fadeDuration = 0.6f;
    private Camera cam;
    private Coroutine fadeRoutine;

    private Color[] palette = new Color[]
    {
        new Color(0.98f, 0.98f, 1f), // level 1 - very light
        new Color(0.94f, 0.97f, 1f),
        new Color(0.93f, 0.97f, 0.94f),
        new Color(0.98f, 0.94f, 0.98f),
        new Color(0.96f, 0.96f, 0.9f)
    };

    private void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;
    }

    public void FadeToColorForLevel(int level)
    {
        Color target = palette[(level - 1) % palette.Length];
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(Fade(cam.backgroundColor, target));
    }

    private System.Collections.IEnumerator Fade(Color from, Color to)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime / fadeDuration;
            cam.backgroundColor = Color.Lerp(from, to, t);
            yield return null;
        }
        cam.backgroundColor = to;
    }
}
