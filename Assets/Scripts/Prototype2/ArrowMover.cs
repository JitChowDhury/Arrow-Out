using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowMover : MonoBehaviour
{
    ArrowController c;
    ArrowVisual v;

    bool moving = false;

    float moveDuration = 0.12f;
    float fadeDuration = 0.25f;

    void Awake()
    {
        c = GetComponent<ArrowController>();
        v = GetComponent<ArrowVisual>();
    }

    bool InGrid(Vector2Int p)
    {
        return p.x >= 0 && p.x < c.gridCols && p.y >= 0 && p.y < c.gridRows;
    }

    bool AllOutside(List<Vector2Int> cells)
    {
        foreach (var p in cells)
            if (InGrid(p))
                return false;
        return true;
    }

    public void StartMoving()
    {
        if (!moving) StartCoroutine(Move());
    }

    IEnumerator Move()
    {
        moving = true;

        List<Vector2Int> cells = c.cellPath;
        Vector2Int dir = c.headDir;

        while (InGrid(cells[cells.Count - 1]))
            yield return MoveOneStep(cells, dir);

        while (!AllOutside(cells))
            yield return MoveOneStep(cells, dir);

        yield return FadeOut();

        ArrowRegistry.UnregisterBody(cells);
        ArrowRegistry.UnregisterHead(cells[cells.Count - 1]);

        LevelManager.Instance?.OnArrowCleared();
        Destroy(gameObject, 0.01f);

    }

    IEnumerator MoveOneStep(List<Vector2Int> cells, Vector2Int dir)
    {
        Vector2Int oldHead = cells[cells.Count - 1];
        Vector2Int oldTail = cells[0];

        ArrowRegistry.UnregisterBody(oldTail);
        ArrowRegistry.UnregisterHead(oldHead);

        for (int i = 0; i < cells.Count - 1; i++)
            cells[i] = cells[i + 1];

        cells[cells.Count - 1] += dir;
        Vector2Int newHead = cells[cells.Count - 1];

        if (InGrid(newHead))
        {
            ArrowRegistry.RegisterBody(newHead);
            ArrowRegistry.RegisterHead(newHead);
        }

        Vector3[] start = v.GetShaftWorldPositions();
        Vector3[] target = new Vector3[cells.Count];

        for (int i = 0; i < cells.Count; i++)
            target[i] = BoardGenerator.Instance.GridToWorldPublic(cells[i]);

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / moveDuration;
            float tt = Mathf.Clamp01(t);

            Vector3[] frame = new Vector3[target.Length];
            for (int i = 0; i < target.Length; i++)
                frame[i] = Vector3.Lerp(start[i], target[i], tt);

            v.SetShaftPositions(frame);
            yield return null;
        }
    }

    IEnumerator FadeOut()
    {
        var rends = v.GetAllRenderers();
        List<Color> baseColors = new List<Color>();

        foreach (var lr in rends)
            baseColors.Add(lr.startColor);

        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float a = 1f - (t / fadeDuration);

            for (int i = 0; i < rends.Count; i++)
            {
                Color c = baseColors[i];
                c.a = a;
                rends[i].startColor = c;
                rends[i].endColor = c;
            }

            yield return null;
        }
    }
}
