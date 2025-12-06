using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class HighlightableText : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private TMP_Text textToBlink;
    public BlinkingCaret caret;

    private Color defaultColor = Color.white;
    private Color highlightColor = new Color(0f, 1f, 0f); // Bright green

    private void Awake()
    {
        if (textToBlink == null) textToBlink = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        if(IsMouseOver()) HandleMouseEnter();
        else HandleMouseExit();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        HandleMouseEnter();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HandleMouseExit();
    }

    private void HandleMouseEnter()
    {
        caret.StartCaret(textToBlink);
        textToBlink.color = highlightColor;
    }

    private void HandleMouseExit()
    {
        caret.StopCaret();
        textToBlink.color = defaultColor;
    }

    //IsMouseOver
    private bool IsMouseOver()
    {
        if (!gameObject.activeInHierarchy) return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (RaycastResult result in results)
        {
            if (result.gameObject == gameObject)
                return true;
        }

        return false;
    }
}
