using UnityEngine;

namespace MyGame.Analytics
{
    public class FirebaseSetup : MonoBehaviour
    {
        [Header("=== SETTINGS FOR PUBLISHER ===")]
        [Tooltip("Enable Firebase analytics. Disable for testing.")]
        [SerializeField] private bool _enableAnalytics = false;

        private static Firebase.FirebaseApp app;
        private LevelManager _levelManagerCache;
        bool _isReady = false;
        int _delayedStartLevel = -1;

        private LevelManager _levelManager
        {
            get
            {
                if (_levelManagerCache == null)
                {
                    _levelManagerCache = LevelManager.Instance;
                }
                return _levelManagerCache;
            }
        }

        void OnEnable()
        {
            Actions.OnLevelStarted += SendLevelStarted;
            Actions.OnLevelWon += SendLevelWon;
            Actions.OnLevelFailed += SendLevelFailed;
            Actions.OnLevelRestarted += SendLevelRestarted;
            Actions.OnReviveFinished += SendRevived;
        }

        void OnDisable()
        {
            Actions.OnLevelStarted -= SendLevelStarted;
            Actions.OnLevelWon -= SendLevelWon;
            Actions.OnLevelFailed -= SendLevelFailed;
            Actions.OnLevelRestarted -= SendLevelRestarted;
            Actions.OnReviveFinished -= SendRevived;
        }

        void Start()
        {
            if (!_enableAnalytics)
            {
                Debug.Log("[Firebase] Analytics DISABLED (enable _enableAnalytics in Inspector)");
                return;
            }

            if (app != null)
            {
                Destroy(gameObject);
                return;
            }
            Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task => {
                var dependencyStatus = task.Result;
                if (dependencyStatus == Firebase.DependencyStatus.Available)
                {
                    app = Firebase.FirebaseApp.DefaultInstance;
                    _isReady = true;

                    if (_delayedStartLevel > 0)
                    {
                        Firebase.Analytics.FirebaseAnalytics.LogEvent(
                            Firebase.Analytics.FirebaseAnalytics.EventLevelStart,
                            new Firebase.Analytics.Parameter("LevelName", "L" + _delayedStartLevel),
                            new Firebase.Analytics.Parameter("LevelStart", 1)
                        );
                        _delayedStartLevel = -1;
                    }
                }
                else
                {
                    UnityEngine.Debug.LogError(System.String.Format(
                      "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
                }
            });
        }

        void SendLevelStarted()
        {
            if (!_enableAnalytics) return;
            Debug.Log("Firebase: LevelStart {LevelName: L" + _levelManager.DisplayLevel);
            if (_isReady)
            {
                Firebase.Analytics.Parameter[] parameters = new Firebase.Analytics.Parameter[] {
                    new Firebase.Analytics.Parameter("LevelName", "L" + _levelManager.DisplayLevel),
                    new Firebase.Analytics.Parameter("LevelStart", 1)
                };
                Firebase.Analytics.FirebaseAnalytics.LogEvent(Firebase.Analytics.FirebaseAnalytics.EventLevelStart, parameters);
            }
            else
            {
                _delayedStartLevel = _levelManager.DisplayLevel;
            }
        }

        void SendLevelWon()
        {
            if (!_enableAnalytics) return;
            Debug.Log("Firebase: LevelFinished {LevelName: L" + _levelManager.DisplayLevel);
            if (!_isReady) return;
            Firebase.Analytics.FirebaseAnalytics.LogEvent(
                "level_finished",
                new Firebase.Analytics.Parameter("LevelName", "L" + _levelManager.DisplayLevel),
                new Firebase.Analytics.Parameter("LevelFinished", 1)
            );
        }

        void SendLevelFailed()
        {
            if (!_enableAnalytics) return;
            Debug.Log("Firebase: LevelFailed {LevelName: L" + _levelManager.DisplayLevel);
            if (!_isReady) return;
            Firebase.Analytics.FirebaseAnalytics.LogEvent(
                "level_failed",
                new Firebase.Analytics.Parameter("LevelName", "L" + _levelManager.DisplayLevel),
                new Firebase.Analytics.Parameter("LevelFailed", 1)
            );
        }

        void SendLevelRestarted()
        {
            if (!_enableAnalytics) return;
            Debug.Log("Firebase: LevelRestarted {LevelName: L" + _levelManager.DisplayLevel);
            if (!_isReady) return;
            Firebase.Analytics.FirebaseAnalytics.LogEvent(
                "level_restarted",
                new Firebase.Analytics.Parameter("LevelName", "L" + _levelManager.DisplayLevel),
                new Firebase.Analytics.Parameter("LevelRestarted", 1)
            );
        }

        void SendRevived()
        {
            if (!_enableAnalytics) return;
            Debug.Log("Firebase: Revive clicked {LevelName: L" + _levelManager.DisplayLevel);
            if (!_isReady) return;
            Firebase.Analytics.FirebaseAnalytics.LogEvent(
                "revived",
                new Firebase.Analytics.Parameter("LevelName", "L" + _levelManager.DisplayLevel),
                new Firebase.Analytics.Parameter("Revive", 1)
            );
        }
    }
}