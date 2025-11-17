using UnityEngine;


public class GridToggle : MonoBehaviour
{
    public GridLinesRuntime gridLines;
    public DottedOverlayRuntime dotted;

    [Tooltip("If true the grid is shown initially, otherwise dotted is shown.")]
    public bool initialGridVisible = false;

    private bool gridVisible;

    void Start()
    {
        gridVisible = initialGridVisible;
        Apply();
    }

    public void Toggle()
    {
        gridVisible = !gridVisible;
        Apply();
    }

    public void Apply()
    {
        if (gridLines != null) gridLines.SetVisible(gridVisible);
        if (dotted != null) dotted.SetVisible(!gridVisible);
    }

    public void SetGridVisible(bool visible)
    {
        gridVisible = visible;
        Apply();
    }
}
