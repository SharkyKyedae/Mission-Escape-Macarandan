
using UnityEngine;
using System.Collections;

public class PainFlash : MonoBehaviour
{
    public static PainFlash instance;

    private CanvasGroup canvasGroup;

    public float flashDuration = 0.5f;
    public float flashAlpha = 0.65f;

    private Coroutine flashRoutine;

    void Awake()
    {
        instance = this;
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
    }

    public void Flash()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashEffect());
    }

    IEnumerator FlashEffect()
    {
        canvasGroup.alpha = flashAlpha;

        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                flashAlpha,
                0f,
                elapsed / flashDuration
            );

            yield return null;
        }

        canvasGroup.alpha = 0f;
        flashRoutine = null;
    }
}
