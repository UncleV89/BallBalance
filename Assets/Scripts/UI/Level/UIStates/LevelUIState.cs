using UnityEngine;
using TMPro;
using MyGame.UI.StateMachine;
using UnityEngine.UI;

namespace MyGame.UI.LevelState
{
    public class LevelUIState : MonoBehaviour, IUIState
    {
        [SerializeField] GameObject panel;
        [SerializeField] Button _restartButton;

        void Awake()
        {
            if (panel == null)
            {
                Debug.LogError("UI Panel not set");
            }
            panel.SetActive(false);
        }

        public void OnEnterUIState()
        {
            panel.SetActive(true);
            if (_restartButton != null)
            {
                _restartButton.enabled = true;
            }
        }

        public void OnExitUIState()
        {
            panel.SetActive(false);
        }
    }
}