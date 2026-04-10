using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace MyGame.UI
{
    public class TutorialHoldButton : MonoBehaviour, IUpdateSelectedHandler, IPointerDownHandler, IPointerUpHandler
    {
        public bool IsPressed;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        // Start is called before the first frame update
        public void OnUpdateSelected(BaseEventData data)
        {
            if (IsPressed)
            {
            }
        }
        public void OnPointerDown(PointerEventData data)
        {
            IsPressed = true;
        }
        public void OnPointerUp(PointerEventData data)
        {
            IsPressed = false;
        }
    }
}