using UnityEngine;

public class ArrowClickInput : MonoBehaviour
{
    Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            CheckClick(Input.mousePosition);
    }

    void CheckClick(Vector3 screenPos)
    {
        Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);

        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, 0.1f);

        if (hit.collider == null)
            return;

        ArrowController arrow = hit.collider.GetComponentInParent<ArrowController>();
        if (arrow != null)
            arrow.OnClicked();
    }
}
