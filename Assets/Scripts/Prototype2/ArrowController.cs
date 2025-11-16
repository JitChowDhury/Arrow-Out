using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ArrowVisual))]
public class ArrowController : MonoBehaviour
{
    // =============================================================
    // PUBLIC DATA USED BY ARROW MOVER
    // =============================================================
    [HideInInspector] public List<Vector2Int> cellPath;
    [HideInInspector] public Vector2Int headDir;

    [HideInInspector] public float cellSize;
    [HideInInspector] public int gridCols;
    [HideInInspector] public int gridRows;

    // =============================================================
    // INTERNAL
    // =============================================================
    private ArrowVisual visual;

    // Audio feedback
    public AudioSource audioSource;
    public AudioClip blockedClip;

    private Coroutine flashRoutine;
    private Coroutine shakeRoutine;

    void Awake()
    {
        visual = GetComponent<ArrowVisual>();
    }

    // =============================================================
    // CALLED BY BOARD GENERATOR – INITIALIZES GRID PATH
    // =============================================================
    public void InitializeCellPath(List<Vector2Int> path)
    {
        // Store the path
        cellPath = new List<Vector2Int>(path);

        // Register all cells in global registry
        ArrowRegistry.RegisterArrowCells(cellPath);

        // Compute the arrow head direction
        Vector2Int last = cellPath[cellPath.Count - 1];
        Vector2Int prev = cellPath[cellPath.Count - 2];
        headDir = last - prev;

        // Store board info
        gridCols = BoardGenerator.Instance.cols;
        gridRows = BoardGenerator.Instance.rows;
        cellSize = BoardGenerator.Instance.cellSize;

        // Add mover script automatically
        if (GetComponent<ArrowMover>() == null)
            gameObject.AddComponent<ArrowMover>();
    }

    // =============================================================
    // CLICK DETECTION (called by ArrowClickInput)
    // =============================================================
    public void OnClicked()
    {
        if (IsBlocked())
        {
            PlayBlockedFeedback();
        }
        else
        {
            // Begin movement for Part 3
            GetComponent<ArrowMover>().StartMoving();
        }
    }

    // =============================================================
    // BLOCK CHECK: IS THE NEXT CELL IN FRONT OF HEAD OCCUPIED?
    // =============================================================
    private bool IsBlocked()
    {
        Vector2Int head = GetHeadCell();
        Vector2Int next = head + headDir;
        return ArrowRegistry.IsCellOccupied(next);
    }

    public Vector2Int GetHeadCell()
    {
        return cellPath[cellPath.Count - 1];
    }

    // =============================================================
    // WORLD POSITION CONVERSION (USED BY MOVER)
    // =============================================================
    public List<Vector3> GetWorldPoints()
    {
        List<Vector3> points = new List<Vector3>();
        foreach (var c in cellPath)
            points.Add(BoardGenerator.Instance.GridToWorldPublic(c));

        return points;
    }

    // =============================================================
    // BLOCKED FEEDBACK: RED FLASH + SHAKE + SOUND
    // =============================================================
    private void PlayBlockedFeedback()
    {
        // Flash
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRed());

        // Shake
        if (shakeRoutine != null) StopCoroutine(shakeRoutine);
        shakeRoutine = StartCoroutine(Shake());

        // Audio
        if (audioSource != null && blockedClip != null)
            audioSource.PlayOneShot(blockedClip);
    }

    private IEnumerator FlashRed()
    {
        float duration = 0.15f;

        var shaft = visual.GetRenderer("Shaft");
        var left = visual.GetRenderer("HeadLeft");
        var right = visual.GetRenderer("HeadRight");

        Color normal = Color.black;
        Color flash = Color.red;

        shaft.startColor = shaft.endColor = flash;
        left.startColor = left.endColor = flash;
        right.startColor = right.endColor = flash;

        yield return new WaitForSeconds(duration);

        shaft.startColor = shaft.endColor = normal;
        left.startColor = left.endColor = normal;
        right.startColor = right.endColor = normal;
    }

    private IEnumerator Shake()
    {
        float amount = 0.05f;
        float time = 0.15f;

        Vector3 original = transform.localPosition;
        float t = 0f;

        while (t < time)
        {
            t += Time.deltaTime;
            transform.localPosition = original + (Vector3)(Random.insideUnitCircle * amount);
            yield return null;
        }

        transform.localPosition = original;
    }
}
