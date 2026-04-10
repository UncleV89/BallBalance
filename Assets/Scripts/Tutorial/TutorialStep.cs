using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame.Tutorial
{
    [RequireComponent(typeof(Collider))]
    public class TutorialStep : MonoBehaviour
    {
        Collider _collider;
        [SerializeField]
        GameObject _uiPrefab;
        GameObject _uiPrefabInstance;

        bool _showed = false;
        void OnEnable()
        {
            Actions.OnLevelInit += DestroyUITutorial;
        }

        void OnDisable()
        {
            Actions.OnLevelInit -= DestroyUITutorial;
        }

        void Awake()
        {
            _collider = GetComponent<Collider>();
            if (!_collider.isTrigger)
            {
                Debug.LogError("Collider should be set up as Trigger");
            }
            if (_uiPrefab == null)
            {
                Debug.LogError("UI prefab is not set");
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_showed) return;
            GameObject canvas = GameObject.Find("UI");
            _uiPrefabInstance = Instantiate(_uiPrefab, canvas.transform);
            _uiPrefabInstance.transform.SetSiblingIndex(canvas.transform.childCount); // Made it so the finger would fold at the end of the canvas hierarchy, otherwise it was hiding under the button. It was like this (_uiPrefabInstance.transform.SetSiblingIndex(0);)
            _showed = true;
            Actions.PauseGame?.Invoke();
        }

        private void OnTriggerExit(Collider other)
        {
            DestroyUITutorial();
        }

        void DestroyUITutorial()
        {
            Destroy(_uiPrefabInstance);
        }
    }
}