using System.Collections.Generic;
using UnityEngine;

public static class ArrowRegistry
{
    // Stores which grid cells are blocked by arrows
    private static HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();

    // Register full body of an arrow
    public static void RegisterArrowCells(List<Vector2Int> cells)
    {
        foreach (var c in cells)
            occupiedCells.Add(c);
    }

    public static void UnregisterArrowCells(List<Vector2Int> cells)
    {
        foreach (var c in cells)
            occupiedCells.Remove(c);
    }
    public static void ClearAll()
    {
        occupiedCells.Clear();
    }


    // Check if a given cell is occupied
    public static bool IsCellOccupied(Vector2Int cell)
    {
        return occupiedCells.Contains(cell);
    }
}
