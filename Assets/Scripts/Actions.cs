using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

namespace MyGame
{
    public static class Actions
    {
        public static Action OnLevelInit;
        public static Action OnLevelStarted;
        public static Action OnLevelFailed;
        public static Action OnLevelWon;
        public static Action OnLevelRestarted;

        public static Action PauseGame;
        public static Action UnpauseGame;

        public static Action OnDeath;
        public static Action OnReviveFinished;
        public static Action OnStartRevive;

        /// <summary>
        /// Analytics
        /// </summary>
        public static Action OnLevelProgress25;
        public static Action OnLevelProgress50;
        public static Action OnLevelProgress75;

        /// <summary>
        /// Monetization
        /// </summary>
        public static Action ShowInterstial;
        public static Action ShowRewardedVideo;
        public static Action NoRewardedVideoAvailable;
        public static Action ShowRewardedVideoSuccess;
    }
}
