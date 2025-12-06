using UnityEngine;

public class GridDrawer : MonoBehaviour
{
    public float cellSize = 1f;
    public int width = 20;
    public int height = 20;
    public Material lineMaterial;
    public Color lineColor = new Color(0f, 1f, 0f, 0.2f);

    private void Start()
    {
        DrawGrid();
    }

    private void DrawGrid()
    {
        GameObject container = new GameObject("GridLines");
        container.transform.SetParent(transform);

        float offsetX = width * cellSize / 2f;
        float offsetY = height * cellSize / 2f;

        for (int i = 0; i <= width; i++)
        {
            Vector3 start = new Vector3(i * cellSize - offsetX, -offsetY, 100f);
            Vector3 end = new Vector3(i * cellSize - offsetX, height * cellSize - offsetY, 100f);
            CreateLine(start, end, container.transform);
        }

        for (int j = 0; j <= height; j++)
        {
            Vector3 start = new Vector3(-offsetX, j * cellSize - offsetY, 100f);
            Vector3 end = new Vector3(width * cellSize - offsetX, j * cellSize - offsetY, 100f);
            CreateLine(start, end, container.transform);
        }
    }


    private void CreateLine(Vector3 start, Vector3 end, Transform parent)
    {
        GameObject lineObj = new GameObject("GridLine");
        lineObj.transform.SetParent(parent);

        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
        lr.material = lineMaterial;
        lr.startColor = lr.endColor = lineColor;
        lr.startWidth = lr.endWidth = 0.02f;
        lr.useWorldSpace = true;
        lr.sortingLayerName = "Grid";
    }
}
