// using UnityEngine;
// using System.Collections.Generic;

// /// <summary>
// /// Robust generator:
// /// - Creates a maze (DFS carved)
// /// - Generates multiple LONG arrows (non-overlapping)
// /// - Uses occupiedCells and occupiedEdges to prevent overlap
// /// - Ensures arrow exit direction doesn't collide
// /// - Runs a fill pass to place short arrows in remaining free space
// /// </summary>
// public class RobustMultiArrowGenerator : MonoBehaviour
// {
//     [Header("Grid")]
//     public int cols = 5;
//     public int rows = 5;
//     public float cellSize = 1.5f;
//     public Vector2 origin = Vector2.zero;

//     [Header("Arrow counts & lengths")]
//     public int minArrows = 2;
//     public int maxArrows = 5;
//     public int minLongSegments = 8;
//     public int maxLongSegments = 15;

//     [Header("Fill arrows (small)")]
//     public int minFillSegments = 2;
//     public int maxFillSegments = 4;

//     [Header("Prefabs")]
//     public GameObject arrowPrefab; // prefab must have PolylineArrowController + Renderer

//     // Maze adjacency
//     private bool[,] visited;
//     private bool[,] north, south, east, west;

//     // Occupancy (prevents overlap)
//     private bool[,] occupiedCells;
//     // occupiedEdges: keys like "x1,y1:x2,y2" where (x1,y1) < (x2,y2) lexicographically
//     private HashSet<string> occupiedEdges = new HashSet<string>();
//     // exit directions occupied (cell + outgoing direction) to avoid arrowheads colliding into someone
//     private HashSet<string> occupiedExits = new HashSet<string>();

//     void Start()
//     {
//         if (arrowPrefab == null) { Debug.LogError("RobustMultiArrowGenerator: arrowPrefab not assigned"); return; }
//         GenerateFullBoard();
//     }

//     // -------------------------
//     // MAIN
//     // -------------------------
//     public void GenerateFullBoard()
//     {
//         BuildMaze();
//         occupiedCells = new bool[cols, rows];
//         occupiedEdges.Clear();
//         occupiedExits.Clear();

//         int want = Random.Range(minArrows, maxArrows + 1);
//         List<Vector2[]> spawned = new List<Vector2[]>();
//         int tries = 0;

//         // Generate long arrows first
//         while (spawned.Count < want && tries < want * 10)
//         {
//             tries++;
//             Vector2Int start = FindFreeStartCell();
//             if (!IsCellFree(start)) continue;

//             List<Vector2Int> path = BuildLongPathNonOverlapping(start);
//             if (path == null || path.Count < 2) continue;

//             // validate exit direction safe
//             if (!IsExitSafe(path)) continue;

//             // accept path: mark occupied cells + edges + exit
//             MarkPathOccupied(path);

//             Vector2[] pts = ConvertPathToPoints(path);
//             SpawnArrow(pts);
//             spawned.Add(pts);
//         }

//         // Fill pass - attempt to place small arrows into remaining free areas
//         FillRemainingWithSmallArrows();

//         // register count
//         LevelManager.Instance?.RegisterArrowCount(spawned.Count); // Note: fill arrows are also spawned but counted separately by LevelManager? we'll count all spawned instead
//     }

//     // -------------------------
//     // MAZE BUILD (DFS)
//     // -------------------------
//     void BuildMaze()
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
//         List<Vector2Int> dirs = new List<Vector2Int> {
//             new Vector2Int(0,1), new Vector2Int(1,0),
//             new Vector2Int(0,-1), new Vector2Int(-1,0)
//         };
//         for (int i = 0; i < dirs.Count; i++) { int r = Random.Range(i, dirs.Count); var t = dirs[r]; dirs[r] = dirs[i]; dirs[i] = t; }

//         foreach (var d in dirs)
//         {
//             int nx = cx + d.x, ny = cy + d.y;
//             if (nx < 0 || nx >= cols || ny < 0 || ny >= rows) continue;
//             if (visited[nx, ny]) continue;

//             if (d.x == 1) { east[cx, cy] = true; west[nx, ny] = true; }
//             if (d.x == -1) { west[cx, cy] = true; east[nx, ny] = true; }
//             if (d.y == 1) { north[cx, cy] = true; south[nx, ny] = true; }
//             if (d.y == -1) { south[cx, cy] = true; north[nx, ny] = true; }

//             DFSCarve(nx, ny);
//         }
//     }

