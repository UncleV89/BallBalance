using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame.Ads
{
    public class TestAdsHelper : MonoBehaviour
    {
        [ContextMenu("Raise ShowRewardedVideoSuccess")]
        public void RaiseShowRewardedVideoSuccess()
        {
            Actions.ShowRewardedVideoSuccess?.Invoke();
        }
    }
}
