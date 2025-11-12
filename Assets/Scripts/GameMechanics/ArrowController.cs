using UnityEngine;
using System.Collections;

public class ArrowController : MonoBehaviour
{
    [SerializeField] private int gridX, gridY;
    [SerializeField] private Vector2Int direction;
    [SerializeField] private Color blockedColor = Color.red;
    private GridManager grid;
    private SpriteRenderer sr;
    private AudioSource audioSource;

    private Color baseColor;

    [Header("Effects")]
    [SerializeField] private GameObject clearParticlePrefab;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip successClip;
    [SerializeField] private AudioClip blockedClip;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
        audioSource = GetComponent<AudioSource>();
        if (!audioSource)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void SetUp(GridManager gm, int x, int y, Vector2Int dir)
    {
        grid = gm;
        gridX = x;
        gridY = y;
        direction = dir;
        transform.position = grid.CellToWorld(x, y);

        // Rotate based on direction
        if (dir == Vector2Int.up) transform.rotation = Quaternion.Euler(0, 0, 0);
        if (dir == Vector2Int.right) transform.rotation = Quaternion.Euler(0, 0, -90);
        if (dir == Vector2Int.down) transform.rotation = Quaternion.Euler(0, 0, 180);
        if (dir == Vector2Int.left) transform.rotation = Quaternion.Euler(0, 0, 90);
    }

    void OnMouseDown()
    {

        TryClear();
    }

    void TryClear()
    {
        if (grid == null) return;

        bool isClear = grid.IsPathClear(gridX, gridY, direction);

        if (isClear)
        {
            grid.ClearCell(gridX, gridY);

            if (clearParticlePrefab)
                Instantiate(clearParticlePrefab, transform.position, Quaternion.identity);

            PlaySound(successClip);
            StartCoroutine(ClearAnimation());
            LevelManager.Instance.OnArrowCleared();
        }
        else
        {
            PlaySound(blockedClip);
            StartCoroutine(FlashBlocked());
        }
    }

    IEnumerator ClearAnimation()
    {
        Vector3 targetPos = transform.position + new Vector3(direction.x, direction.y, 0) * 3f;
        float t = 0;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(transform.position, targetPos, t / 0.3f);
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, t / 0.3f);
            yield return null;
        }
        Destroy(gameObject);
    }

    IEnumerator FlashBlocked()
    {
        sr.color = blockedColor;
        yield return new WaitForSeconds(0.3f);
        sr.color = baseColor;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;
        audioSource.PlayOneShot(clip);
    }
}
