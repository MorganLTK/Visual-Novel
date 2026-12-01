using UnityEngine;
using System.Collections;
using Yarn.Unity;

public class TargetSelectionUI : MonoBehaviour
{
    [SerializeField] private float duration = 0.6f;
    [SerializeField] private float slideDistance = 80f;
    [SerializeField] private DialogueRunner dialogueRunner;
    private string selectedTarget;
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Vector2 targetPosition;
    private bool isWaitingForSelection = false;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();

        targetPosition = rectTransform.anchoredPosition;

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    [YarnCommand("show_profiles")]
    public void ShowProfiles()
    {
        selectedTarget = null;


        StartCoroutine(AnimateIn());
    }

    private IEnumerator AnimateIn()
    {
        Vector2 startPosition =
            targetPosition + Vector2.down * slideDistance;

        rectTransform.anchoredPosition = startPosition;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            canvasGroup.alpha = t;

            rectTransform.anchoredPosition =
                Vector2.Lerp(startPosition, targetPosition, t);

            yield return null;
        }

        canvasGroup.alpha = 1f;
        rectTransform.anchoredPosition = targetPosition;

        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    [YarnCommand("select_target")]
    public IEnumerator WaitForSelection()
    {
        isWaitingForSelection = true;

        Debug.Log("Waiting for selection");

        yield return new WaitUntil(
            () => selectedTarget != null
        );

        dialogueRunner.VariableStorage.SetValue(
            "$target", selectedTarget
        );

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        isWaitingForSelection = false;

        Debug.Log("Selection completed: " + selectedTarget);
    }

    public void SelectTarget(string target)
    {
        if (selectedTarget != null)
            return;

        selectedTarget = target;

        Debug.Log("Selected Target: " + target);

        if (!isWaitingForSelection)
            dialogueRunner.RequestNextLine();
    }
}