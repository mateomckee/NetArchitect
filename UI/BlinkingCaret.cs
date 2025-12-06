using TMPro;
using UnityEngine;
using System.Collections;

public class BlinkingCaret : MonoBehaviour
{
    private TMP_Text targetText;
    private string baseText = "";
    private Coroutine caretRoutine;
    private string caretSymbol = "_";
    public float blinkSpeed = 0.5f;

    private void Awake()
    {
        if (targetText == null) targetText = GetComponent<TMP_Text>();
    }

    public void StartCaret(TMP_Text target)
    {
        StopCaret();

        targetText = target;
        baseText = target.text;
        caretRoutine = StartCoroutine(Blink());
    }

    public void StopCaret()
    {
        if (caretRoutine != null)
            StopCoroutine(caretRoutine);

        if (targetText != null)
            targetText.text = baseText;

        caretRoutine = null;
    }

    private IEnumerator Blink()
    {
        while (true)
        {
            targetText.text = baseText + caretSymbol;
            yield return new WaitForSeconds(blinkSpeed);
            targetText.text = baseText;
            yield return new WaitForSeconds(blinkSpeed);
        }
    }
}
