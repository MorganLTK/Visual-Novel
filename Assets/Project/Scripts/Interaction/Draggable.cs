using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class Draggable : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public event Action OnDragFinished;

    private RectTransform rectTransform;
    private Canvas canvas;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>().rootCanvas;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        rectTransform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition +=
            eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        OnDragFinished?.Invoke();
    }
}