using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MyGame.UI.LevelScene
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class LevelNumberLabel : MonoBehaviour
    {
        private TextMeshProUGUI _levelLabel;
        private LevelManager _levelManager;

        private void Awake()
        {
            _levelLabel = GetComponent<TextMeshProUGUI>();
        }

        private void Start()
        {
            _levelManager = LevelManager.Instance;
            if (_levelManager == null)
            {
                Debug.LogError("Level Manager not found");
            }
            _levelLabel.SetText(_levelManager.DisplayLevel.ToString());
        }

        private void OnEnable()
        {
            if (_levelManager != null)
            {
                _levelLabel.SetText(_levelManager.DisplayLevel.ToString());
            }
        }
    }
}
