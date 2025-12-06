using System;
using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class TypewriterEffect : MonoBehaviour
{
    private TMP_Text textBox;

    private HighlightableText highlightableText;

    [Header("Typing Settings")]
    public string outputText;
    public float typeDelay = 0.05f;
    public bool usesStaticText = true;

    private Coroutine typingCoroutine;

    private void Awake()
    {
        highlightableText = GetComponent<HighlightableText>();
        textBox = GetComponent<TMP_Text>();

        if(usesStaticText) {
            outputText = textBox.text;
        }
    }

    public void SetTextAndAnimate(string newOutputText) {
        outputText = newOutputText;
        StartEffect();
    }

    private void OnEnable() {
        StartEffect();
    }

    public void StartEffect()
    {
        if(highlightableText != null) highlightableText.enabled = false;
            
            StartTyping(outputText, () => {
                if(highlightableText != null) highlightableText.enabled = true;
            });
    }

    /// <summary>
    /// Starts typing the specified message, replacing any current text.
    /// Optional: provide an onComplete callback.
    /// </summary>
    public void StartTyping(string message, Action onComplete = null)
    {
        outputText = message;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(onComplete));

    }

    private IEnumerator TypeText(Action onComplete = null)
    {
        textBox.text = "";

        foreach (char c in outputText)
        {
            textBox.text += c;
            yield return new WaitForSeconds(typeDelay);
        }

        onComplete?.Invoke();
    }

    /// <summary>
    /// Immediately completes the typing effect and shows the full message.
    /// </summary>
    public void SetTextImmediately(string message)
    {
        StopTyping();
        outputText = message;
        textBox.text = outputText;
    }

    /// <summary>
    /// Stops the typing animation, if active.
    /// </summary>
    public void StopTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
    }
}
