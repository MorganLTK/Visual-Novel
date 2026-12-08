using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Yarn.Unity;

public class BackgroundManager : MonoBehaviour
{
    [System.Serializable]
    public class Background
    {
        public string name;
        public Sprite sprite;
    }

    [Header("Background Images")]
    [SerializeField] private Image backgroundA;
    [SerializeField] private Image backgroundB;

    [Header("Background Settings")]
    [SerializeField] private Background[] backgrounds;
    [SerializeField] private float duration = 0.6f;

    private CanvasGroup groupA;
    private CanvasGroup groupB;

    private void Awake()
    {
        groupA = backgroundA.GetComponent<CanvasGroup>();
        groupB = backgroundB.GetComponent<CanvasGroup>();

        // Hide both backgrounds at the beginning
        groupA.alpha = 0f;
        groupB.alpha = 0f;
    }

    [YarnCommand("background")]
    public IEnumerator ChangeBackground(string backgroundName)
    {
        Sprite nextSprite = null;

        foreach (Background bg in backgrounds)
        {
            if (bg.name == backgroundName)
            {
                nextSprite = bg.sprite;
                break;
            }
        }

        if (nextSprite == null)
        {
            Debug.LogWarning("Background not found: " + backgroundName);
            yield break;
        }

        if (backgroundA.sprite == nextSprite && groupA.alpha == 1f)
            yield break;

        backgroundB.sprite = nextSprite;
        groupB.alpha = 0f;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            groupB.alpha = t;

            yield return null;
        }

        groupB.alpha = 1f;

        // Replace the previous background
        backgroundA.sprite = nextSprite;
        groupA.alpha = 1f;

        // Hide the transition image
        groupB.alpha = 0f;
    }
}