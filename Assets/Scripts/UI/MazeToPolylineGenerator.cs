// // MazeToPolylineGenerator.cs
// using UnityEngine;
// using System.Collections.Generic;

// public class MazeToPolylineGenerator : MonoBehaviour
// {
//     [Header("Grid")]
//     public int cols = 5;
//     public int rows = 5;
//     public float cellSize = 1.5f;            // how big a cell is in world units
//     public Vector2 origin = Vector2.zero;    // center of grid in world space

//     [Header("Spawn")]
//     public GameObject arrowPrefab;           // assign ArrowPrefab (with PolylineArrowController + Renderer)
//     public int minPathLength = 6;            // ensure some minimal complexity
//     public int randomSeed = 0;               // 0 = random seed by time

//     private bool[,] visited;
//     private bool[,] north, south, east, west; // corridors present

//     void Start()
//     {
//         if (randomSeed != 0) Random.InitState(randomSeed);
//         GenerateAndSpawn();
//     }

//     [ContextMenu("Generate And Spawn")]
//     public void GenerateAndSpawn()
//     {
//         GenerateMaze();
//         List<Vector2Int> path = ExtractPath();
//         if (path == null || path.Count < 2)
//         {
//             Debug.LogWarning("No valid path found. Regenerating...");
//             GenerateAndSpawn();
//             return;
//         }

//         // convert to polyline points (local coordinates relative to Arrow root)
//         Vector2[] points = new Vector2[path.Count];
//         for (int i = 0; i < path.Count; i++)
//         {
//             Vector2Int c = path[i];
//             Vector2 world = CellToWorld(c.x, c.y);
//             // Use world positions as local points: we'll instantiate arrow at (0,0) so spawn at origin
//             // To make arrow local coords, subtract origin (we will instantiate at origin)
//             Vector2 local = world - origin;
//             points[i] = local;
//         }

//         // instantiate arrow at origin position (world origin)
//         GameObject go = Instantiate(arrowPrefab, (Vector3)origin, Quaternion.identity);
//         LevelManager.Instance?.RegisterArrowCount(1);

//         PolylineArrowController pc = go.GetComponent<PolylineArrowController>();
//         if (pc == null)
//         {
//             Debug.LogError("Arrow prefab missing PolylineArrowController.");
//             Destroy(go);
//             return;
//         }
//         pc.Setup(points);
//     }

//     Vector2 CellToWorld(int x, int y)
//     {
//         // center aligned (same as your previous GridManager style)
//         float startX = origin.x - (cols - 1) * cellSize * 0.5f;
//         float startY = origin.y - (rows - 1) * cellSize * 0.5f;
//         return new Vector2(startX + x * cellSize, startY + y * cellSize);
//     }

//     void GenerateMaze()
//     {
//         visited = new bool[cols, rows];
//         north = new bool[cols, rows];
//         south = new bool[cols, rows];
//         east = new bool[cols, rows];
//         west = new bool[cols, rows];



//         int sx = Random.Range(0, cols);
//         int sy = Random.Range(0, rows);
//         DFSCarve(sx, sy);
//     }

//     void DFSCarve(int cx, int cy)
//     {
//         visited[cx, cy] = true;


//         var dirs = new List<Vector2Int> { new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(-1, 0) };
//         for (int i = 0; i < dirs.Count; i++)
//         {
//             int r = Random.Range(i, dirs.Count);
//             var tmp = dirs[i]; dirs[i] = dirs[r]; dirs[r] = tmp;
//         }

//         foreach (var d in dirs)
//         {
//             int nx = cx + d.x;
//             int ny = cy + d.y;
//             if (nx >= 0 && nx < cols && ny >= 0 && ny < rows && !visited[nx, ny])
//             {
//                 // carve passage between (cx,cy) and (nx,ny)
//                 if (d.x == 1) { east[cx, cy] = true; west[nx, ny] = true; }
//                 else if (d.x == -1) { west[cx, cy] = true; east[nx, ny] = true; }
//                 else if (d.y == 1) { north[cx, cy] = true; south[nx, ny] = true; }
//                 else if (d.y == -1) { south[cx, cy] = true; north[nx, ny] = true; }

//                 DFSCarve(nx, ny);
//             }
//         }
//     }

//     // Build adjacency and find a start & exit on borders, then BFS for a path
//     List<Vector2Int> ExtractPath()
//     {
//         // pick random start somewhere (any cell)
//         Vector2Int start = new Vector2Int(Random.Range(0, cols), Random.Range(0, rows));
//         // pick random exit cell on border (not the same as start)
//         List<Vector2Int> borderCells = new List<Vector2Int>();
//         for (int x = 0; x < cols; x++)
//         {
//             borderCells.Add(new Vector2Int(x, 0));
//             borderCells.Add(new Vector2Int(x, rows - 1));
//         }
//         for (int y = 1; y < rows - 1; y++)
//         {
//             borderCells.Add(new Vector2Int(0, y));
//             borderCells.Add(new Vector2Int(cols - 1, y));
//         }

//         Vector2Int exit = start;
//         // try a few times to find a distant exit
//         for (int attempt = 0; attempt < 20; attempt++)
//         {
//             Vector2Int candidate = borderCells[Random.Range(0, borderCells.Count)];
//             if (candidate != start)
//             {
//                 exit = candidate;
//                 break;
//             }
//         }

