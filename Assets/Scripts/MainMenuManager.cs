
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class MainMenuManager : MonoBehaviour
{
    public UIPanelAnimation instructionsPanel;
    public UIPanelAnimation optionsPanel;
    public UIPanelAnimation creditsPanel;

    public void StartGame()
    {
        Debug.Log("START GAME CLICKED!");

        DOTween.KillAll();
        Time.timeScale = 1f;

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
        DOTween.KillAll();
        Application.Quit();
    }
}
