using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class PolylineArrowRenderer : MonoBehaviour
{
    [Header("Visual")]
    public float width = 0.08f;
    public float headSize = 0.25f;
    public float headAngle = 28f;
    public Color color = new Color(0.12f, 0.17f, 0.24f, 1f);

    private LineRenderer lr;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        if (lr == null) lr = gameObject.AddComponent<LineRenderer>();

        // Important: use local space so points are local to the Arrow GameObject
        lr.useWorldSpace = false;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.numCapVertices = 8;
        lr.numCornerVertices = 4;
        lr.alignment = LineAlignment.TransformZ;

        ApplyStyle();
    }

    void OnValidate()
    {
        if (lr == null) lr = GetComponent<LineRenderer>();
        if (lr != null) ApplyStyle();
    }

    void ApplyStyle()
    {
        lr.startWidth = width;
        lr.endWidth = width;
        lr.startColor = color;
        lr.endColor = color;
    }

    // points are local positions (Vector2[] -> Vector3 local)
    public void SetPoints(Vector2[] pts)
    {
        if (lr == null) Awake();

        lr.positionCount = pts.Length;
        for (int i = 0; i < pts.Length; i++)
            lr.SetPosition(i, new Vector3(pts[i].x, pts[i].y, 0f));

        // cleanup existing auto head children (if any) then create fresh
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var c = transform.GetChild(i);
            if (c.name == "HeadLeft" || c.name == "HeadRight")
                DestroyImmediate(c.gameObject);
        }

        DrawArrowHead(pts);
    }

    void DrawArrowHead(Vector2[] pts)
    {
        if (pts == null || pts.Length < 2) return;

        Vector3 end = new Vector3(pts[pts.Length - 1].x, pts[pts.Length - 1].y, 0f);
        Vector3 prev = new Vector3(pts[pts.Length - 2].x, pts[pts.Length - 2].y, 0f);
        Vector3 dir = (end - prev).normalized;

        float leftAngle = 180f + headAngle;
        float rightAngle = 180f - headAngle;

        Vector3 leftDir = Quaternion.Euler(0, 0, leftAngle) * dir * headSize;
        Vector3 rightDir = Quaternion.Euler(0, 0, rightAngle) * dir * headSize;

        CreateHeadLine("HeadLeft", end, end + leftDir);
        CreateHeadLine("HeadRight", end, end + rightDir);
    }

    void CreateHeadLine(string name, Vector3 start, Vector3 end)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = Vector3.zero;
        LineRenderer h = go.AddComponent<LineRenderer>();
        h.useWorldSpace = false;
        h.material = lr.material;
        h.positionCount = 2;
        h.numCapVertices = lr.numCapVertices;
        h.numCornerVertices = lr.numCornerVertices;
        h.alignment = LineAlignment.TransformZ;
        h.startWidth = width;
        h.endWidth = width;
        h.startColor = color;
        h.endColor = color;
        h.SetPosition(0, start);
        h.SetPosition(1, end);
    }
}
