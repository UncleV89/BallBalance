using UnityEngine;
using MyGame.UI.StateMachine;

namespace MyGame.UI.LevelState
{
    public class LostLevelState : MonoBehaviour, IUIState
    {
        [SerializeField] GameObject panel;

        void Awake()
        {
            if (panel == null)
            {
                Debug.LogError("UI Panel is not set");
            }
            panel.SetActive(false);
        }

        public void OnEnterUIState()
        {
            panel.SetActive(true);
        }

        public void OnExitUIState()
        {
            panel.SetActive(false);
            Actions.ShowInterstial?.Invoke();
        }
    }
}