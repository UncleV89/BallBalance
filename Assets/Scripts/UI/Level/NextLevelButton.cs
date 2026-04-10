using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame.UI.Level
{
    public class NextLevelButton : MonoBehaviour
    {
        private LevelManager _levelManager;

        private void Start()
        {
            _levelManager = LevelManager.Instance;
            if (_levelManager == null)
            {
                Debug.LogError("Level Manager not found");
            }
        }

        public void NextLevelClicked()
        {
            _levelManager.NextLevel();
        }
    }
}
