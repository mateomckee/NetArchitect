using TMPro;
using UnityEngine;

public class Tooltip : MonoBehaviour
{
    public static Tooltip instance;

    [SerializeField] private RectTransform panel;
    [SerializeField] private TMP_Text tooltipText;
    [SerializeField] private Canvas canvas;
    [SerializeField] private Vector2 offset = new Vector2(20f, -20f);

    private void Awake()
    {
        instance = this;
        Hide();
    }

    private void Update()
    {
        if (!panel.gameObject.activeSelf) return;

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            Input.mousePosition,
            canvas.worldCamera,
            out localPoint
        );

        panel.anchoredPosition = localPoint + offset;
    }

    public void Show(string content)
    {
        tooltipText.text = content;
        panel.SetAsLastSibling();
        panel.gameObject.SetActive(true);
    }

    public void Hide()
    {
        panel.gameObject.SetActive(false);
    }
}
