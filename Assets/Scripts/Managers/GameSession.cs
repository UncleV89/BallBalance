using Game.Utils.SaveLoad.SO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

namespace MyGame
{
    public class GameSession : MonoBehaviour
    {
        public static GameSession singleton;
        [SerializeField] private SaveCollectionSO _saveManager;

        void Start()
        {
            transform.parent = null;

            if (singleton != null && singleton != this)
            {
                Destroy(gameObject);
            }
            else
            {
                singleton = this;
                DontDestroyOnLoad(gameObject);
            }

            Assert.IsNotNull(_saveManager);
            _saveManager.Load();
        }

        void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                _saveManager.Save();
            }
        }

        void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                _saveManager.Save();
            }
        }

        void OnApplicationQuit()
        {
            _saveManager.Save();
        }
    }
}
