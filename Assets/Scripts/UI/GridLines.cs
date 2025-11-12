using UnityEngine;

[ExecuteAlways]
public class GridLines : MonoBehaviour
{
    [Header("Grid Settings")]
    public int rows = 5;
    public int cols = 5;
    public float cellSize = 1f;
    public Color lineColor = new Color(0.8f, 0.9f, 1f, 0.3f);
    public float lineWidth = 0.02f;

    private LineRenderer[] lines;

    void Start()
    {
        GenerateGrid();
    }

    [ContextMenu("Generate Grid")]
    public void GenerateGrid()
    {

        foreach (Transform child in transform)
            DestroyImmediate(child.gameObject);

        int totalLines = (rows + 1) + (cols + 1);
        lines = new LineRenderer[totalLines];
        int index = 0;


        for (int x = 0; x <= cols; x++)
        {
            lines[index] = CreateLine($"VLine_{x}");
            Vector3 start = new Vector3(x * cellSize - cols * cellSize / 2f, -rows * cellSize / 2f, 0);
            Vector3 end = new Vector3(x * cellSize - cols * cellSize / 2f, rows * cellSize / 2f, 0);
            lines[index].SetPosition(0, start);
            lines[index].SetPosition(1, end);
            index++;
        }


        for (int y = 0; y <= rows; y++)
        {
            lines[index] = CreateLine($"HLine_{y}");
            Vector3 start = new Vector3(-cols * cellSize / 2f, y * cellSize - rows * cellSize / 2f, 0);
            Vector3 end = new Vector3(cols * cellSize / 2f, y * cellSize - rows * cellSize / 2f, 0);
            lines[index].SetPosition(0, start);
            lines[index].SetPosition(1, end);
            index++;
        }
    }

    private LineRenderer CreateLine(string name)
    {
        GameObject line = new GameObject(name);
        line.transform.parent = transform;

        var lr = line.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.positionCount = 2;
        lr.startColor = lineColor;
        lr.endColor = lineColor;
        lr.useWorldSpace = false;


        lr.sortingLayerName = "Background";
        lr.sortingOrder = -2;
        lr.alignment = LineAlignment.TransformZ; // face the camera (XY plane)

        return lr;
    }
}
