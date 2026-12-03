using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Main Menu Objects")]
    public GameObject[] mainMenuObjects;

    [Header("Settings")]
    public GameObject settingsPanel;

    private void Start()
    {
        settingsPanel.SetActive(false);
    }

    public void Play()
    {
        SceneManager.LoadScene("StageSelection");
    }

    public void OpenSettings()
    {
        foreach(GameObject menuObject in mainMenuObjects)
        {
            menuObject.SetActive(false);
        }

        settingsPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        settingsPanel.SetActive(false);
        foreach(GameObject menuObject in mainMenuObjects)
        {
            menuObject.SetActive(true);
        }

        PlayerPrefs.Save();
    }

    public void ExitGame()
    {
        PlayerPrefs.Save();
        Application.Quit();
    }
}
