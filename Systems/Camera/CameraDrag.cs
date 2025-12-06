using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class CameraDrag : MonoBehaviour
{
    private Camera camera;

    private bool dragging = false;

    private Vector3 dragOrigin;

    private void Awake()
    {
        camera = GetComponent<Camera>();
    }

    private void Update()
    {
        //single frame when drag is started
        if(Input.GetMouseButtonDown(1))
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;
            dragging = true;
            dragOrigin = GetMousePosition;
        }
        //multiple frames when drag is happening
        if(Input.GetMouseButton(1))
        {
            if(!dragging) return;

            var mousePos = GetMousePosition;
            var diff = mousePos - transform.position;

            transform.position = dragOrigin - diff;
        }
        //single frame when drag is ended
        if(Input.GetMouseButtonUp(1))
        { 
            dragging = false;
        }
    }

    private Vector3 GetMousePosition => camera.ScreenToWorldPoint((Vector3)Mouse.current.position.ReadValue());
}
