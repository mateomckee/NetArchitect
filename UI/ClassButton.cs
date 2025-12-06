using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClassButton : MonoBehaviour
{
    public MenuManager menuManager;

    public ClassData classData;

    [SerializeField] private TMP_Text classButtonText;

    private TypewriterEffect tp;

    private void Awake() {
        tp = classButtonText.gameObject.GetComponent<TypewriterEffect>();
        tp.SetTextAndAnimate("> " + classData.className);
    }

    public void OnMouseEnter()
    {
        menuManager.LoadClassInfoUI(classData);
    }

    public void OnClick()
    {
        menuManager.LoadGame(classData);
    }
}
