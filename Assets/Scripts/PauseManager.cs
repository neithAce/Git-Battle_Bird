using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject stageCompletePopUp;
    private bool isPaused = false;

    private void Start()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(gameOverPanel != null && gameOverPanel.activeSelf)
            {
                return;
            }

            if(stageCompletePopUp != null && stageCompletePopUp.activeSelf)
            {
                return;
            }

            if(isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPauseMusic();
        }

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.StopSpecialMusic();
            AudioManager.Instance.PlayMusic();
        }

        Time.timeScale = 1f;
        ApplyGameplayCursor();
    }

    private void ApplyGameplayCursor()
    {
        int controlMode = PlayerPrefs.GetInt("ControlMode", 0);
        if(controlMode == 1)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene("GameScene");
    }

    public void Home()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene("MainMenu");
    }
}
