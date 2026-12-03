using UnityEngine;
using UnityEngine.InputSystem;

public class LineRenderControler : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public RectTransform[] points;
    public bool isDraggingByMouse;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    public void SetPoints(RectTransform[] NodePoints, bool isDraggingByMouse = false)
    {
        points = NodePoints;
        if (!isDraggingByMouse)
        {
            lineRenderer.positionCount = points.Length;
        }
        else
        {
            lineRenderer.positionCount = points.Length + 1;
        }
        this.isDraggingByMouse = isDraggingByMouse;

    }

    void Update()
    {
        if (isDraggingByMouse == true)
        {
            Vector3 mousePos = Mouse.current.position.value;
            mousePos.z = Camera.main.nearClipPlane + 5f;
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
            lineRenderer.SetPositions(new Vector3[] { points[0].position, worldPos });
        }


        for (int i = 0; i < points.Length; i++) // might be bit heavy on performance idk tho
        {
            lineRenderer.SetPosition(i, points[i].position);
        }
    }
}
