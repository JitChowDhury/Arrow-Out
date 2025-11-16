// using UnityEngine;

// public class GridManager : MonoBehaviour
// {
//     [Header("Grid Details")]
//     public int cols = 5;
//     public int rows = 5;
//     public float cellSize = 1.5f;
//     [SerializeField] private GameObject arrowPrefab;

//     private ArrowController[,] cells;


//     void Awake()
//     {
//         InitGrid();
//     }


//     // Initializes grid and clears all arrow children
//     public void InitGrid()
//     {
//         // Clean old arrows in hierarchy
//         foreach (Transform child in transform)
//             Destroy(child.gameObject);

//         // Create new grid array
//         cells = new ArrowController[cols, rows];
//     }


//     // Converts grid coords → world position (center-aligned)
//     public Vector3 CellToWorld(int x, int y)
//     {
//         float startX = -(cols - 1) * cellSize * 0.5f;
//         float startY = -(rows - 1) * cellSize * 0.5f;

//         // y grows downward visually, so we don't invert Y here (your grid is symmetric)
//         return new Vector3(startX + x * cellSize, startY + y * cellSize, 0);
//     }


//     // Safety check
//     public bool InBounds(int x, int y)
//     {
//         return x >= 0 && x < cols && y >= 0 && y < rows;
//     }


//     // Places arrow prefab in grid
//     public void PlaceArrow(int x, int y, Vector2Int dir)
//     {
//         if (!InBounds(x, y)) return;

//         Vector3 worldPos = CellToWorld(x, y);

//         GameObject arrowObj = Instantiate(arrowPrefab, worldPos, Quaternion.identity, transform);

//         ArrowController ac = arrowObj.GetComponent<ArrowController>();
//         ac.SetUp(this, x, y, dir);

//         cells[x, y] = ac;
//     }


//     // Clears a specific grid cell (used by ArrowController before moving)
//     public void ClearCell(int x, int y)
//     {
//         if (InBounds(x, y))
//             cells[x, y] = null;
//     }


//     // *** KEY FUNCTION ***
//     // Returns last EMPTY cell before hitting another arrow OR before going out of bounds
//     public Vector2Int GetLastFreeCell(int startX, int startY, Vector2Int dir)
//     {
//         int x = startX;
//         int y = startY;

//         while (true)
//         {
//             int nextX = x + dir.x;
//             int nextY = y + dir.y;

//             // out of bounds → stop (cannot go outside here)
//             if (!InBounds(nextX, nextY))
//                 break;

//             // blocked by another arrow → stop
//             if (cells[nextX, nextY] != null)
//                 break;

//             // safe to advance
//             x = nextX;
//             y = nextY;
//         }

//         return new Vector2Int(x, y);
//     }


//     // Used only for debugging or special logic
//     public bool IsPathClear(int startX, int startY, Vector2Int dir)
//     {
//         int x = startX + dir.x;
//         int y = startY + dir.y;

//         while (InBounds(x, y))
//         {
//             if (cells[x, y] != null)
//                 return false;

//             x += dir.x;
//             y += dir.y;
//         }

//         return true;
//     }


//     // Clear entire grid safely
//     public void ClearAll()
//     {
//         InitGrid(); // handles both clearing array + destroying children
//     }
// }
