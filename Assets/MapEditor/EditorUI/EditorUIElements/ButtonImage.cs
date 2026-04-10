using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonImage : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
{
    Rect rect;

    IActionHandler actionHandler;

    private void Awake()
    {
        rect = (transform as RectTransform).rect;
        actionHandler = GetComponent<IActionHandler>();
    }

    void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
    {
        Vector2 local = eventData.position - (Vector2)transform.position;
        Vector2 normalized = new Vector2(local.x / rect.width, local.y / rect.height) + 0.5f * Vector2.one;
        if ((0 <= normalized.x && normalized.x <= 1) && (0 <= normalized.y && normalized.y <= 1))
        {
            actionHandler.ActionButton();
        }
    }

    void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
    {
        // This has to be so OnPointerUp can work
    }
}
