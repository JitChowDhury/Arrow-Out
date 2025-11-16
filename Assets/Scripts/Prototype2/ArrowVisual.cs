using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(EdgeCollider2D))]
public class ArrowVisual : MonoBehaviour
{
    [Header("Visual Settings")]
    public float shaftWidth = 0.12f;
    public AnimationCurve widthCurve = AnimationCurve.Linear(0, 1, 1, 1);
    public float arrowHeadLength = 0.35f;
    public float arrowHeadAngleDeg = 30f;

    private LineRenderer shaft;
    private LineRenderer headLeft;
    private LineRenderer headRight;

    private EdgeCollider2D edgeCol;
    private Vector3[] worldPoints; // last initialized world points

    // =============================================================
    // MAIN INITIALIZER (CALLED BY BoardGenerator)
    // =============================================================
    public void Initialize(List<Vector3> points)
    {
        if (points == null || points.Count < 2)
        {
            Debug.LogWarning("ArrowVisual requires at least 2 points.");
            Destroy(gameObject);
            return;
        }

        // DO NOT COMPRESS
        worldPoints = points.ToArray();

        EnsureComponentsExist();
        BuildShaft(worldPoints);
        BuildHead(worldPoints);
        BuildCollider(worldPoints);
    }


    // =============================================================
    // AUTO-CREATE ALL RENDERERS
    // =============================================================
    private void EnsureComponentsExist()
    {
        edgeCol = GetComponent<EdgeCollider2D>();
        if (edgeCol == null) edgeCol = gameObject.AddComponent<EdgeCollider2D>();

        edgeCol.isTrigger = true;
        edgeCol.edgeRadius = 0.06f;

        if (shaft == null) shaft = CreateRenderer("Shaft");
        if (headLeft == null) headLeft = CreateRenderer("HeadLeft");
        if (headRight == null) headRight = CreateRenderer("HeadRight");
    }

    private LineRenderer CreateRenderer(string name)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform, false);

        LineRenderer lr = obj.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.useWorldSpace = true;
        lr.numCapVertices = 8;
        lr.numCornerVertices = 8;
        lr.widthCurve = widthCurve;
        lr.startWidth = shaftWidth;
        lr.endWidth = shaftWidth;
        lr.sortingOrder = 1;

        return lr;
    }

    // =============================================================
    // SHAFT BUILDER
    // =============================================================
    private void BuildShaft(Vector3[] pts)
    {
        shaft.positionCount = pts.Length;
        shaft.startWidth = shaftWidth;
        shaft.endWidth = shaftWidth;

        for (int i = 0; i < pts.Length; i++)
            shaft.SetPosition(i, pts[i]);
    }

    // =============================================================
    // ARROW HEAD BUILDER
    // =============================================================
    private void BuildHead(Vector3[] pts)
    {
        Vector3 end = pts[pts.Length - 1];
        Vector3 prev = pts[pts.Length - 2];
        Vector3 dir = (end - prev).normalized;

        Vector3 leftDir = Quaternion.AngleAxis(arrowHeadAngleDeg, Vector3.forward) * (-dir);
        Vector3 rightDir = Quaternion.AngleAxis(-arrowHeadAngleDeg, Vector3.forward) * (-dir);

        Vector3 leftPoint = end + leftDir * arrowHeadLength;
        Vector3 rightPoint = end + rightDir * arrowHeadLength;

        headLeft.positionCount = 2;
        headLeft.SetPosition(0, end);
        headLeft.SetPosition(1, leftPoint);

        headRight.positionCount = 2;
        headRight.SetPosition(0, end);
        headRight.SetPosition(1, rightPoint);
    }

    // =============================================================
    // COLLIDER BUILDER
    // =============================================================
    private void BuildCollider(Vector3[] pts)
    {
        Vector2[] colliderPoints = new Vector2[pts.Length];

        for (int i = 0; i < pts.Length; i++)
            colliderPoints[i] = transform.InverseTransformPoint(pts[i]);

        edgeCol.points = colliderPoints;
    }

    // =============================================================
    // COLLINEAR COMPRESSION
    // =============================================================
    private List<Vector3> CompressCollinear(List<Vector3> pts)
    {
        if (pts.Count <= 2) return pts.ToList();

        List<Vector3> result = new List<Vector3>();
        result.Add(pts[0]);

        for (int i = 1; i < pts.Count - 1; i++)
        {
            Vector3 a = pts[i - 1];
            Vector3 b = pts[i];
            Vector3 c = pts[i + 1];

            Vector3 ab = (b - a).normalized;
            Vector3 bc = (c - b).normalized;

            if (Vector3.Dot(ab, bc) > 0.999f)
                continue; // remove middle point

            result.Add(b);
        }

        result.Add(pts[pts.Count - 1]);
        return result;
    }

    // =============================================================
    // PUBLIC HELPERS USED BY MOVEMENT & FEEDBACK
    // =============================================================

    /// <summary>
    /// Safely updates a shaft point. If index is >= positionCount, expand the positionCount.
    /// This prevents "SetPosition index out of bounds" errors.
    /// </summary>

    public Vector3[] GetShaftWorldPositions()
    {
        Vector3[] pts = new Vector3[shaft.positionCount];
        for (int i = 0; i < pts.Length; i++)
            pts[i] = shaft.GetPosition(i);
        return pts;
    }

    public void SetShaftPoint(int index, Vector3 pos)
    {
        if (index >= shaft.positionCount)
            shaft.positionCount = index + 1;

        shaft.SetPosition(index, pos);

        if (index == shaft.positionCount - 1)
            RebuildHead();
    }

    public void UpdatePoint(int index, Vector3 pos)
    {
        if (shaft == null) return;

        // Resize if needed
        if (index >= shaft.positionCount)
        {
            int newCount = index + 1;
            shaft.positionCount = newCount;
        }

        shaft.SetPosition(index, pos);

        // If this is the last shaft index, rebuild arrow head to match orientation
        if (shaft.positionCount >= 2 && index == shaft.positionCount - 1)
            RebuildHead();
    }

    private void RebuildHead()
    {
        if (shaft.positionCount < 2) return;

        Vector3 end = shaft.GetPosition(shaft.positionCount - 1);
        Vector3 prev = shaft.GetPosition(shaft.positionCount - 2);
        Vector3 dir = (end - prev).normalized;

        Vector3 leftDir = Quaternion.AngleAxis(arrowHeadAngleDeg, Vector3.forward) * (-dir);
        Vector3 rightDir = Quaternion.AngleAxis(-arrowHeadAngleDeg, Vector3.forward) * (-dir);

        headLeft.SetPosition(0, end);
        headLeft.SetPosition(1, end + leftDir * arrowHeadLength);

        headRight.SetPosition(0, end);
        headRight.SetPosition(1, end + rightDir * arrowHeadLength);
    }

    public List<LineRenderer> GetAllRenderers()
    {
        return new List<LineRenderer>() { shaft, headLeft, headRight };
    }

    public LineRenderer GetRenderer(string name)
    {
        switch (name)
        {
            case "Shaft": return shaft;
            case "HeadLeft": return headLeft;
            case "HeadRight": return headRight;
        }
        return null;
    }

    /// <summary>
    /// Replace entire shaft positions at once (safe helper).
    /// </summary>
    public void SetShaftPositions(Vector3[] pts)
    {
        shaft.positionCount = pts.Length;
        for (int i = 0; i < pts.Length; i++)
            shaft.SetPosition(i, pts[i]);
        RebuildHead();
    }
}
