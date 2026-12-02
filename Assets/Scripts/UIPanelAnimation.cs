
using UnityEngine;
using DG.Tweening;

public class UIPanelAnimation : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    private RectTransform panelTransform;

    void Awake()
    {
        CacheComponents();
    }

    private void CacheComponents()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (panelTransform == null)
            panelTransform = GetComponent<RectTransform>();
    }

    public void ShowPanel()
    {
        CacheComponents();

        if (canvasGroup == null || panelTransform == null)
        {
            Debug.LogError("Missing CanvasGroup or RectTransform on " + gameObject.name);
            return;
        }

        gameObject.SetActive(true);

        KillAnimations();

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        panelTransform.localScale = Vector3.one * 0.8f;

        canvasGroup.DOFade(1f, 0.35f)
            .SetUpdate(true)
            .SetLink(gameObject, LinkBehaviour.KillOnDestroy);

        panelTransform.DOScale(1f, 0.35f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .SetLink(gameObject, LinkBehaviour.KillOnDestroy);
    }

    public void HidePanel()
    {
        CacheComponents();

        if (canvasGroup == null || panelTransform == null)
        {
            Debug.LogError("Missing CanvasGroup or RectTransform on " + gameObject.name);
            return;
        }

        KillAnimations();

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        canvasGroup.DOFade(0f, 0.25f)
            .SetUpdate(true)
            .SetLink(gameObject, LinkBehaviour.KillOnDestroy);

        panelTransform.DOScale(0.8f, 0.25f)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .SetLink(gameObject, LinkBehaviour.KillOnDestroy)
            .OnComplete(() =>
            {
                if (this != null && gameObject != null)
                    gameObject.SetActive(false);
            });
    }

    public void KillAnimations()
    {
        if (canvasGroup != null)
            canvasGroup.DOKill();

        if (panelTransform != null)
            panelTransform.DOKill();
    }

    void OnDisable()
    {
        KillAnimations();
    }

    void OnDestroy()
    {
        KillAnimations();
    }
}