//     // -------------------------
//     // PATH BUILDING (non overlapping)
//     // -------------------------
//     Vector2Int FindFreeStartCell()
//     {
//         List<Vector2Int> free = new List<Vector2Int>();
//         for (int x = 0; x < cols; x++) for (int y = 0; y < rows; y++) if (!occupiedCells[x, y]) free.Add(new Vector2Int(x, y));
//         if (free.Count == 0) return new Vector2Int(Random.Range(0, cols), Random.Range(0, rows));
//         return free[Random.Range(0, free.Count)];
//     }

//     bool IsCellFree(Vector2Int c) => !occupiedCells[c.x, c.y];

//     // Build a long path but disallow using occupied cells / edges
//     List<Vector2Int> BuildLongPathNonOverlapping(Vector2Int start)
//     {
//         int targetLen = Random.Range(minLongSegments, maxLongSegments + 1);
//         List<Vector2Int> path = new List<Vector2Int> { start };
//         Vector2Int cur = start;
//         int safety = 0;

//         while (path.Count < targetLen && safety < 500)
//         {
//             safety++;
//             List<Vector2Int> options = new List<Vector2Int>();

//             // consider neighbors that are connected in the carved maze
//             if (north[cur.x, cur.y] && cur.y + 1 < rows) options.Add(new Vector2Int(cur.x, cur.y + 1));
//             if (south[cur.x, cur.y] && cur.y - 1 >= 0) options.Add(new Vector2Int(cur.x, cur.y - 1));
//             if (east[cur.x, cur.y] && cur.x + 1 < cols) options.Add(new Vector2Int(cur.x + 1, cur.y));
//             if (west[cur.x, cur.y] && cur.x - 1 >= 0) options.Add(new Vector2Int(cur.x - 1, cur.y));

//             // filter options: must not be already on path, must not be occupied, must not use an occupied edge
//             List<Vector2Int> allowed = new List<Vector2Int>();
//             foreach (var n in options)
//             {
//                 if (path.Contains(n)) continue;
//                 if (occupiedCells[n.x, n.y]) continue;
//                 if (EdgeIsOccupied(cur, n)) continue;
//                 allowed.Add(n);
//             }

//             if (allowed.Count == 0) break; // dead end
//             cur = allowed[Random.Range(0, allowed.Count)];
//             path.Add(cur);
//         }

//         // if path too short, discard
//         if (path.Count < 2) return null;

//         // compress collinear points (reduce V count)
//         return Compress(path);
//     }

//     bool EdgeIsOccupied(Vector2Int a, Vector2Int b)
//     {
//         string k = EdgeKey(a, b);
//         return occupiedEdges.Contains(k);
//     }

//     string EdgeKey(Vector2Int a, Vector2Int b)
//     {
//         // consistent ordering
//         if (a.x < b.x || (a.x == b.x && a.y < b.y))
//             return $"{a.x},{a.y}:{b.x},{b.y}";
//         else
//             return $"{b.x},{b.y}:{a.x},{a.y}";
//     }

//     // ensure last cell's outgoing direction is free (so arrow head doesn't point into someone)
//     bool IsExitSafe(List<Vector2Int> path)
//     {
//         if (path.Count < 2) return false;
//         Vector2Int last = path[path.Count - 1];
//         Vector2Int prev = path[path.Count - 2];
//         Vector2Int dir = new Vector2Int(last.x - prev.x, last.y - prev.y);
//         Vector2Int exitCell = new Vector2Int(last.x + dir.x, last.y + dir.y);

//         // if exitCell is out of bounds -> safe (arrow goes out)
//         if (exitCell.x < 0 || exitCell.x >= cols || exitCell.y < 0 || exitCell.y >= rows)
//             return true;

//         // if exitCell is free and the edge last->exit not occupied -> safe
//         if (!occupiedCells[exitCell.x, exitCell.y] && !occupiedEdges.Contains(EdgeKey(last, exitCell)))
//             return true;

//         return false;
//     }

//     // mark occupied cells and edges for a path
//     void MarkPathOccupied(List<Vector2Int> path)
//     {
//         for (int i = 0; i < path.Count; i++)
//         {
//             Vector2Int c = path[i];
//             occupiedCells[c.x, c.y] = true;
//             if (i > 0)
//             {
//                 Vector2Int p = path[i - 1];
//                 occupiedEdges.Add(EdgeKey(p, c));
//             }
//         }
//         // mark exit edge to prevent other arrowhead collision
//         Vector2Int last = path[path.Count - 1];
//         Vector2Int prev = path[Mathf.Max(0, path.Count - 2)];
//         Vector2Int dir = new Vector2Int(last.x - prev.x, last.y - prev.y);
//         Vector2Int exit = new Vector2Int(last.x + dir.x, last.y + dir.y);
//         string exitKey = $"{last.x},{last.y}->{exit.x},{exit.y}";
//         occupiedExits.Add(exitKey);
//     }

