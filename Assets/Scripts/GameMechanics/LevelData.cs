using UnityEngine;

[System.Serializable]
public class ArrowPolyline
{
    public Vector2[] points;   // polyline vertices in local space
}

[System.Serializable]
public class LevelData
{
    public string levelName;
    public float timeLimit = 30f;

    public ArrowPolyline[] arrows; // list of full polyline arrows
}
