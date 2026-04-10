using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame.GameElements
{
    public class ReviveComponent : MonoBehaviour
    {
        [SerializeField] private float _bornHeight = 0;
        //[SerializeField] Collider _collider;
        public Vector3 BornPos { get; private set; }
        private bool _isDead = false;

        void OnEnable()
        {
            Actions.OnDeath += OnDeathHandler;
        }

        void OnDisable()
        {
            Actions.OnDeath -= OnDeathHandler;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_isDead) return;
            if (other.CompareTag("Pillar") && other.name.Contains("PillarMain"))
            {
                Vector3 bornPosTmp = other.transform.position;
                bornPosTmp.y = _bornHeight;
                BornPos = bornPosTmp;
            }
        }
        void OnDeathHandler()
        {
            _isDead = true;
        }
    }
}