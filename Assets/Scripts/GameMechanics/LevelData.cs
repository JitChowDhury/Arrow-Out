using UnityEngine;

[System.Serializable]
public class LevelData
{
    public string levelName;
    public float timeLimit = 30f;

    [System.Serializable]
    public struct ArrowData
    {
        public int x;
        public int y;
        public Vector2Int direction;
    }

    public ArrowData[] arrows;
}
