using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(LineRenderer))]
public class MazeGridRenderer : MonoBehaviour
{
    public int cols = 5;
    public int rows = 5;
    public float cellSize = 1.5f;
    public Vector2 origin = Vector2.zero;
    public Color lineColor = new Color(0.6f, 0.7f, 0.76f, 1f);
    public float lineWidth = 0.04f;

    private LineRenderer lr;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.startColor = lineColor;
        lr.endColor = lineColor;
        DrawGrid();
    }

    void DrawGrid()
    {
        float startX = origin.x - (cols - 1) * cellSize * 0.5f;
        float startY = origin.y - (rows - 1) * cellSize * 0.5f;
        List<Vector3> pts = new List<Vector3>();

        // horizontal lines
        for (int y = 0; y <= rows; y++)
        {
            Vector3 s = new Vector3(startX, startY + y * cellSize, 0);
            Vector3 e = new Vector3(startX + (cols - 1) * cellSize, startY + y * cellSize, 0);
            pts.Add(s);
            pts.Add(e);
        }
        // vertical lines
        for (int x = 0; x <= cols; x++)
        {
            Vector3 s = new Vector3(startX + x * cellSize, startY, 0);
            Vector3 e = new Vector3(startX + x * cellSize, startY + (rows - 1) * cellSize, 0);
            pts.Add(s);
            pts.Add(e);
        }
        lr.positionCount = pts.Count;
        lr.SetPositions(pts.ToArray());
    }
}
