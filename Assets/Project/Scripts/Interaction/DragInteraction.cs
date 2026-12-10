using UnityEngine;
using System.Collections;

public class DragInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InteractionManager interactionManager;
    [SerializeField] private Draggable draggable;
    [SerializeField] private RectTransform snapPoint;

    [Header("Settings")]
    [SerializeField] private float snapDistance = 150f;
    [SerializeField] private float snapDuration = 0.3f;
    [SerializeField] private float holdDuration = 1f;

    private RectTransform item;
    private Vector2 startPosition;
    private bool isAnimating;

    private void Awake()
    {
        item = draggable.GetComponent<RectTransform>();
        startPosition = item.anchoredPosition;
    }

    private void OnEnable()
    {
        item.anchoredPosition = startPosition;
        isAnimating = false;

        draggable.enabled = true;
        draggable.OnDragFinished += CheckDistance;
    }

    private void OnDisable()
    {
        draggable.OnDragFinished -= CheckDistance;
    }

    private void CheckDistance()
    {
        if (isAnimating)
            return;

        float distance = Vector2.Distance(
            item.anchoredPosition,
            snapPoint.anchoredPosition);

        if (distance <= snapDistance)
            StartCoroutine(Success());
        else
            StartCoroutine(ReturnToStart());
    }

    private IEnumerator Success()
    {
        isAnimating = true;
        draggable.enabled = false;

        yield return MoveItem(snapPoint.anchoredPosition);
        yield return new WaitForSeconds(holdDuration);

        interactionManager.CompleteInteraction();
    }

    private IEnumerator ReturnToStart()
    {
        isAnimating = true;
        draggable.enabled = false;

        yield return MoveItem(startPosition);

        draggable.enabled = true;
        isAnimating = false;
    }

    private IEnumerator MoveItem(Vector2 targetPosition)
    {
        Vector2 from = item.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < snapDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / snapDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            item.anchoredPosition =
                Vector2.Lerp(from, targetPosition, t);

            yield return null;
        }

        item.anchoredPosition = targetPosition;
    }
}