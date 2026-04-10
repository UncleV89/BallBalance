using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MyGame.UI
{
    public class SelectLevelController : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private GameObject _button;
        private TMP_InputField _levelInputField;
        private LevelManager _levelManager;

        void Awake()
        {
            if (_panel == null)
            {
                Debug.LogError("SelectLevel panel not set");
            }
            if (_button == null)
            {
                Debug.LogError("SelectButton gameobject not set");
            }
            if (!Debug.isDebugBuild)
            {
                _panel.SetActive(false);
                var button = _button.GetComponent<Button>();
                button.enabled = false;
                return;
            }
            _levelInputField = GetComponentInChildren<TMP_InputField>();
            if (_levelInputField == null)
            {
                Debug.LogError("Input field not set");
            }
            _panel.SetActive(false);
        }

        void Start()
        {
            if (!Debug.isDebugBuild) return;
            _levelManager = LevelManager.Instance;
            if (_levelManager == null)
            {
                Debug.LogError("LevelManager not found");
            }
        }

        public void ActivateButtonPressed()
        {
            _panel.SetActive(!_panel.activeSelf);
        }

        public void GoButtonPressed()
        {
            int levelNumber;
            if (Int32.TryParse(_levelInputField.text, out levelNumber))
            {
                _panel.SetActive(false);
                _levelManager.SwitchToLevel(levelNumber);
            }
            else
            {
                Debug.Log($"Int32.TryParse could not parse '{_levelInputField.text}' to an int.");
            }
        }
    }
}