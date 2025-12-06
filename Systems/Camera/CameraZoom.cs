using UnityEngine;
using UnityEngine.EventSystems;

public class CameraZoom : MonoBehaviour
{
    [Header("Zoom Settings")]
    public float zoomSpeed = 5f;
    public float minZoom = 2f;
    public float maxZoom = 20f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void Update()
    {
        //If over UI, ignore zoom
        if (EventSystem.current.IsPointerOverGameObject()) return;
        
        float scroll = Input.mouseScrollDelta.y;

        if (scroll != 0f)
        {
            Vector3 mouseWorldPosBeforeZoom = cam.ScreenToWorldPoint(Input.mousePosition);

            cam.orthographicSize = Mathf.Clamp(
                cam.orthographicSize - scroll * zoomSpeed,
                minZoom,
                maxZoom
            );

            Vector3 mouseWorldPosAfterZoom = cam.ScreenToWorldPoint(Input.mousePosition);
            Vector3 offset = mouseWorldPosBeforeZoom - mouseWorldPosAfterZoom;

            transform.position += offset;
        }
    }
}
