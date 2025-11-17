using UnityEngine;

public class GridLinesRuntime : MonoBehaviour
{
    [Header("Line Settings")]
    public float lineWidth = 0.03f;
    public Color lineColor = new Color(0.8f, 0.9f, 1f, 0.35f);

    private BoardGenerator board;

    void Awake()
    {
        board = BoardGenerator.Instance;
    }

    void Update()
    {
        if (board == null)
            board = BoardGenerator.Instance;
    }

    public void BuildGrid()
    {
        if (board == null) return;

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var c = transform.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(c);
            else DestroyImmediate(c);
        }

        int cols = board.cols;
        int rows = board.rows;

        for (int x = 0; x <= cols; x++)
        {
            Vector3 p1 = board.GridToWorldPublic(new Vector2Int(x, 0));
            Vector3 p2 = board.GridToWorldPublic(new Vector2Int(x, rows));
            CreateLine(p1, p2, "V_" + x);
        }

        for (int y = 0; y <= rows; y++)
        {
            Vector3 p1 = board.GridToWorldPublic(new Vector2Int(0, y));
            Vector3 p2 = board.GridToWorldPublic(new Vector2Int(cols, y));
            CreateLine(p1, p2, "H_" + y);
        }
    }

    void CreateLine(Vector3 p1, Vector3 p2, string name)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform);

        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.startColor = lineColor;
        lr.endColor = lineColor;
        lr.useWorldSpace = true;
        lr.sortingOrder = -2;

        lr.positionCount = 2;
        lr.SetPosition(0, p1);
        lr.SetPosition(1, p2);
    }

    public void SetVisible(bool visible)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            if (child == null) continue;
            child.gameObject.SetActive(visible);
        }
    }

}
