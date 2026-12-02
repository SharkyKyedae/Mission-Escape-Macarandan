
using UnityEngine;
using DG.Tweening;

public class MainMenuAnimation : MonoBehaviour
{
    public RectTransform menuButtons;

    private Tween menuTween;

    void Start()
    {
        if (menuButtons == null)
        {
            Debug.LogError("Menu Buttons is not assigned!");
            return;
        }

        menuButtons.DOKill();

        menuButtons.localScale = Vector3.zero;

        menuTween = menuButtons.DOScale(1f, 1f)
            .SetEase(Ease.OutBack)
            .SetLink(menuButtons.gameObject, LinkBehaviour.KillOnDestroy);
    }

    void OnDisable()
    {
        if (menuTween != null && menuTween.IsActive())
            menuTween.Kill();
    }

    void OnDestroy()
    {
        if (menuTween != null && menuTween.IsActive())
            menuTween.Kill();
    }
}
