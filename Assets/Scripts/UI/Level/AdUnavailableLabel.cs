using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MyGame.UI.Level
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class AdUnavailableLabel : MonoBehaviour
    {
        private TextMeshProUGUI _label;

        private void Awake()
        {
            _label = GetComponent<TextMeshProUGUI>();
        }

        void OnEnable()
        {
            Actions.NoRewardedVideoAvailable += ShowLabel;
            _label.enabled = false;
        }

        private void OnDisable()
        {
            Actions.NoRewardedVideoAvailable -= ShowLabel;
            _label.enabled = false;
        }

        public void ShowLabel()
        {
            _label.enabled = true;
        }
    }
}
