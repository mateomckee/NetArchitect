using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ClassInfoPanel : MonoBehaviour
{
    private ClassData currentClass;

    [SerializeField] private TMP_Text classNameText;
    [SerializeField] private TMP_Text classQuoteText;
    [SerializeField] private TMP_Text classDescriptionText;
    [SerializeField] private TMP_Text attributesText;

    private TypewriterEffect classNameTextEffect;
    private TypewriterEffect classQuoteTextEffect;
    private TypewriterEffect classDescriptionTextEffect;
    private TypewriterEffect attributesTextEffect;

    [SerializeField] private RectTransform perkIconHolder1;
    [SerializeField] private RectTransform perkIconHolder2;
    [SerializeField] private RectTransform tradeoffIconHolder1;

    private Image perkIconImage1;
    private Image perkIconImage2;
    private Image tradeoffIconImage1;

    private void Awake() {
        classNameTextEffect = classNameText.GetComponent<TypewriterEffect>();
        classQuoteTextEffect = classQuoteText.GetComponent<TypewriterEffect>();
        classDescriptionTextEffect = classDescriptionText.GetComponent<TypewriterEffect>();
        attributesTextEffect = attributesText.GetComponent<TypewriterEffect>();

        perkIconImage1 = perkIconHolder1.GetComponent<Image>();
        perkIconImage2 = perkIconHolder2.GetComponent<Image>();
        tradeoffIconImage1 = tradeoffIconHolder1.GetComponent<Image>();
    }

    public void LoadClassInfoUI(ClassData classData) {
        if(classData == currentClass) return;

        if(classData == null)
        {
            classNameTextEffect.SetTextAndAnimate("class: null");
            classNameText.color = Color.white;

            classQuoteText.text = "";
            classDescriptionText.text = "";

            attributesText.text = "";
        }
        else
        {
            classNameTextEffect.SetTextAndAnimate("class: " + classData.className);
            classNameText.color = classData.classColor;

            classQuoteTextEffect.SetTextAndAnimate(classData.quote);
            classDescriptionTextEffect.SetTextAndAnimate(classData.description);

            attributesTextEffect.SetTextAndAnimate("attributes:");

            perkIconImage1.sprite = classData.perks[0].perkIcon;
            perkIconImage2.sprite = classData.perks[1].perkIcon;
            tradeoffIconImage1.sprite = classData.tradeoffs[0].tradeoffIcon;
        }

        currentClass = classData;
    }

    public void TooltipPerk1() {
        if(currentClass == null) return;

        var currentPerk1 = currentClass.perks[0];
        string tooltipPerk1 = $"{currentPerk1.perkName}:\n{currentPerk1.description}";
        Tooltip.instance?.Show(tooltipPerk1);
    }
    public void TooltipPerk2() {
        if(currentClass == null) return;

        var currentPerk1 = currentClass.perks[1];
        string tooltipPerk1 = $"{currentPerk1.perkName}:\n{currentPerk1.description}";
        Tooltip.instance?.Show(tooltipPerk1);
    }
    public void TooltipTradeoff1() {
        if(currentClass == null) return;

        var currentTradeoff1 = currentClass.tradeoffs[0];
        string tooltipTradeoff1 = $"{currentTradeoff1.tradeoffName}:\n{currentTradeoff1.description}";
        Tooltip.instance?.Show(tooltipTradeoff1);
    }
    public void TooltipHide() {
        Tooltip.instance?.Hide();
    }
}
