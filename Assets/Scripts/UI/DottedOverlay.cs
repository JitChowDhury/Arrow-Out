using UnityEngine;

[ExecuteAlways]
public class DottedOverlay : MonoBehaviour
{
    [Header("Grid Settings")]
    public int rows = 5;
    public int cols = 5;
    public float cellSize = 1f;

    [Header("Dot Settings")]
    public float dotRadius = 0.05f;
    public Color dotColor = new Color(0.8f, 0.9f, 1f, 0.2f);

    private Sprite dotSprite;

    void Start()
    {
        GenerateDots();
    }

    [ContextMenu("Generate Dots")]
    public void GenerateDots()
    {

        foreach (Transform child in transform)
            DestroyImmediate(child.gameObject);


        dotSprite = GenerateDotSprite();

        for (int x = 0; x <= cols; x++)
        {
            for (int y = 0; y <= rows; y++)
            {
                Vector3 pos = new Vector3(
                    x * cellSize - cols * cellSize / 2f,
                    y * cellSize - rows * cellSize / 2f,
                    0
                );

                GameObject dot = new GameObject($"Dot_{x}_{y}");
                dot.transform.SetParent(transform, false);
                dot.transform.localPosition = pos;

                var sr = dot.AddComponent<SpriteRenderer>();
                sr.sprite = dotSprite;
                sr.color = dotColor;
                sr.sortingLayerName = "Background";
                sr.sortingOrder = -3;
                sr.transform.localScale = Vector3.one * dotRadius * 10f;
            }
        }
    }

    private Sprite GenerateDotSprite()
    {
        int size = 16;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[size * size];
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                pixels[y * size + x] = dist < radius ? Color.white : Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        tex.filterMode = FilterMode.Point;

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
    }
}
