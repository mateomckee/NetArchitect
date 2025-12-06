using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using BrewedInk.CRT;

public class MenuManager : MonoBehaviour
{
    public CRTCameraBehaviour crtCamera;
    [SerializeField] private float animationDuration = 0.75f;

    public GameObject mainMenuObject;
    public GameObject classMenuObject;

    public ClassInfoPanel classInfoPanel;

    private void Awake() {
        BackToMainMenu();
    }

    public void LoadClassInfoUI(ClassData classData) {
        classInfoPanel.LoadClassInfoUI(classData);
    }

    private bool loadingGame = false;
    public void LoadGame(ClassData selectedClass)
    {
        if(loadingGame) return;
        loadingGame = true;

        //KEY step, select player class
        PlayerClassData.selectedClass = selectedClass;
        Debug.Log($"Player selected the {selectedClass.className} class");

        if (crtCamera != null)
        {
            StartCoroutine(AnimateCRTAndLoad());
        }
        else
        {
            SceneManager.LoadScene("MainScene");
        }
    }

    public void OnStartGameClicked()
    {
        mainMenuObject.SetActive(false);
        classMenuObject.SetActive(true);
    }

    public void OnHowToPlayClicked()
    {
        Debug.Log("How To Play clicked.");
    }

    public void OnSettingsClicked()
    {
        Debug.Log("Settings clicked.");
    }

    public void OnQuitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    //For any return to main menu logic
    public void BackToMainMenu()
    {
        classMenuObject.SetActive(false);
        mainMenuObject.SetActive(true);
    }

    //

    private IEnumerator AnimateCRTAndLoad()
    {
        float timer = 0f;
        int startValue = 0;
        int endValue = 100;

        while (timer < animationDuration)
        {
            float t = timer / animationDuration;
            crtCamera.data.pixelationAmount = (int)Mathf.Lerp(startValue, endValue, t);
            timer += Time.deltaTime;
            yield return null;
        }

        crtCamera.data.pixelationAmount = endValue; // ensure final value is exact

        SceneManager.LoadScene("MainScene");
    }
}
