using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyGame.UI.StateMachine;

namespace MyGame.UI
{
    /*
     * All level logic should be implemented in LevelManager
     */
    public class LevelScreensController : MonoBehaviour
    {
        private LevelManager _levelManager;
        UIStateMachineController stateMachineController = new UIStateMachineController();

        private void Awake()
        {
            IUIState[] states = GetComponents<IUIState>();
            stateMachineController.Init(states);
            if (states.Length == 0)
            {
                Debug.LogError("No UI states attached to LevelUIController game object");
            }
        }

        private void Start()
        {
            _levelManager = LevelManager.Instance;
            if (_levelManager == null)
            {
                Debug.LogError("Level Manager not found");
            }
        }

        public void ActivateLevelPanel()
        {
            stateMachineController.SwitchUI(UIStates.Level);
        }

        public void ActivateWinPanel()
        {
            stateMachineController.SwitchUI(UIStates.Win);
        }

        public void ActivateLossPanel()
        {
            stateMachineController.SwitchUI(UIStates.Loss);
        }

        // Runs on Lost Screen
        public void RestartLevelClicked()
        {
            _levelManager.Restart();
            ActivateLevelPanel();
        }

        // Runs on Level Screen
        public void ManualRestartLevelClicked()
        {
            Actions.ShowInterstial?.Invoke();
            _levelManager.Restart();
            ActivateLevelPanel();
        }

        public void SkipLevelClicked()
        {
            if (Debug.isDebugBuild)
            {
                _levelManager.NextLevel();
                ActivateLevelPanel();
            }
        }
    }
}