//     // compress collinear
//     List<Vector2Int> Compress(List<Vector2Int> p)
//     {
//         if (p.Count < 3) return p;
//         List<Vector2Int> c = new List<Vector2Int> { p[0] };
//         for (int i = 1; i < p.Count - 1; i++)
//         {
//             Vector2Int prev = p[i - 1];
//             Vector2Int cur = p[i];
//             Vector2Int next = p[i + 1];
//             Vector2Int a = cur - prev;
//             Vector2Int b = next - cur;
//             if (a != b) c.Add(cur);
//         }
//         c.Add(p[p.Count - 1]);
//         return c;
//     }

//     // -----------------------------
//     // Fill pass: place small arrows in free cells
//     // -----------------------------
//     void FillRemainingWithSmallArrows()
//     {
//         // find free cells
//         List<Vector2Int> free = new List<Vector2Int>();
//         for (int x = 0; x < cols; x++) for (int y = 0; y < rows; y++) if (!occupiedCells[x, y]) free.Add(new Vector2Int(x, y));

//         // shuffle free list
//         for (int i = 0; i < free.Count; i++) { int r = Random.Range(i, free.Count); var tmp = free[r]; free[r] = free[i]; free[i] = tmp; }

//         foreach (var start in free)
//         {
//             if (!IsCellFree(start)) continue;
//             // attempt to build a short path starting here
//             List<Vector2Int> path = BuildShortPath(start);
//             if (path == null || path.Count < 2) continue;

//             // ensure not overlapping with existing used cells
//             bool ok = true;
//             foreach (var p in path) if (occupiedCells[p.x, p.y]) { ok = false; break; }
//             if (!ok) continue;

//             MarkPathOccupied(path);
//             Vector2[] pts = ConvertPathToPoints(path);
//             SpawnArrow(pts);
//         }
//     }

//     List<Vector2Int> BuildShortPath(Vector2Int start)
//     {
//         int targetLen = Random.Range(minFillSegments, maxFillSegments + 1);
//         List<Vector2Int> path = new List<Vector2Int> { start };
//         Vector2Int cur = start;
//         int safety = 0;

//         while (path.Count < targetLen && safety < 50)
//         {
//             safety++;
//             List<Vector2Int> options = new List<Vector2Int>();
//             if (north[cur.x, cur.y] && cur.y + 1 < rows) options.Add(new Vector2Int(cur.x, cur.y + 1));
//             if (south[cur.x, cur.y] && cur.y - 1 >= 0) options.Add(new Vector2Int(cur.x, cur.y - 1));
//             if (east[cur.x, cur.y] && cur.x + 1 < cols) options.Add(new Vector2Int(cur.x + 1, cur.y));
//             if (west[cur.x, cur.y] && cur.x - 1 >= 0) options.Add(new Vector2Int(cur.x - 1, cur.y));

//             List<Vector2Int> allowed = new List<Vector2Int>();
//             foreach (var n in options)
//             {
//                 if (path.Contains(n)) continue;
//                 if (occupiedCells[n.x, n.y]) continue;
//                 if (EdgeIsOccupied(cur, n)) continue;
//                 allowed.Add(n);
//             }

//             if (allowed.Count == 0) break;
//             cur = allowed[Random.Range(0, allowed.Count)];
//             path.Add(cur);
//         }
//         if (path.Count < 2) return null;
//         return Compress(path);
//     }

//     // -----------------------------
//     // Convert to world/local and spawn
//     // -----------------------------
//     Vector2[] ConvertPathToPoints(List<Vector2Int> path)
//     {
//         Vector2[] pts = new Vector2[path.Count];
//         float startX = origin.x - (cols - 1) * cellSize * 0.5f;
//         float startY = origin.y - (rows - 1) * cellSize * 0.5f;
//         for (int i = 0; i < path.Count; i++)
//         {
//             Vector2Int c = path[i];
//             Vector2 world = new Vector2(startX + c.x * cellSize, startY + c.y * cellSize);
//             // instantiating arrow at origin -> store local coordinates
//             Vector2 local = world - origin;
//             // snap to 3 decimal places to avoid jitter
//             local.x = Mathf.Round(local.x * 1000f) / 1000f;
//             local.y = Mathf.Round(local.y * 1000f) / 1000f;
//             pts[i] = local;
//         }
//         return pts;
//     }

//     void SpawnArrow(Vector2[] pts)
//     {
//         GameObject go = Instantiate(arrowPrefab, origin, Quaternion.identity);
//         var pc = go.GetComponent<PolylineArrowController>();
//         if (pc == null) Debug.LogError("SpawnArrow: missing PolylineArrowController");
//         pc.Setup(pts);
//     }
// }
