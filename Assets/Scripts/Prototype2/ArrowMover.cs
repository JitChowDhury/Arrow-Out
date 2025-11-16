using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowMover : MonoBehaviour
{
    private ArrowController controller;
    private ArrowVisual visual;

    private bool isMoving = false;

    private float moveDuration = 0.12f;
    private float fadeDuration = 0.25f;

    void Awake()
    {
        controller = GetComponent<ArrowController>();
        visual = GetComponent<ArrowVisual>();
    }

    public void StartMoving()
    {
        if (!isMoving)
            StartCoroutine(MoveSnake());
    }

    private IEnumerator MoveSnake()
    {
        isMoving = true;

        List<Vector2Int> cells = controller.cellPath;
        Vector2Int dir = controller.headDir;

        while (IsInsideGrid(cells[cells.Count - 1]))
        {
            // 1. SHIFT GRID CELLS
            Vector2Int oldTail = cells[0];
            ArrowRegistry.UnregisterArrowCells(new List<Vector2Int>() { oldTail });

            for (int i = 0; i < cells.Count - 1; i++)
                cells[i] = cells[i + 1];

            cells[cells.Count - 1] += dir;
            Vector2Int newHead = cells[cells.Count - 1];

            ArrowRegistry.RegisterArrowCells(new List<Vector2Int>() { newHead });

            // 2. COMPUTE TARGET WORLD POSITIONS
            Vector3[] target = new Vector3[cells.Count];
            for (int i = 0; i < cells.Count; i++)
                target[i] = BoardGenerator.Instance.GridToWorldPublic(cells[i]);

            // 3. GET CURRENT SHAFT POSITIONS
            Vector3[] current = visual.GetShaftWorldPositions();

            if (current.Length != target.Length)
            {
                // FORCE MATCHING LENGTH
                current = new Vector3[target.Length];
                for (int i = 0; i < current.Length; i++)
                    current[i] = target[i];

                visual.SetShaftPositions(current);
            }

            // 4. LERP MOTION
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / moveDuration;
                float tt = Mathf.Clamp01(t);

                Vector3[] frame = new Vector3[target.Length];
                for (int i = 0; i < target.Length; i++)
                    frame[i] = Vector3.Lerp(current[i], target[i], tt);

                visual.SetShaftPositions(frame);

                yield return null;
            }

            yield return null;
        }

        yield return StartCoroutine(FadeAndDestroy());
        isMoving = false;
    }


    private bool IsInsideGrid(Vector2Int c)
    {
        return c.x >= 0 && c.x < controller.gridCols && c.y >= 0 && c.y < controller.gridRows;
    }

    private IEnumerator FadeAndDestroy()
    {
        float t = 0f;
        var renderers = visual.GetAllRenderers();

        List<Color> startColors = new List<Color>();
        foreach (var lr in renderers)
        {
            startColors.Add(lr.startColor);
        }

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Clamp01(1f - (t / fadeDuration));
            for (int i = 0; i < renderers.Count; i++)
            {
                var lr = renderers[i];
                Color sc = startColors[i];
                sc.a = a;
                lr.startColor = sc;
                lr.endColor = sc;
            }
            yield return null;
        }

        // Unregister any remaining cells for this arrow
        ArrowRegistry.UnregisterArrowCells(new System.Collections.Generic.List<Vector2Int>(controller.cellPath));

        // Tell LevelManager one arrow cleared
        if (LevelManager.Instance != null)
            LevelManager.Instance.OnArrowCleared();

        Destroy(gameObject);
    }

}
