using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private ClassData playerClass;

    [Header("Debug")]
    [SerializeField] private ClassData defaultClass;

    [Header("UI Game Info Buttons")]
    private string rawTimeString;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text classText;

    [Header("UI View Buttons")]
    [SerializeField] private TMP_Text showGridButtonText;
    [SerializeField] private TMP_Text showAlertsButtonText;
    [SerializeField] private TMP_Text showTrafficButtonText;
    [SerializeField] private TMP_Text showThreatButtonText;

    private bool toggleGrid = false;
    private bool toggleAlerts = true;
    private bool toggleTrafficView = false;
    private bool toggleThreatView = false;

    [Header("UI Metrics Text")]
    [SerializeField] private TMP_Text moneyText;

    [Header("UI Time Buttons")]
    [SerializeField] private Image pauseButtonBG;
    [SerializeField] private Image normalButtonBG;
    [SerializeField] private Image doubleButtonBG;

    private float startTime;
    private float nextUpdate = 0f;

    [SerializeField] private GameObject gridDrawerObject;

    public enum TimeState { Paused, Normal, Double }
    private TimeState currentTimeState;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        startTime = Time.realtimeSinceStartup;

        //for testing purposes, default case
        if(PlayerClassData.selectedClass == null) PlayerClassData.selectedClass = defaultClass;

        playerClass = PlayerClassData.selectedClass;

        classText.text = $"class: {playerClass.className}";
        classText.color = playerClass.classColor;

        //Initialize the time text
        UpdateTimeDisplay();

        Terminal.Instance.Print("Hello, world!", "System");
    }

    private void Update() {
        // Only update display once per second
        if (Time.unscaledTime >= nextUpdate)
        {
            UpdateTimeDisplay();
            nextUpdate = Time.unscaledTime + 1f;
        }
    }

    //View Buttons
    public void ToggleGrid() {
        toggleGrid = !toggleGrid;

        gridDrawerObject.SetActive(toggleGrid);
        showGridButtonText.text = toggleGrid ? "[X] show_grid" : "[-] show_grid";
    }
    public void ToggleAlerts() {
        toggleAlerts = !toggleAlerts;

        showAlertsButtonText.text = toggleAlerts ? "[X] show_alerts" : "[-] show_alerts";
    }
    public void ToggleTrafficView() {
        toggleTrafficView = !toggleTrafficView;

        showTrafficButtonText.text = toggleTrafficView ? "[X] traffic_view" : "[-] traffic_view";
    }
    public void ToggleThreatView() {
        toggleThreatView = !toggleThreatView;

        showThreatButtonText.text = toggleThreatView ? "[X] threat_view" : "[-] threat_view";
    }

    //Time Buttons
    public void OnPauseClicked() {
        SetTimeState(TimeState.Paused);
    }

    public void OnNormalTimeClicked() {
        SetTimeState(TimeState.Normal);
    }

    public void OnDoubleTimeClicked() {
        SetTimeState(TimeState.Double);
    }

    public void SetTimeState(TimeState state)
    {
        currentTimeState = state;

        switch (state)
        {
            case TimeState.Paused:
                Time.timeScale = 0f;
                break;
            case TimeState.Normal:
                Time.timeScale = 1f;
                break;
            case TimeState.Double:
                Time.timeScale = 2f;
                break;
        }
    }

    private void UpdateTimeDisplay()
    {
        float t = Time.realtimeSinceStartup - startTime;
        int hours = Mathf.FloorToInt(t / 3600);
        int minutes = Mathf.FloorToInt((t % 3600) / 60);
        int seconds = Mathf.FloorToInt(t % 60);
        rawTimeString = $"{hours:00}:{minutes:00}:{seconds:00}s";
        timeText.text = $"time_elapsed:\n{rawTimeString}";
    }

    // Optional helper methods if needed elsewhere
    public float GetElapsedRealTime() => Time.realtimeSinceStartup - startTime;
    public string GetFormattedRealTime() => rawTimeString;

    private void UpdateMoneyDisplay(float newMoney) {
        moneyText.text = $"usd: {newMoney.ToString("C")}";
    }
}
