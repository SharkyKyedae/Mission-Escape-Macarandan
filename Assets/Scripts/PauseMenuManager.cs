
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using DG.Tweening;

public class PauseMenuManager : MonoBehaviour
{
    public UIPanelAnimation pausePanel;
    public UIPanelAnimation pauseOptionsPanel;

    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 1f;

        pausePanel.gameObject.SetActive(false);
        pauseOptionsPanel.gameObject.SetActive(false);

        LockCursor();
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                if (pauseOptionsPanel.gameObject.activeSelf)
                {
                    BackToPauseMenu();
                }
                else
                {
                    ResumeGame();
                }
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (isPaused) return;

        Debug.Log("PAUSE GAME CALLED!");

        isPaused = true;
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        pausePanel.ShowPanel();
    }

    public void ResumeGame()
    {
        Debug.Log("RESUME BUTTON CLICKED!");

        isPaused = false;
        Time.timeScale = 1f;

        if (pauseOptionsPanel != null &&
            pauseOptionsPanel.gameObject.activeSelf)
        {
            pauseOptionsPanel.HidePanel();
        }

        if (pausePanel != null &&
            pausePanel.gameObject.activeSelf)
        {
            pausePanel.HidePanel();
        }

        LockCursor();
    }

    public void OpenPauseOptions()
    {
        Debug.Log("OPTIONS BUTTON CLICKED!");

        if (pausePanel != null &&
            pausePanel.gameObject.activeSelf)
        {
            pausePanel.HidePanel();
        }

        if (pauseOptionsPanel != null)
        {
            pauseOptionsPanel.ShowPanel();
        }
    }

    public void BackToPauseMenu()
    {
        Debug.Log("BACK BUTTON CLICKED!");

        if (pauseOptionsPanel != null &&
            pauseOptionsPanel.gameObject.activeSelf)
        {
            pauseOptionsPanel.HidePanel();
        }

        if (pausePanel != null)
        {
            pausePanel.ShowPanel();
        }
    }

    public void RestartGame()
    {
        Debug.Log("RESTART BUTTON CLICKED!");

        Time.timeScale = 1f;
        isPaused = false;

        KillPanelTweens();

        LockCursor();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Debug.Log("RETURNING TO MAIN MENU!");

        Time.timeScale = 1f;
        isPaused = false;

        KillPanelTweens();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("MainMenu");
    }

    private void KillPanelTweens()
    {
        if (pausePanel != null)
        {
            pausePanel.transform.DOKill();
        }

        if (pauseOptionsPanel != null)
        {
            pauseOptionsPanel.transform.DOKill();
        }
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
