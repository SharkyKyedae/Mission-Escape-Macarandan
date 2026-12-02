
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class ScreenWipeTransition : MonoBehaviour
{
    public RectTransform maskImage;
    public float transitionDuration = 0.8f;

    private float screenWidth;
    private Tween currentTween;

    void Start()
    {
        Canvas.ForceUpdateCanvases();

        RectTransform parentRect = GetComponent<RectTransform>();

        screenWidth = parentRect.rect.width;

        maskImage.gameObject.SetActive(true);

        maskImage.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal, screenWidth);

        maskImage.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical, parentRect.rect.height);

        maskImage.anchoredPosition = Vector2.zero;

        string scene = SceneManager.GetActiveScene().name;

        if (scene == "GameScene")
        {
            Reveal(1);
        }
        else if (scene == "MainMenu")
        {
            Reveal(-1);
        }
    }

    public void LoadGameScene()
    {
        Cover(-1, "GameScene");
    }

    public void LoadMainMenuScene()
    {
        Cover(1, "MainMenu");
    }

    void Cover(int direction, string sceneName)
    {
        currentTween?.Kill();

        maskImage.gameObject.SetActive(true);

        maskImage.anchoredPosition =
            new Vector2(direction * screenWidth, 0f);

        currentTween = maskImage.DOAnchorPosX(
            0f, transitionDuration)
            .SetEase(Ease.InOutCubic)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(sceneName);
            });
    }

    void Reveal(int direction)
    {
        currentTween?.Kill();

        maskImage.gameObject.SetActive(true);
        maskImage.anchoredPosition = Vector2.zero;

        currentTween = maskImage.DOAnchorPosX(
            direction * screenWidth, transitionDuration)
            .SetEase(Ease.InOutCubic)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                // Hide only the black image so it won't block clicks
                maskImage.gameObject.SetActive(false);
            });
    }

    void OnDestroy()
    {
        currentTween?.Kill();
    }
}
