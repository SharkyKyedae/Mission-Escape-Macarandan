
using UnityEngine;
using TMPro;
using DG.Tweening;

public class TutorialManager : MonoBehaviour
{
    public TMP_Text tutorialTitle;
    public TMP_Text tutorialText;
    public TMP_Text stepIndicator;
    public TMP_Text nextButtonText;

    public CanvasGroup textCanvasGroup;
    public RectTransform textRect;

    public UIPanelAnimation tutorialPanel;
    public GameObject menuButtons;

    private int currentStep = 0;
    private float originalX;

    private string[] titles =
    {
        "YOUR OBJECTIVE",
        "PLAYER CONTROLS",
        "SURVIVE AND ESCAPE"
    };

    private string[] descriptions =
    {
        "Find and activate all terminals scattered throughout the maze. Unlock the exit portal before time runs out.",

        "Use WASD to move. Move your mouse to look around. Press SPACE to jump and LEFT SHIFT to sprint.",

        "Approach terminals and press E to activate them. Avoid hazards that damage your health. Activate all terminals and reach the exit portal to escape!"
    };

    void Start()
    {
        originalX = textRect.anchoredPosition.x;
        UpdateTutorial();
    }

    public void ResetTutorial()
    {
        currentStep = 0;
        UpdateTutorial();
    }

    public void NextStep()
    {
        if (currentStep < titles.Length - 1)
        {
            currentStep++;

            textCanvasGroup.DOKill();
            textRect.DOKill();

            textCanvasGroup.DOFade(0f, 0.2f)
                .OnComplete(() =>
                {
                    UpdateTutorial();

                    textRect.anchoredPosition =
                        new Vector2(originalX + 30f,
                        textRect.anchoredPosition.y);

                    textCanvasGroup.DOFade(1f, 0.25f);

                    textRect.DOAnchorPosX(originalX, 0.25f)
                        .SetEase(Ease.OutQuad);
                });
        }
        else
        {
            FinishTutorial();
        }
    }

    void UpdateTutorial()
    {
        tutorialTitle.text = titles[currentStep];
        tutorialText.text = descriptions[currentStep];

        stepIndicator.text =
            "STEP " + (currentStep + 1) + " / " + titles.Length;

        nextButtonText.text =
            currentStep == titles.Length - 1
            ? "START GAME"
            : "NEXT";
    }

    void FinishTutorial()
    {
        tutorialPanel.HidePanel();

        menuButtons.SetActive(true);

        currentStep = 0;
        UpdateTutorial();
    }
}
