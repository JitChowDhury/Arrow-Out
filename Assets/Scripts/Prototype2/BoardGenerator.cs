using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class BoardGenerator : MonoBehaviour
{
    public static BoardGenerator Instance;

    [Header("Grid Settings")]
    public int cols = 5;
    public int rows = 5;
    public float cellSize = 1f;

    [Header("Arrow Prefab")]
    public GameObject arrowPrefab;

    [Header("Generation Settings")]
    public int minLongArrowLength = 3;
    public Vector2Int fillerLengthRange = new Vector2Int(2, 3);

    [Header("Solvability / Seed")]
    [Tooltip("If true use 'seed' to make boards repeatable. Otherwise use time-based random.")]
    public bool useRandomSeed = true;
    public int seed = 0;
    [Tooltip("Maximum attempts to create a solvable level before giving up.")]
    public int maxAttempts = 80;

    // internal
    private Cell[,] grid;
    private System.Random rng;
    private bool[,] occupied;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (useRandomSeed)
            rng = new System.Random();
        else
            rng = new System.Random(seed);
    }
    public Vector3 GridToWorldPublic(Vector2Int p) => GridToWorld(p);


    public void GenerateBoard()
    {
        // prepare rng (safe)
        if (rng == null)
            rng = useRandomSeed ? new System.Random() : new System.Random(seed);

        transform.position = Vector3.zero;

        int attempt = 0;
        List<List<Vector2Int>> finalPlan = null;

        while (attempt < maxAttempts)
        {
            attempt++;

            CreateGrid();
            GenerateMazeDFS();
            var corridors = ExtractCorridorPaths();

            EnsureOccupiedArray();
            ClearOccupied();
            var plan = PlanArrowsFromCorridorsAndFillers(corridors);

            if (plan.Count == 0)
            {
                continue;
            }
            if (HasHeadConflict(plan))
                continue;

            if (IsSolvableSim(plan))
            {
                finalPlan = plan;
                break;
            }
        }

        if (finalPlan == null)
        {
            Debug.LogWarning($"BoardGenerator: Failed to generate solvable board after {maxAttempts} attempts. Using last attempt (may be unsolvable).");
            // fall back to single attempt plan so something appears
            CreateGrid();
            GenerateMazeDFS();
            var corridors = ExtractCorridorPaths();
            EnsureOccupiedArray();
            ClearOccupied();
            finalPlan = PlanArrowsFromCorridorsAndFillers(corridors);
        }

        InstantiatePlan(finalPlan);
    }


    private class Cell
    {
        public int x, y;
        public bool visited = false;
        public Dictionary<Direction, bool> walls = new Dictionary<Direction, bool>()
        {
            {Direction.Up, true},
            {Direction.Down, true},
            {Direction.Left, true},
            {Direction.Right, true}
        };
        public Cell(int x, int y) { this.x = x; this.y = y; }
    }

    private enum Direction { Up, Down, Left, Right }

    private static readonly Dictionary<Direction, Vector2Int> dirOffsets =
        new Dictionary<Direction, Vector2Int>()
        {
            {Direction.Up, new Vector2Int(0,1)},
            {Direction.Down, new Vector2Int(0,-1)},
            {Direction.Left, new Vector2Int(-1,0)},
            {Direction.Right, new Vector2Int(1,0)}
        };

    private static Direction Opposite(Direction d)
    {
        switch (d)
        {
            case Direction.Up: return Direction.Down;
            case Direction.Down: return Direction.Up;
            case Direction.Left: return Direction.Right;
            default: return Direction.Left;
        }
    }

    private void CreateGrid()
    {
        grid = new Cell[cols, rows];
        for (int x = 0; x < cols; x++)
            for (int y = 0; y < rows; y++)
                grid[x, y] = new Cell(x, y);
    }

    private void GenerateMazeDFS()
    {
        if (grid == null) CreateGrid();
        if (rng == null) rng = useRandomSeed ? new System.Random() : new System.Random(seed);

        // reset visited
        foreach (var c in grid)
            if (c != null) c.visited = false;

        Stack<Cell> stack = new Stack<Cell>();
        Cell start = grid[0, 0];
        start.visited = true;
        stack.Push(start);

        while (stack.Count > 0)
        {
            Cell current = stack.Pop();
            var neighbors = GetUnvisitedNeighbors(current);
            if (neighbors == null || neighbors.Count == 0) continue;

            stack.Push(current);
            var next = neighbors[rng.Next(neighbors.Count)];
            if (next == null) continue;

            var direction = DirectionFromTo(current, next);
            current.walls[direction] = false;
            next.walls[Opposite(direction)] = false;

            next.visited = true;
            stack.Push(next);
        }
    }

    private List<Cell> GetUnvisitedNeighbors(Cell c)
    {
        List<Cell> list = new List<Cell>();
        if (c == null) return list;
        foreach (var kv in dirOffsets)
        {
            int nx = c.x + kv.Value.x;
            int ny = c.y + kv.Value.y;
            if (nx >= 0 && nx < cols && ny >= 0 && ny < rows)
            {
                var nc = grid[nx, ny];
                if (nc != null && !nc.visited) list.Add(nc);
            }
        }
        return list;
    }

    private bool HasHeadConflict(List<List<Vector2Int>> plan)
    {
        List<(Vector2Int head, Vector2Int dir)> heads = new List<(Vector2Int, Vector2Int)>();

        foreach (var p in plan)
        {
            if (p.Count < 2) continue;
            Vector2Int head = p[p.Count - 1];
            Vector2Int prev = p[p.Count - 2];
            Vector2Int dir = head - prev;
            heads.Add((head, dir));
        }

        for (int i = 0; i < heads.Count; i++)
        {
            var a = heads[i];

            Vector2Int nextA = a.head + a.dir;

            for (int j = i + 1; j < heads.Count; j++)
            {
                var b = heads[j];
                Vector2Int nextB = b.head + b.dir;

                if (nextA == nextB)
                    return true;

                if (nextA == b.head && nextB == a.head)
                    return true;

                if (a.head == nextB && b.head == nextA)
                    return true;
            }
        }

        return false;
    }


    private Direction DirectionFromTo(Cell a, Cell b)
    {
        Vector2Int diff = new Vector2Int(b.x - a.x, b.y - a.y);
        foreach (var kv in dirOffsets)
            if (kv.Value == diff) return kv.Key;
        throw new Exception("Invalid DirectionFromTo");
    }

    private List<List<Vector2Int>> ExtractCorridorPaths()
    {
        Dictionary<Vector2Int, List<Vector2Int>> adj = new Dictionary<Vector2Int, List<Vector2Int>>();
        for (int x = 0; x < cols; x++)
            for (int y = 0; y < rows; y++)
            {
                Cell c = grid[x, y];
                Vector2Int key = new Vector2Int(x, y);
                adj[key] = new List<Vector2Int>();
                foreach (var kv in dirOffsets)
                {
                    if (!c.walls[kv.Key])
                    {
                        int nx = x + kv.Value.x;
                        int ny = y + kv.Value.y;
                        if (nx >= 0 && nx < cols && ny >= 0 && ny < rows)
                            adj[key].Add(new Vector2Int(nx, ny));
                    }
                }
            }

        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        List<List<Vector2Int>> corridors = new List<List<Vector2Int>>();

        var endpoints = adj.Keys.Where(k => adj[k].Count != 2).ToList();

        foreach (var ep in endpoints)
        {
            if (visited.Contains(ep)) continue;
            if (adj[ep].Count == 0)
            {
                visited.Add(ep);
                continue;
            }

            foreach (var neighbor in adj[ep])
            {
                List<Vector2Int> path = new List<Vector2Int>() { ep, neighbor };
                visited.Add(ep);
                visited.Add(neighbor);

                Vector2Int prev = ep;
                Vector2Int curr = neighbor;
                while (adj[curr].Count == 2)
                {
                    Vector2Int next = adj[curr].First(n => n != prev);
                    if (visited.Contains(next))
                    {
                        path.Add(next);
                        break;
                    }
                    path.Add(next);
                    visited.Add(next);
                    prev = curr;
                    curr = next;
                }
                corridors.Add(path);
            }
        }

        foreach (var kv in adj)
        {
            if (visited.Contains(kv.Key)) continue;

            Vector2Int startKey = kv.Key;
            List<Vector2Int> path = new List<Vector2Int>() { startKey };
            visited.Add(startKey);

            var neighbors = adj[startKey];
            if (neighbors.Count == 0) continue;

            Vector2Int prev = startKey;
            Vector2Int curr = neighbors[0];
            path.Add(curr);
            visited.Add(curr);

            while (curr != startKey)
            {
                var nextList = adj[curr].Where(n => n != prev).ToList();
                if (nextList.Count == 0) break;
                Vector2Int next = nextList[0];
                if (visited.Contains(next) && next != startKey)
                {
                    path.Add(next);
                    break;
                }
                path.Add(next);
                visited.Add(next);
                prev = curr;
                curr = next;
            }
            corridors.Add(path);
        }

        return corridors;
    }


    private List<List<Vector2Int>> PlanArrowsFromCorridorsAndFillers(List<List<Vector2Int>> corridors)
    {

        EnsureOccupiedArray();
        ClearOccupied();

        List<List<Vector2Int>> planned = new List<List<Vector2Int>>();

        var sorted = corridors.OrderByDescending(c => c.Count).ToList();

        foreach (var corridor in sorted)
        {
            int idx = 0;
            while (idx < corridor.Count)
            {
                int remaining = corridor.Count - idx;
                int take = remaining;
                if (remaining >= minLongArrowLength + 2)
                    take = rng.Next(minLongArrowLength, remaining + 1);

                var sub = corridor.Skip(idx).Take(take).ToList();

                while (sub.Count > 1 && SubpathOverlapsLocal(sub))
                    sub.RemoveAt(sub.Count - 1);

                if (sub.Count > 1)
                {
                    OrientPathTowardNearestEdge(sub);

                    MarkOccupiedLocal(sub);

                    planned.Add(new List<Vector2Int>(sub));
                }

                idx += take;
            }
        }

        List<Vector2Int> freeCells = new List<Vector2Int>();
        for (int x = 0; x < cols; x++)
            for (int y = 0; y < rows; y++)
                if (!occupied[x, y]) freeCells.Add(new Vector2Int(x, y));


        freeCells = freeCells.OrderBy(_ => rng.Next()).ToList();

        foreach (var cell in freeCells)
        {
            if (occupied[cell.x, cell.y]) continue;

            int targetLen = rng.Next(fillerLengthRange.x, fillerLengthRange.y + 1);
            var built = TryBuildShortPathSmart(cell, targetLen);
            if (built != null && built.Count > 1)
            {

                OrientPathTowardNearestEdge(built);
                MarkOccupiedLocal(built);
                planned.Add(built);
            }
            else
            {

                occupied[cell.x, cell.y] = true;
            }
        }

        return planned;
    }

    private void MarkOccupiedLocal(List<Vector2Int> sub)
    {
        foreach (var c in sub) occupied[c.x, c.y] = true;
    }

    private bool SubpathOverlapsLocal(List<Vector2Int> sub)
    {
        foreach (var c in sub)
            if (occupied[c.x, c.y]) return true;
        return false;
    }

    private void OrientPathTowardNearestEdge(List<Vector2Int> path)
    {
        if (path == null || path.Count < 2) return;

        Vector2Int a = path[0];
        Vector2Int b = path[path.Count - 1];
        int da = DistanceToEdge(a);
        int db = DistanceToEdge(b);

        if (da == db)
        {
            Vector2Int dirA = path[1] - path[0];
            Vector2Int dirB = path[path.Count - 1] - path[path.Count - 2];

            if (dirB.sqrMagnitude >= dirA.sqrMagnitude)
                return;
            else
                path.Reverse();
        }

    }

    private int DistanceToEdge(Vector2Int p)
    {
        int dx = Math.Min(p.x, cols - 1 - p.x);
        int dy = Math.Min(p.y, rows - 1 - p.y);
        return Math.Min(dx, dy);
    }

    private List<Vector2Int> TryBuildShortPathSmart(Vector2Int start, int targetLen)
    {
        List<Vector2Int> path = new List<Vector2Int>() { start };
        Vector2Int cur = start;
        for (int i = 1; i < targetLen; i++)
        {
            var neighbors = dirOffsets
                .Select(kv => new Vector2Int(cur.x + kv.Value.x, cur.y + kv.Value.y))
                .Where(p => p.x >= 0 && p.x < cols && p.y >= 0 && p.y < rows)
                .Where(p => !occupied[p.x, p.y] && !path.Contains(p))
                .ToList();

            if (neighbors.Count == 0) break;

            neighbors = neighbors.OrderBy(n => DistanceToEdge(n)).ToList();

            Vector2Int chosen = neighbors[0];
            if (neighbors.Count > 1 && rng.NextDouble() < 0.25)
                chosen = neighbors[rng.Next(Math.Min(2, neighbors.Count))];

            path.Add(chosen);
            cur = chosen;
        }
        return path;
    }


    private class ArrowSim
    {
        public List<Vector2Int> cells;
        public Vector2Int HeadDir => (cells.Count >= 2) ? (cells[cells.Count - 1] - cells[cells.Count - 2]) : Vector2Int.zero;
    }

    private bool IsSolvableSim(List<List<Vector2Int>> planned)
    {
        List<ArrowSim> sims = planned.Select(p => new ArrowSim { cells = new List<Vector2Int>(p) }).ToList();

        HashSet<Vector2Int> occ = new HashSet<Vector2Int>();
        HashSet<Vector2Int> heads = new HashSet<Vector2Int>();

        foreach (var s in sims)
        {
            foreach (var c in s.cells)
                occ.Add(c);

            heads.Add(s.cells.Last());
        }

        bool progress = true;
        int safety = sims.Count * 5 + 20;

        while (progress && sims.Count > 0 && safety-- > 0)
        {
            progress = false;
            heads.Clear();

            foreach (var s in sims)
                heads.Add(s.cells.Last());

            for (int i = sims.Count - 1; i >= 0; i--)
            {
                var s = sims[i];
                Vector2Int head = s.cells.Last();
                Vector2Int next = head + s.HeadDir;

                if (!IsInsideGrid(next))
                {
                    foreach (var c in s.cells) occ.Remove(c);
                    sims.RemoveAt(i);
                    progress = true;
                    continue;
                }

                if (heads.Contains(next))
                    continue;

                if (occ.Contains(next))
                    continue;

                foreach (var c in s.cells) occ.Remove(c);
                sims.RemoveAt(i);
                progress = true;
            }
        }

        return sims.Count == 0;
    }


    private bool IsInsideGrid(Vector2Int p)
    {
        return p.x >= 0 && p.x < cols && p.y >= 0 && p.y < rows;
    }


    private void InstantiatePlan(List<List<Vector2Int>> plan)
    {

        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);
        EnsureOccupiedArray();
        ClearOccupied();

        foreach (var path in plan)
        {

            MarkOccupiedLocal(path);


            var world = path.Select(p => GridToWorld(p)).ToList();

            var go = Instantiate(arrowPrefab, Vector3.zero, Quaternion.identity, transform);


            var controller = go.AddComponent<ArrowController>();
            controller.InitializeCellPath(path);

            var av = go.GetComponent<ArrowVisual>();
            if (av == null)
            {
                Debug.LogError("Arrow prefab missing ArrowVisual.");
                Destroy(go);
                continue;
            }
            av.Initialize(world);
        }
    }


    private void EnsureOccupiedArray()
    {
        if (occupied == null || occupied.GetLength(0) != cols || occupied.GetLength(1) != rows)
            occupied = new bool[cols, rows];
    }

    private void ClearOccupied()
    {
        for (int x = 0; x < cols; x++)
            for (int y = 0; y < rows; y++)
                occupied[x, y] = false;
    }


    private bool SubpathOverlaps(List<Vector2Int> sub)
    {
        foreach (var c in sub)
            if (occupied[c.x, c.y]) return true;
        return false;
    }

    private void MarkOccupied(List<Vector2Int> sub)
    {
        foreach (var c in sub)
            occupied[c.x, c.y] = true;
    }


    private void SpawnArrowFromCellPath(List<Vector2Int> path)
    {
        var worldPoints = path.Select(p => GridToWorld(p)).ToList();

        var go = Instantiate(arrowPrefab, Vector3.zero, Quaternion.identity, transform);
        var controller = go.AddComponent<ArrowController>();
        controller.InitializeCellPath(path);

        var av = go.GetComponent<ArrowVisual>();
        av.Initialize(worldPoints);
    }

    private Vector3 GridToWorld(Vector2Int p)
    {
        float totalWidth = (cols - 1) * cellSize;
        float totalHeight = (rows - 1) * cellSize;
        float offsetX = -totalWidth * 0.5f;
        float offsetY = -totalHeight * 0.5f;
        return new Vector3(offsetX + p.x * cellSize, offsetY + p.y * cellSize, 0f);
    }


    private List<Vector2Int> TryBuildShortPath(Vector2Int start, int targetLen)
    {
        List<Vector2Int> path = new List<Vector2Int>() { start };
        Vector2Int cur = start;
        for (int i = 1; i < targetLen; i++)
        {
            var neighbors = dirOffsets
                .Select(kv => new Vector2Int(cur.x + kv.Value.x, cur.y + kv.Value.y))
                .Where(p => p.x >= 0 && p.x < cols && p.y >= 0 && p.y < rows)
                .Where(p => !occupied[p.x, p.y] && !path.Contains(p))
                .ToList();
            if (neighbors.Count == 0) break;
            Vector2Int chosen = neighbors[rng.Next(neighbors.Count)];
            path.Add(chosen);
            cur = chosen;
        }
        return path;
    }
}
