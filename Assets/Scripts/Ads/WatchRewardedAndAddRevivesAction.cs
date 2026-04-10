using System.Collections;
using System.Collections.Generic;
using UnityAtoms;
using UnityAtoms.BaseAtoms;
using UnityEngine;
using UnityEngine.Assertions;

namespace MyGame.Ads
{
    [CreateAssetMenu(menuName = "Game/Actions/WatchRewardedAndAddRevives", fileName = "WatchRewardedAndAddRevivesAction")]
    public class WatchRewardedAndAddRevivesAction : AtomAction
    {
        [SerializeField] private int _revivesToAdd = 5;
        [SerializeField] private IntVariable _remainingRevives;

        private void OnEnable()
        {
            Assert.IsNotNull(_remainingRevives);
        }

        public override void Do()
        {
            Actions.ShowRewardedVideoSuccess -= AddRevives;
            Actions.ShowRewardedVideoSuccess += AddRevives;
            Actions.ShowRewardedVideo?.Invoke();
        }

        void AddRevives()
        {
            _remainingRevives.Value += _revivesToAdd;
            Actions.ShowRewardedVideoSuccess -= AddRevives;
        }
    }
}
