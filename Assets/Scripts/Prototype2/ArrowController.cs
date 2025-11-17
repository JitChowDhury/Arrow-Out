using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ArrowVisual))]
public class ArrowController : MonoBehaviour
{
    public List<Vector2Int> cellPath;
    public Vector2Int headDir;

    public float cellSize;
    public int gridCols;
    public int gridRows;

    private ArrowVisual visual;

    public AudioSource audioSource;
    public AudioClip blockedClip;

    private Coroutine flashRoutine;
    private Coroutine shakeRoutine;

    void Awake()
    {
        visual = GetComponent<ArrowVisual>();
    }


    public void InitializeCellPath(List<Vector2Int> path)
    {
        cellPath = new List<Vector2Int>(path);

        ArrowRegistry.RegisterBody(cellPath);
        ArrowRegistry.RegisterHead(GetHead());

        Vector2Int last = GetHead();
        Vector2Int prev = cellPath[cellPath.Count - 2];
        headDir = last - prev;

        gridCols = BoardGenerator.Instance.cols;
        gridRows = BoardGenerator.Instance.rows;
        cellSize = BoardGenerator.Instance.cellSize;

        if (!GetComponent<ArrowMover>())
            gameObject.AddComponent<ArrowMover>();
    }

    public Vector2Int GetHead()
    {
        return cellPath[cellPath.Count - 1];
    }

    bool InGrid(Vector2Int p)
    {
        return p.x >= 0 && p.x < gridCols && p.y >= 0 && p.y < gridRows;
    }


    public void OnClicked()
    {
        if (IsBlocked()) PlayBlockedFeedback();
        else
        {
            GetComponent<ArrowMover>().StartMoving();
            SoundManager.Instance.Play(SoundManager.Instance.clickButton);


        }
    }


    bool IsBlocked()
    {
        Vector2Int head = GetHead();
        Vector2Int next = head + headDir;

        if (!InGrid(next))
            return false;

        if (ArrowRegistry.IsBody(next))
            return true;

        if (ArrowRegistry.IsHead(next))
            return true;

        return false;
    }


    private void PlayBlockedFeedback()
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRed());

        if (shakeRoutine != null) StopCoroutine(shakeRoutine);
        shakeRoutine = StartCoroutine(Shake());

        SoundManager.Instance.Play(SoundManager.Instance.blockedArrow);

    }

    IEnumerator FlashRed()
    {
        float dur = 0.15f;

        var shaft = visual.GetRenderer("Shaft");
        var left = visual.GetRenderer("HeadLeft");
        var right = visual.GetRenderer("HeadRight");

        shaft.startColor = shaft.endColor = Color.red;
        left.startColor = left.endColor = Color.red;
        right.startColor = right.endColor = Color.red;

        yield return new WaitForSeconds(dur);

        shaft.startColor = shaft.endColor = Color.white;
        left.startColor = left.endColor = Color.white;
        right.startColor = right.endColor = Color.white;
    }

    IEnumerator Shake()
    {
        float time = 0.15f;
        float amount = 0.05f;

        Vector3 original = transform.localPosition;
        float t = 0;

        while (t < time)
        {
            t += Time.deltaTime;
            transform.localPosition = original + (Vector3)(Random.insideUnitCircle * amount);
            yield return null;
        }

        transform.localPosition = original;
    }
}
