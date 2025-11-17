using System.Collections.Generic;
using UnityEngine;

public static class ArrowRegistry
{
    private static HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();
    private static HashSet<Vector2Int> heads = new HashSet<Vector2Int>();


    public static void RegisterBody(Vector2Int c) => occupied.Add(c);
    public static void RegisterBody(List<Vector2Int> cells)
    {
        foreach (var c in cells) occupied.Add(c);
    }

    public static void UnregisterBody(Vector2Int c) => occupied.Remove(c);
    public static void UnregisterBody(List<Vector2Int> cells)
    {
        foreach (var c in cells) occupied.Remove(c);
    }

    public static bool IsBody(Vector2Int c) => occupied.Contains(c);


    public static void RegisterHead(Vector2Int c) => heads.Add(c);
    public static void UnregisterHead(Vector2Int c) => heads.Remove(c);

    public static bool IsHead(Vector2Int c) => heads.Contains(c);

    public static void UpdateHead(Vector2Int oldHead, Vector2Int newHead)
    {
        heads.Remove(oldHead);
        heads.Add(newHead);
    }


    public static void ClearAll()
    {
        occupied.Clear();
        heads.Clear();
    }
}
