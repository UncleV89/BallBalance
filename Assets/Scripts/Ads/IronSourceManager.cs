using com.adjust.sdk;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame.Ads
{
    public class IronSourceManager : MonoBehaviour
    {
        public static IronSourceManager singleton;

        [Header("=== SETTINGS FOR PUBLISHER ===")]
        [Tooltip("Enable ads. Disable for testing without ads.")]
        [SerializeField] private bool _enableAds = false;
        
        [Tooltip("IronSource App Key - get from publisher")]
        [SerializeField] private string _appKey = "1eac9f525";

        [SerializeField] float _betweenInterstialTime = 30f;
        float _interstialTimer = 0;
        float _interstialLoadTime = 0;
        float _interstialLoadTimer = 1f;
        bool _isOn = true;

        void Start()
        {
            transform.parent = null;

            if (singleton != null && singleton != this)
            {
                Destroy(gameObject);
                return;
            }
            else
            {
                singleton = this;
                DontDestroyOnLoad(gameObject);
            }

            if (!_enableAds)
            {
                Debug.Log("[IronSource] Ads DISABLED (enable _enableAds in Inspector)");
                return;
            }

            IronSource.Agent.validateIntegration();
            Debug.Log("IronSource Validation Ended");
            IronSource.Agent.init(_appKey);
        }

        void OnEnable()
        {
            Actions.ShowInterstial += ShowInterstial;
            Actions.ShowRewardedVideo += ShowRewarded;

            if (!_enableAds) return;

            IronSourceEvents.onSdkInitializationCompletedEvent += SdkInitializationCompletedEvent;
            IronSourceEvents.onImpressionDataReadyEvent += ImpressionDataReadyEvent;
            IronSourceRewardedVideoEvents.onAdOpenedEvent += RewardedVideoOnAdOpenedEvent;
            IronSourceRewardedVideoEvents.onAdClosedEvent += RewardedVideoOnAdClosedEvent;
            IronSourceRewardedVideoEvents.onAdAvailableEvent += RewardedVideoOnAdAvailable;
            IronSourceRewardedVideoEvents.onAdUnavailableEvent += RewardedVideoOnAdUnavailable;
            IronSourceRewardedVideoEvents.onAdShowFailedEvent += RewardedVideoOnAdShowFailedEvent;
            IronSourceRewardedVideoEvents.onAdRewardedEvent += RewardedVideoOnAdRewardedEvent;
            IronSourceRewardedVideoEvents.onAdClickedEvent += RewardedVideoOnAdClickedEvent;
            IronSourceInterstitialEvents.onAdReadyEvent += InterstitialOnAdReadyEvent;
            IronSourceInterstitialEvents.onAdLoadFailedEvent += InterstitialOnAdLoadFailed;
            IronSourceInterstitialEvents.onAdOpenedEvent += InterstitialOnAdOpenedEvent;
            IronSourceInterstitialEvents.onAdClickedEvent += InterstitialOnAdClickedEvent;
            IronSourceInterstitialEvents.onAdShowSucceededEvent += InterstitialOnAdShowSucceededEvent;
            IronSourceInterstitialEvents.onAdShowFailedEvent += InterstitialOnAdShowFailedEvent;
            IronSourceInterstitialEvents.onAdClosedEvent += InterstitialOnAdClosedEvent;
        }

        private void OnDisable()
        {
            Actions.ShowInterstial -= ShowInterstial;
            Actions.ShowRewardedVideo -= ShowRewarded;
        }

        private void Update()
        {
            if (!_enableAds) return;
            _interstialTimer += Time.deltaTime;
            _interstialLoadTimer += Time.deltaTime;
        }

        public void TurnInterstialOff()
        {
            _isOn = false;
        }

        void OnApplicationPause(bool isPaused)
        {
            if (!_enableAds) return;
            IronSource.Agent.onApplicationPause(isPaused);
        }

        void LoadInterstial()
        {
            if (!_enableAds || !_isOn) return;
            Debug.Log("Start loading interstial");
            if (!IronSource.Agent.isInterstitialReady())
            {
                IronSource.Agent.loadInterstitial();
            }
            else
            {
                Debug.Log("Nothing to load. Interstial is already");
            }
            _interstialLoadTimer = 0;
        }

        public void ShowInterstial()
        {
            if (!_enableAds || !_isOn)
            {
                Debug.Log("[IronSource] Ads disabled - skipping interstitial");
                return;
            }
            Debug.Log("ShowInterstial request " + _interstialTimer.ToString("F2"));
            if (!IronSource.Agent.isInterstitialReady())
            {
                Debug.Log("Interstial is not ready");
                return;
            }
            if (_interstialTimer < _betweenInterstialTime) return;
            IronSource.Agent.showInterstitial();
            _interstialTimer = 0;
            Debug.Log("Interstial showed");
        }

        public void ShowRewarded()
        {
            if (!_enableAds)
            {
                Debug.Log("[IronSource] Ads disabled - simulating rewarded success");
                Actions.ShowRewardedVideoSuccess?.Invoke();
                return;
            }
            Debug.Log("ShowRewarded request");
            if (IronSource.Agent.isRewardedVideoAvailable())
            {
                IronSource.Agent.showRewardedVideo();
            }
            else
            {
                Debug.Log("unity-script: IronSource.Agent.isRewardedVideoAvailable - False");
                Actions.NoRewardedVideoAvailable?.Invoke();
            }
        }

        void SdkInitializationCompletedEvent()
        {
            Debug.Log("IronSource SDK Initialized successfully");
            IronSource.Agent.launchTestSuite();
            LoadInterstial();
        }

        private void ImpressionDataReadyEvent(IronSourceImpressionData impressionData)
        {
            AdjustAdRevenue adjustAdRevenue = new AdjustAdRevenue(AdjustConfig.AdjustAdRevenueSourceIronSource);
            adjustAdRevenue.setRevenue((double)impressionData.revenue, "USD");
            adjustAdRevenue.setAdRevenueNetwork(impressionData.adNetwork);
            adjustAdRevenue.setAdRevenueUnit(impressionData.adUnit);
            adjustAdRevenue.setAdRevenuePlacement(impressionData.placement);
            Adjust.trackAdRevenue(adjustAdRevenue);
        }

        #region RewardedAd callback handlers
        void RewardedVideoOnAdAvailable(IronSourceAdInfo adInfo) { }
        void RewardedVideoOnAdUnavailable() { }
        void RewardedVideoOnAdOpenedEvent(IronSourceAdInfo adInfo) { }
        void RewardedVideoOnAdClosedEvent(IronSourceAdInfo adInfo) { }
        void RewardedVideoOnAdRewardedEvent(IronSourcePlacement placement, IronSourceAdInfo adInfo)
        {
            Actions.ShowRewardedVideoSuccess?.Invoke();
        }
        void RewardedVideoOnAdShowFailedEvent(IronSourceError error, IronSourceAdInfo adInfo) { }
        void RewardedVideoOnAdClickedEvent(IronSourcePlacement placement, IronSourceAdInfo adInfo) { }
        #endregion

        #region Interstitial callback handlers
        void InterstitialOnAdReadyEvent(IronSourceAdInfo adInfo)
        {
            Debug.Log("IronSource: Interstial is ready");
        }
        void InterstitialOnAdLoadFailed(IronSourceError ironSourceError)
        {
            Debug.LogError("InterstitialOnAdShowFailedEvent " + ironSourceError.ToString());
            LoadInterstial();
        }
        void InterstitialOnAdOpenedEvent(IronSourceAdInfo adInfo) { }
        void InterstitialOnAdClickedEvent(IronSourceAdInfo adInfo) { }
        void InterstitialOnAdShowFailedEvent(IronSourceError ironSourceError, IronSourceAdInfo adInfo)
        {
            Debug.LogError("InterstitialOnAdShowFailedEvent " + ironSourceError.ToString());
            LoadInterstial();
        }
        void InterstitialOnAdClosedEvent(IronSourceAdInfo adInfo)
        {
            LoadInterstial();
        }
        void InterstitialOnAdShowSucceededEvent(IronSourceAdInfo adInfo) { }
        #endregion
    }
}