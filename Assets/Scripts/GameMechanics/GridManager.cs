using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Details")]
    [SerializeField] private int cols = 5;
    [SerializeField] private int rows = 5;
    [SerializeField] private float cellSize = 1.5f;
    [SerializeField] private GameObject arrowPrefab;

    private ArrowController[,] cells;

    void Awake()
    {
        InitGrid();
    }

    public void InitGrid()
    {

        foreach (Transform child in transform)
            Destroy(child.gameObject);

        cells = new ArrowController[cols, rows];
    }

    public Vector3 CellToWorld(int x, int y)
    {
        float startX = -(cols - 1) * cellSize / 2f;
        float startY = -(rows - 1) * cellSize / 2f;
        return new Vector3(startX + x * cellSize, startY + y * cellSize, 0);
    }

    public bool InBounds(int x, int y)
    {
        return x >= 0 && x < cols && y >= 0 && y < rows;
    }

    public void PlaceArrow(int x, int y, Vector2Int dir)
    {
        if (!InBounds(x, y)) return;

        Vector3 world = CellToWorld(x, y);
        GameObject arrow = Instantiate(arrowPrefab, world, Quaternion.identity, transform);
        ArrowController ac = arrow.GetComponent<ArrowController>();
        ac.SetUp(this, x, y, dir);
        cells[x, y] = ac;
    }

    public void ClearCell(int x, int y)
    {
        if (InBounds(x, y))
            cells[x, y] = null;
    }


    public bool IsPathClear(int startX, int startY, Vector2Int dir)
    {
        int x = startX + dir.x;
        int y = startY + dir.y;

        while (InBounds(x, y))
        {
            if (cells[x, y] != null)
                return false;

            x += dir.x;
            y += dir.y;
        }

        return true;
    }


    public void ClearAll()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        InitGrid();
    }
}
