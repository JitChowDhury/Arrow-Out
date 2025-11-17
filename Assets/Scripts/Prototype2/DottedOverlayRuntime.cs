using UnityEngine;

public class DottedOverlayRuntime : MonoBehaviour
{
    [Header("Dot Settings")]
    public float dotRadius = 0.06f;
    public Color dotColor = new Color(0.8f, 0.9f, 1f, 0.15f);

    private Sprite dotSprite;
    private BoardGenerator board;

    void Update()
    {
        if (board == null)
            board = BoardGenerator.Instance;
    }

    public void BuildDots()
    {
        if (board == null) return;

        foreach (Transform child in transform)
            DestroyImmediate(child.gameObject);

        dotSprite = GenerateDotSprite();

        int rows = board.rows;
        int cols = board.cols;

        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Vector3 pos = board.GridToWorldPublic(new Vector2Int(x, y));

                GameObject dot = new GameObject($"Dot_{x}_{y}");
                dot.transform.SetParent(transform, false);
                dot.transform.position = pos;

                var sr = dot.AddComponent<SpriteRenderer>();
                sr.sprite = dotSprite;
                sr.color = dotColor;
                sr.sortingOrder = -3;

                dot.transform.localScale = Vector3.one * dotRadius;
            }
        }

        Debug.Log($"DottedOverlayRuntime: Generated {cols * rows} dots.");
    }

    Sprite GenerateDotSprite()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pix = new Color[size * size];

        Vector2 c = new Vector2(size / 2f, size / 2f);
        float r = size * 0.3f;

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                pix[y * size + x] = Vector2.Distance(new Vector2(x, y), c) < r ? Color.white : Color.clear;

        tex.SetPixels(pix);
        tex.Apply();
        tex.filterMode = FilterMode.Point;

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
    }

    public void SetVisible(bool visible)
    {

        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(visible);
    }
}
