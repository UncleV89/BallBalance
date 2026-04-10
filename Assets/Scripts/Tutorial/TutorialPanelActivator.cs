using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame.Tutorial
{

    public class TutorialPanelActivator : MonoBehaviour
    {
        [SerializeField] GameObject _panelPrefab;
        [SerializeField] GameObject _activateNext;
        private GameObject _panelPrefabInstance;

        void Awake()
        {
            if (_panelPrefab == null)
            {
                Debug.LogError("Panel prefab not set");
            }
        }

        private void Start()
        {
            if (_panelPrefabInstance == null)
            {
                GameObject canvas = GameObject.Find("UI");
                _panelPrefabInstance = Instantiate(_panelPrefab, canvas.transform);
                _panelPrefabInstance.transform.SetAsLastSibling();
            }
            if (_activateNext != null)
            {
                _activateNext.SetActive(false);
            }
            _panelPrefabInstance.SetActive(true);

            if (_activateNext != null)
            {
                InvokeRepeating("CheckPanelState", 0.25f, 0.25f);
            }
        }

        private void CheckPanelState()
        {
            if (!_panelPrefabInstance.activeInHierarchy)
            {
                _activateNext.SetActive(true);
                CancelInvoke("CheckPanelState");
            }
        }
    }
}