using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame
{
    [RequireComponent(typeof(FinishBox))]
    public class WinEffect : MonoBehaviour
    {
        public GameObject EffectPrefab;

        private GameObject _effectObject;

        private void OnEnable()
        {
            Actions.OnLevelWon += OnLevelWonHandler;
        }

        void OnDisable()
        {
            Actions.OnLevelWon -= OnLevelWonHandler;
        }

        private void Start()
        {
            if (EffectPrefab == null)
            {
                Debug.LogError("EffectPrefab not set");
            }
            _effectObject = Instantiate(EffectPrefab);
            _effectObject.SetActive(false);
        }

        void OnLevelWonHandler()
        {
            _effectObject.transform.position = GetComponent<FinishBox>().transform.position;
            _effectObject.SetActive(true);
        }

        void OnDestroy()
        {
            _effectObject.SetActive(false);
            Destroy(_effectObject);
        }
    }
}
