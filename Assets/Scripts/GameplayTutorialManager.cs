
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameplayTutorialManager : MonoBehaviour
{
    [Header("Tutorial UI")]
    public GameObject tutorialPanel;
    public TMP_Text stepTitle;
    public TMP_Text tutorialDescription;
    public TMP_Text stepIndicator;

    [Header("Buttons")]
    public Button backButton;
    public Button nextButton;

    [Header("Panel Animations")]
    public UIPanelAnimation tutorialAnimation;
    public UIPanelAnimation pausePanelAnimation;

    private int currentStep = 0;
    private bool returningToPause = false;

    private string[] titles =
    {
        "MOVEMENT",
        "OBJECTIVES",
        "SURVIVAL"
    };

    private string[] descriptions =
    {
        "Use W, A, S, D to move around the maze. Press SPACE to jump and SHIFT to run.",
        "Find and activate all terminals scattered throughout the maze. The exit portal will appear once all terminals are activated.",
        "Avoid hazards and watch your health. Reach the exit portal to complete your mission!"
    };

    void Start()
    {
        currentStep = 0;
        returningToPause = false;

        tutorialPanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ShowStep();
    }

    public void NextStep()
    {
        if (currentStep < titles.Length - 1)
        {
            currentStep++;
            ShowStep();
        }
        else
        {
            CloseTutorial();
        }
    }

    public void PreviousStep()
    {
        if (currentStep > 0)
        {
            currentStep--;
            ShowStep();
        }
    }

    private void ShowStep()
    {
        stepTitle.text = titles[currentStep];
        tutorialDescription.text = descriptions[currentStep];
        stepIndicator.text = "STEP " + (currentStep + 1) + " / " + titles.Length;

        backButton.interactable = currentStep > 0;

        TMP_Text nextText = nextButton.GetComponentInChildren<TMP_Text>();

        if (nextText != null)
        {
            nextText.text = currentStep == titles.Length - 1
                ? "START GAME"
                : "NEXT";
        }
    }

    public void OpenTutorialFromPause()
    {
        returningToPause = true;
        currentStep = 0;

        ShowStep();

        if (pausePanelAnimation != null)
            pausePanelAnimation.HidePanel();

        if (tutorialAnimation != null)
            tutorialAnimation.ShowPanel();
        else
            tutorialPanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseTutorial()
    {
        if (returningToPause)
        {
            returningToPause = false;

            if (tutorialAnimation != null)
                tutorialAnimation.HidePanel();
            else
                tutorialPanel.SetActive(false);

            if (pausePanelAnimation != null)
                pausePanelAnimation.ShowPanel();

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            if (tutorialAnimation != null)
                tutorialAnimation.HidePanel();
            else
                tutorialPanel.SetActive(false);

            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
