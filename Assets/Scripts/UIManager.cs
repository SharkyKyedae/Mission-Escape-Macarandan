
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    public UIPanelAnimation instructionsPanel;
    public UIPanelAnimation optionsPanel;
    public UIPanelAnimation creditsPanel;

    public void StartGame()
    {
        Debug.Log("START GAME CLICKED!");

        // Stop all active DOTween animations
        DOTween.KillAll();

        // Reset time in case the game was paused
        Time.timeScale = 1f;

        // Load the gameplay scene
        SceneManager.LoadScene("GameScene");
    }

    public void OpenInstructions()
    {
        if (instructionsPanel != null)
            instructionsPanel.ShowPanel();
    }

    public void CloseInstructions()
    {
        if (instructionsPanel != null)
            instructionsPanel.HidePanel();
    }

    public void OpenOptions()
    {
        if (optionsPanel != null)
            optionsPanel.ShowPanel();
    }

    public void CloseOptions()
    {
        if (optionsPanel != null)
            optionsPanel.HidePanel();
    }

    public void OpenCredits()
    {
        if (creditsPanel != null)
            creditsPanel.ShowPanel();
    }

    public void CloseCredits()
    {
        if (creditsPanel != null)
            creditsPanel.HidePanel();
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");

        DOTween.KillAll();
        Time.timeScale = 1f;

        Application.Quit();
    }
}
