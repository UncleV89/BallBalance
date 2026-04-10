using System.Collections;
using System.Collections.Generic;
using UnityAtoms.BaseAtoms;
using UnityEngine;
using UnityEngine.Assertions;

namespace MyGame.UI.Level
{
    public class ReviveButton : MonoBehaviour
    {
        [SerializeField] private IntVariable _revivals;
        [SerializeField] private VoidEvent _saveAll;

        private void Awake()
        {
            Assert.IsNotNull(_revivals);
            Assert.IsNotNull(_saveAll);
        }

        public void ReviveBtnClicked()
        {
            if (_revivals.Value > 0)
            {
                _revivals.Value -= 1;
                _saveAll.Raise();
                //Actions.ShowRewardedVideo?.Invoke();
                Actions.OnStartRevive?.Invoke();
            }
        }
    }
}
