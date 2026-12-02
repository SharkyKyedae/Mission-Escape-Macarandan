
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class ButtonHoverAnimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform buttonTransform;
    private Tween hoverTween;

    void Awake()
    {
        buttonTransform = GetComponent<RectTransform>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonTransform == null) return;

        if (hoverTween != null && hoverTween.IsActive())
            hoverTween.Kill();

        buttonTransform.DOKill();

        hoverTween = buttonTransform.DOScale(1.08f, 0.2f)
            .SetEase(Ease.OutBack)
            .SetLink(gameObject, LinkBehaviour.KillOnDestroy);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonTransform == null) return;

        if (hoverTween != null && hoverTween.IsActive())
            hoverTween.Kill();

        buttonTransform.DOKill();

        hoverTween = buttonTransform.DOScale(1f, 0.2f)
            .SetEase(Ease.OutQuad)
            .SetLink(gameObject, LinkBehaviour.KillOnDestroy);
    }

    void OnDisable()
    {
        if (buttonTransform != null)
            buttonTransform.DOKill();

        if (hoverTween != null && hoverTween.IsActive())
            hoverTween.Kill();
    }

    void OnDestroy()
    {
        if (hoverTween != null && hoverTween.IsActive())
            hoverTween.Kill();
    }
}
