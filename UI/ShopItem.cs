using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ShopItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Data")]
    [SerializeField] private NodeData node;

    [Header("UI")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private Image icon;
    [SerializeField] private Color defaultColor = Color.white;
    [SerializeField] private Color highlightColor;

    private void Awake()
    {
        nameText.text = node.nodeName;
        priceText.text = "$" + node.buyPrice.ToString();
        icon.sprite = node.icon;
    }

    public void OnClick() {
        bool success = NodeManager.Instance.TryBuyNode(node);
        if(!success)
        {
            //flash red or some visual cue
        }
    }

    public void OnPointerEnter(PointerEventData eventData) {
        icon.color = highlightColor;
    }
    public void OnPointerExit(PointerEventData eventData) {
        icon.color = defaultColor;
    }

    public void ShowTooltip() {
        Tooltip.instance?.Show(node.description);
    }

    public void HideTooltip() {
        Tooltip.instance?.Hide();
    }
}
