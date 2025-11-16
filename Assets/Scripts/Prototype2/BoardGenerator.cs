using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// BoardGenerator: generates a DFS maze, extracts corridor paths and spawns Arrow prefabs automatically at Start.
/// </summary>
public class BoardGenerator : MonoBehaviour
{
    // ============================================================
    // SINGLETON (required by ArrowController + ArrowMover)
    // ============================================================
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

    private Cell[,] grid;
    private System.Random rng;

    private bool[,] occupied;

    private void Start()
    {
        Instance = this;
        rng = new System.Random();
        // LevelManager will call GenerateBoard() - but initializing rng here is still good
    }


    // ============================================================
    // PUBLIC GRID FUNCTION FOR OTHER SCRIPTS
    // ============================================================
    public Vector3 GridToWorldPublic(Vector2Int p)
    {
        return GridToWorld(p);
    }

    // ============================================================
    // MAIN BOARD GENERATION
    // ============================================================
    public void GenerateBoard()
    {
        // Defensive — ensure RNG exists even if Start() hasn't run yet
        if (rng == null) rng = new System.Random();

        // Reset internal state
        grid = null;
        occupied = null;

        transform.position = Vector3.zero;
        CreateGrid();
        GenerateMazeDFS();
        var corridors = ExtractCorridorPaths();
        SpawnArrowsFromCorridors(corridors);
        FillRemainingCellsWithShortArrows();
    }

    // ============================================================
    // GRID + MAZE CLASSES
    // ============================================================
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

    // ============================================================
    // GRID CREATION + MAZE DFS
    // ============================================================
    private void CreateGrid()
    {
        grid = new Cell[cols, rows];
        for (int x = 0; x < cols; x++)
            for (int y = 0; y < rows; y++)
                grid[x, y] = new Cell(x, y);
    }

    private void GenerateMazeDFS()
    {
        // Defensive sanity checks
        if (grid == null)
        {
            Debug.LogError("GenerateMazeDFS called but grid is null. Aborting generation.");
            return;
        }

        // ensure rng present
        if (rng == null) rng = new System.Random();

        Stack<Cell> stack = new Stack<Cell>();
        Cell start = grid[0, 0];
        start.visited = true;
        stack.Push(start);

        while (stack.Count > 0)
        {
            Cell current = stack.Pop();
            var neighbors = GetUnvisitedNeighbors(current);

            // neighbors should be a non-null list; defensive check
            if (neighbors == null || neighbors.Count == 0)
                continue;

            stack.Push(current);

            // pick a random neighbor – rng guaranteed non-null
            int idx = rng.Next(0, neighbors.Count);
            var next = neighbors[idx];

            if (next == null)
            {
                // defensive fallback: skip this neighbor if somehow null
                continue;
            }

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
                var neighborCell = grid[nx, ny];
                if (neighborCell != null && !neighborCell.visited)
                    list.Add(neighborCell);
            }
        }
        return list;
    }

    private Direction DirectionFromTo(Cell a, Cell b)
    {
        Vector2Int diff = new Vector2Int(b.x - a.x, b.y - a.y);
        foreach (var kv in dirOffsets)
            if (kv.Value == diff) return kv.Key;

        throw new Exception("Invalid DirectionFromTo");
    }

    // ============================================================
    // CORRIDOR EXTRACTION
    // ============================================================
    private List<List<Vector2Int>> ExtractCorridorPaths()
    {
        Dictionary<Vector2Int, List<Vector2Int>> adj = new Dictionary<Vector2Int, List<Vector2Int>>();

        for (int x = 0; x < cols; x++)
        {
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

    // ============================================================
    // SPAWN ARROWS FROM CORRIDORS
    // ============================================================
    private void EnsureOccupiedArray()
    {
        if (occupied == null ||
            occupied.GetLength(0) != cols ||
            occupied.GetLength(1) != rows)
            occupied = new bool[cols, rows];
    }

    private void SpawnArrowsFromCorridors(List<List<Vector2Int>> corridors)
    {
        EnsureOccupiedArray();

        var sorted = corridors.OrderByDescending(c => c.Count).ToList();

        foreach (var corridor in sorted)
        {
            int index = 0;

            while (index < corridor.Count)
            {
                int remaining = corridor.Count - index;
                int take = remaining;

                if (remaining >= minLongArrowLength + 2)
                    take = rng.Next(minLongArrowLength, remaining + 1);

                var sub = corridor.Skip(index).Take(take).ToList();

                while (sub.Count > 1 && SubpathOverlaps(sub))
                    sub.RemoveAt(sub.Count - 1);

                if (sub.Count > 1)
                {
                    MarkOccupied(sub);
                    SpawnArrowFromCellPath(sub);
                }

                index += take;
            }
        }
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

        // Add ArrowController + initialize cell path
        var controller = go.AddComponent<ArrowController>();
        controller.InitializeCellPath(path);

        // Build visuals
        var av = go.GetComponent<ArrowVisual>();
        av.Initialize(worldPoints);
    }

    // ============================================================
    // CELL → WORLD POSITION
    // ============================================================
    private Vector3 GridToWorld(Vector2Int p)
    {
        float totalWidth = (cols - 1) * cellSize;
        float totalHeight = (rows - 1) * cellSize;

        float offsetX = -totalWidth * 0.5f;
        float offsetY = -totalHeight * 0.5f;

        return new Vector3(offsetX + p.x * cellSize, offsetY + p.y * cellSize, 0f);
    }

    // ============================================================
    // FILL REMAINING CELLS WITH SMALL ARROWS
    // ============================================================
    private void FillRemainingCellsWithShortArrows()
    {
        EnsureOccupiedArray();

        List<Vector2Int> free = new List<Vector2Int>();

        for (int x = 0; x < cols; x++)
            for (int y = 0; y < rows; y++)
                if (!occupied[x, y]) free.Add(new Vector2Int(x, y));

        free = free.OrderBy(_ => rng.Next()).ToList();

        foreach (var cell in free)
        {
            if (occupied[cell.x, cell.y]) continue;

            int targetLen = rng.Next(fillerLengthRange.x, fillerLengthRange.y + 1);

            var built = TryBuildShortPath(cell, targetLen);

            if (built != null && built.Count > 1)
            {
                MarkOccupied(built);
                SpawnArrowFromCellPath(built);
            }
            else
            {
                occupied[cell.x, cell.y] = true;
            }
        }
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

            Vector2Int chosen;

            if (path.Count >= 2)
            {
                Vector2Int prev = path[path.Count - 2];
                Vector2Int forward = cur - prev;

                var straight = neighbors.FirstOrDefault(n => n - cur == forward);
                if (straight != default(Vector2Int))
                    chosen = straight;
                else
                    chosen = neighbors[rng.Next(neighbors.Count)];
            }
            else
            {
                chosen = neighbors[rng.Next(neighbors.Count)];
            }

            path.Add(chosen);
            cur = chosen;
        }

        return path;
    }
}
