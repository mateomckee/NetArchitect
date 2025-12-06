using UnityEngine;
using UnityEngine.EventSystems;

public class TerminalResizer : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    public RectTransform terminalPanel;
    public float minHeight = 100f;
    public float maxHeight = 600f;

    private Vector2 startMousePosition;
    private float startHeight;

    public void OnBeginDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            terminalPanel,
            eventData.position,
            eventData.pressEventCamera,
            out startMousePosition
        );

        startHeight = terminalPanel.sizeDelta.y;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 currentMousePosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            terminalPanel,
            eventData.position,
            eventData.pressEventCamera,
            out currentMousePosition
        );

        float diffY = currentMousePosition.y - startMousePosition.y;
        float newHeight = Mathf.Clamp(startHeight + diffY, minHeight, maxHeight);

        terminalPanel.sizeDelta = new Vector2(terminalPanel.sizeDelta.x, newHeight);
    }
}
