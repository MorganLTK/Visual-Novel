using UnityEngine;
using System.Collections;
using Yarn.Unity;
using UnityEngine.UI;

public class CharacterAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private float slideDistance = 1500f;
    [SerializeField] private float positionOffset = 400f;
    [SerializeField] private float moveDuration = 0.4f;

    [Header("Highlight Settings")]
    [SerializeField] private float dimBrightness = 0.5f;
    [SerializeField] private float highlightSpeed = 10f;

    private Image characterImage;
    private Color targetColor = Color.white;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector2 defaultPosition;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        characterImage = GetComponent<Image>();

        defaultPosition = rectTransform.anchoredPosition;

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }

    private void Update()
    {
        characterImage.color = Color.Lerp(
            characterImage.color,
            targetColor,
            Time.deltaTime * highlightSpeed
        );
    }

    public void SetSpeaking(bool isSpeaking)
    {
        float brightness = isSpeaking ? 1f : dimBrightness;

        targetColor = new Color(
            brightness,
            brightness,
            brightness,
            1f
        );
    }

    [YarnCommand("enter")]
    public IEnumerator Enter(string direction)
    {
        Vector2 offset = direction == "left"
            ? Vector2.left
            : Vector2.right;

        Vector2 startPosition =
            defaultPosition + offset * slideDistance;

        rectTransform.anchoredPosition = startPosition;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            rectTransform.anchoredPosition =
                Vector2.Lerp(startPosition, defaultPosition, t);

            canvasGroup.alpha = t;

            yield return null;
        }

        rectTransform.anchoredPosition = defaultPosition;
        canvasGroup.alpha = 1f;
    }

    [YarnCommand("exit")]
    public IEnumerator Exit(string direction)
    {
        Vector2 offset = direction == "left"
            ? Vector2.left
            : Vector2.right;

        Vector2 startPosition = rectTransform.anchoredPosition;
        Vector2 endPosition = startPosition + offset * slideDistance;

        float elapsed = 0f;
        float startAlpha = canvasGroup.alpha;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            rectTransform.anchoredPosition =
                Vector2.Lerp(startPosition, endPosition, t);

            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);

            yield return null;
        }

        canvasGroup.alpha = 0f;
        rectTransform.anchoredPosition = defaultPosition;
    }

    [YarnCommand("move")]
    public IEnumerator Move(string position)
    {
        Vector2 startPosition = rectTransform.anchoredPosition;
        Vector2 endPosition = defaultPosition;

        switch (position.ToLower())
        {
            case "left":
                endPosition.x -= positionOffset;
                break;

            case "midleft":
                endPosition.x -= positionOffset * 0.5f;
                break;

            case "center":
                break;

            case "midright":
                endPosition.x += positionOffset * 0.5f;
                break;

            case "right":
                endPosition.x += positionOffset;
                break;

            default:
                Debug.LogWarning("Invalid position: " + position);
                yield break;
        }

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / moveDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            rectTransform.anchoredPosition =
                Vector2.Lerp(startPosition, endPosition, t);

            yield return null;
        }

        rectTransform.anchoredPosition = endPosition;
    }

    [YarnCommand("flip")]
    public void Flip(bool flipped)
    {
        Vector3 scale = rectTransform.localScale;

        scale.x = Mathf.Abs(scale.x) *
            (flipped ? -1f : 1f);

        rectTransform.localScale = scale;
    }
}