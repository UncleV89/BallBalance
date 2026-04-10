using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame.Tutorial
{
    [RequireComponent(typeof(Collider))]
    public class TutorialPanel : MonoBehaviour
    {
        [SerializeField] private GameObject _uiPrefab;
        private GameObject _uiPrefabInstance;

        private void OnEnable()
        {
            _uiPrefabInstance?.SetActive(true);
        }

        private void OnDisable()
        {
            _uiPrefabInstance?.SetActive(false);
        }

        void Awake()
        {
            Collider collider = GetComponent<Collider>();
            if (!collider.isTrigger)
            {
                Debug.LogError("Collider should be set up as Trigger");
            }
            if (_uiPrefab == null)
            {
                Debug.LogError("UI prefab not set");
            }
        }

        private void Start()
        {
            if (_uiPrefabInstance == null)
            {
                GameObject canvas = GameObject.Find("UI");
                _uiPrefabInstance = Instantiate(_uiPrefab, canvas.transform);
                _uiPrefabInstance.transform.SetSiblingIndex(0);
            }
            _uiPrefabInstance.SetActive(true);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!(other.CompareTag("Player") && (!other.isTrigger))) return;
            _uiPrefabInstance.SetActive(false);
        }
    }
}
