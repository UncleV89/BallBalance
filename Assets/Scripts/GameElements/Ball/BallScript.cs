using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame.GameElements
{
    public class BallScript : MonoBehaviour
    {
        [SerializeField] private AudioClip[] _kickSounds;
        [SerializeField] private GameObject[] _balls;

        [SerializeField] private float _minImpactVelocity = 0.1f;
        [SerializeField] private float _maxImpactVelocity = 1f;

        [SerializeField] private float _heightToDie = -5;
        [SerializeField] private float _standingTimerThreshold = 0.7f;

        public delegate void DeathHandler();
        public static event DeathHandler OnDeath;

        private AudioSource _audioSource;
        private Rigidbody _rb;
        private List<GameObject> _currentCollisions = new List<GameObject>();
        private float _standingTimer = 0f;
        private bool _isDead = false;

        void Start()
        {
            _balls[Random.Range(0, _balls.Length)].SetActive(true);
            _audioSource = GetComponent<AudioSource>();
            _rb = GetComponent<Rigidbody>();
        }

        void Update()
        {
            if (_isDead) return;

            if (transform.position.y < _heightToDie)
            {
                _isDead = true;
                Actions.OnDeath?.Invoke();
                return;
            }
            if (CheckStandingCondition() && CheckUncontrolableArea())
            {
                _isDead = true;
                Actions.OnDeath?.Invoke();
            }
        }

        private void OnDestroy()
        {
            OnDeath?.Invoke();
        }

        void OnCollisionEnter(Collision collision)
        {
            float collisionVelocity = collision.relativeVelocity.magnitude;

            if (collisionVelocity > 0.05f)
            {
                _audioSource.clip = _kickSounds[Random.Range(0, _kickSounds.Length)];
                _audioSource.volume = collisionVelocity / 20f;
                _audioSource.pitch = Mathf.Lerp(Random.Range(1.2f, 1f), Random.Range(0.6f, 0.7f), collisionVelocity / 5f);
                _audioSource.Play();

                _currentCollisions.Add(collision.gameObject);
            }
        }

        void OnCollisionExit(Collision collision)
        {
            _currentCollisions.Remove(collision.gameObject);
        }

        private bool CheckUncontrolableArea()
        {
            if (_currentCollisions.Count == 0) return true;

            for (int i = 0; i < _currentCollisions.Count; i++)
            {
                if (_currentCollisions[i] == null) continue;
                // PillarStatic имеет тег "Pillar" и имя содержит "Static"
                // Если хоть один объект НЕ является PillarStatic — зона контролируемая
                PillarStatic ps = _currentCollisions[i].GetComponent<PillarStatic>();
                if (ps == null)
                {
                    return false;
                }
            }

            return true;
        }

        private bool CheckStandingCondition()
        {
            if (_rb == null) return false;

            if (_rb.linearVelocity.sqrMagnitude < 0.05f)
            {
                _standingTimer += Time.deltaTime;
            }
            else
            {
                _standingTimer = 0;
            }

            return _standingTimer >= _standingTimerThreshold;
        }
    }
}