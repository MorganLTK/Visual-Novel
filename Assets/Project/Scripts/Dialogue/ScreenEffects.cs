using UnityEngine;
using System.Collections;
using Yarn.Unity;

public class ScreenEffects : MonoBehaviour
{
    [Header("Screen Fade")]
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private float fadeDuration = 0.8f;

    [Header("Screen Shake")]
    [SerializeField] private RectTransform shakeContainer;

    private void Awake()
    {
        fadeOverlay.alpha = 0f;
        fadeOverlay.interactable = false;
        fadeOverlay.blocksRaycasts = false;
    }

    [YarnCommand("fade_out")]
    public IEnumerator FadeOut()
    {
        yield return Fade(1f);
    }

    [YarnCommand("fade_in")]
    public IEnumerator FadeIn()
    {
        yield return Fade(0f);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = fadeOverlay.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            fadeOverlay.alpha = Mathf.Lerp(
                startAlpha, targetAlpha, t);

            yield return null;
        }

        fadeOverlay.alpha = targetAlpha;
    }

    [YarnCommand("shake")]
    public IEnumerator Shake(float intensity, float duration)
    {
        Vector2 originalPosition = shakeContainer.anchoredPosition;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float strength = 1f - (elapsed / duration);

            Vector2 offset = Random.insideUnitCircle
                             * intensity
                             * strength;

            shakeContainer.anchoredPosition =
                originalPosition + offset;

            elapsed += Time.deltaTime;

            yield return null;
        }

        shakeContainer.anchoredPosition = originalPosition;
    }
}