//         // BFS from start to exit on carved passages
//         Queue<Vector2Int> q = new Queue<Vector2Int>();
//         bool[,] seen = new bool[cols, rows];
//         Vector2Int[,] parent = new Vector2Int[cols, rows];
//         for (int x = 0; x < cols; x++) for (int y = 0; y < rows; y++) parent[x, y] = new Vector2Int(-1, -1);

//         q.Enqueue(start);
//         seen[start.x, start.y] = true;

//         while (q.Count > 0)
//         {
//             Vector2Int c = q.Dequeue();
//             if (c == exit) break;

//             // neighbors if passage exists
//             if (north[c.x, c.y])
//             {
//                 var n = new Vector2Int(c.x, c.y + 1);
//                 if (!seen[n.x, n.y]) { seen[n.x, n.y] = true; parent[n.x, n.y] = c; q.Enqueue(n); }
//             }
//             if (south[c.x, c.y])
//             {
//                 var n = new Vector2Int(c.x, c.y - 1);
//                 if (!seen[n.x, n.y]) { seen[n.x, n.y] = true; parent[n.x, n.y] = c; q.Enqueue(n); }
//             }
//             if (east[c.x, c.y])
//             {
//                 var n = new Vector2Int(c.x + 1, c.y);
//                 if (!seen[n.x, n.y]) { seen[n.x, n.y] = true; parent[n.x + 0, n.y + 0] = c; q.Enqueue(n); }
//             }
//             if (west[c.x, c.y])
//             {
//                 var n = new Vector2Int(c.x - 1, c.y);
//                 if (!seen[n.x, n.y]) { seen[n.x, n.y] = true; parent[n.x, n.y] = c; q.Enqueue(n); }
//             }
//         }

//         // if exit not reached, fallback: search for any reachable farthest cell
//         List<Vector2Int> path = new List<Vector2Int>();
//         if (!seen[exit.x, exit.y])
//         {
//             // find farthest reachable cell from start
//             Vector2Int far = start;
//             int maxd = -1;
//             for (int x = 0; x < cols; x++)
//             {
//                 for (int y = 0; y < rows; y++)
//                 {
//                     if (!seen[x, y]) continue;
//                     // compute distance (Manhattan)
//                     int d = Mathf.Abs(x - start.x) + Mathf.Abs(y - start.y);
//                     if (d > maxd) { maxd = d; far = new Vector2Int(x, y); }
//                 }
//             }
//             // set exit to far
//             exit = far;
//         }

//         // construct path by walking parents from exit to start
//         Vector2Int cur = exit;
//         int safety = 0;
//         while (!(cur.x == -1 && cur.y == -1) && safety < cols * rows * 4)
//         {
//             path.Add(cur);
//             Vector2Int p = parent[cur.x, cur.y];
//             if (p.x == -1 && p.y == -1)
//             {
//                 if (cur == start) break;
//                 // try to find parent by looking neighbors (rare)
//                 break;
//             }
//             cur = p;
//             safety++;
//             if (cur == start)
//             {
//                 path.Add(start);
//                 break;
//             }
//         }

//         if (path.Count == 0)
//         {
//             // fallback: simple snake path across rows
//             for (int y = 0; y < rows; y++)
//             {
//                 if (y % 2 == 0)
//                 {
//                     for (int x = 0; x < cols; x++) path.Add(new Vector2Int(x, y));
//                 }
//                 else
//                 {
//                     for (int x = cols - 1; x >= 0; x--) path.Add(new Vector2Int(x, y));
//                 }
//             }
//         }

//         // path currently from exit->start; reverse to get start->exit
//         path.Reverse();

//         // convert grid path (cells) into polyline points that are cell centers
//         List<Vector2Int> cleaned = new List<Vector2Int>();
//         for (int i = 0; i < path.Count; i++)
//         {
//             // Remove consecutive duplicates (if any) and compress straight segments:
//             cleaned.Add(path[i]);
//         }

//         // Optionally compress path by removing intermediate cell centers that are on straight lines
//         List<Vector2Int> compressed = new List<Vector2Int>();
//         for (int i = 0; i < cleaned.Count; i++)
//         {
//             if (i == 0 || i == cleaned.Count - 1)
//             {
//                 compressed.Add(cleaned[i]);
//             }
//             else
//             {
//                 Vector2Int prev = cleaned[i - 1];
//                 Vector2Int curc = cleaned[i];
//                 Vector2Int next = cleaned[i + 1];

//                 Vector2Int a = curc - prev;
//                 Vector2Int b = next - curc;
//                 // if a and b are same direction, skip current point
//                 if (a.x == b.x && a.y == b.y)
//                 {
//                     // skip
//                 }
//                 else compressed.Add(curc);
//             }
//         }

//         // ensure minimum length
//         if (compressed.Count < minPathLength)
//         {
//             // perhaps extend by adding neighboring cells (simple approach: keep compressed as-is)
//         }

//         // convert to Vector2 list
//         List<Vector2Int> finalList = compressed;
//         return finalList;
//     }
// }
