using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Terminal : MonoBehaviour
{
    public static Terminal Instance;

    private TMP_Text terminalText;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Settings")]
    public int maxLines = 23;

    private Queue<string> lineBuffer = new Queue<string>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        terminalText = GetComponent<TMP_Text>();
    }

    public void Print(string log, string hostName, Color? color = null)
    {
        Color32 lineColor = color ?? Color.white;
        string lineColorHex = ColorUtility.ToHtmlStringRGB(lineColor);

        string newLine = $"<color=#{lineColorHex}>[{GameManager.Instance.GetFormattedRealTime()}] {hostName}: {log}</color>";

        lineBuffer.Enqueue(newLine);

        if (lineBuffer.Count > maxLines)
            lineBuffer.Dequeue(); // Remove top line

        terminalText.text = string.Join("\n", lineBuffer);

        // Scroll to bottom
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }
}

