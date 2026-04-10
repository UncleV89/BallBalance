using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame
{
    public class BaseLevelManager : MonoBehaviour
    {
        void OnEnable()
        {
            Actions.OnDeath += OnDeathHandler;
        }

        void OnDisable()
        {
            Actions.OnDeath -= OnDeathHandler;
        }

        void OnDeathHandler()
        {
            LevelBuilder.PlayFromLevelEditor();
        }
    }
}