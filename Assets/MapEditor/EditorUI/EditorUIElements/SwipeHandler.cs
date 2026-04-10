using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SwipeHandler : MonoBehaviour, IDragHandler, IPointerExitHandler, IPointerEnterHandler
{
    private Rect rect;
    private Vector2 dragOffset;

    private IActionHandler actionHandler;

    private void Awake()
    {
        rect = (transform as RectTransform).rect;
        actionHandler = GetComponent<IActionHandler>();
    }

    void IDragHandler.OnDrag(PointerEventData eventData)
    {
        Vector2 local = eventData.position - (Vector2)transform.position;
        Vector2 normalized = new Vector2(local.x / rect.width, local.y / rect.height) + 0.5f * Vector2.one;

        if ((0 <= normalized.x && normalized.x <= 1) && (0 <= normalized.y && normalized.y <= 1))
        {
            rect = (transform as RectTransform).rect;
            dragOffset += eventData.delta;
        }

        Debug.DrawLine(transform.position, transform.position + (Vector3)local, Color.blue, 0.5f);
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        Vector2 local = eventData.position - (Vector2)transform.position;
        Vector2 normalized = new Vector2(local.x / rect.width + 0.5f, local.y / rect.height + 0.5f);

        bool edge = (0 <= normalized.y || normalized.y >= 1)
                 || (0 <= normalized.x || normalized.x >= 1);

        if (edge && dragOffset.y > dragOffset.x)
        {
            actionHandler.ActionSwiper(normalized);
        }
    }

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        dragOffset = Vector2.zero;
    }
}
