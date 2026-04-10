using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

namespace MyGame.GameElements
{
    public class DarkOut : MonoBehaviour
    {
        public float DarkOutTime = 3f;
        Renderer _renderer;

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
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            _renderer = renderers[0];
            if (renderers.Length > 1)
            {
                _renderer = renderers[1];
            }
            if (_renderer == null)
            {
                Debug.LogWarning("Death Renderer not found");
                return;
            }

            _renderer.material.DOColor(Color.black, DarkOutTime);
        }
    }
}