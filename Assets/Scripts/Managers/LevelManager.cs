using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyGame.UI;
using MyGame.GameElements;

namespace MyGame
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [SerializeField] LevelScreensController _levelScreenController;
        [SerializeField] GameObject _ballPrefab;

        List<GameObject> _levelPrefabs;
        SOLevelSequence _levelSequence;

        SmoothCamera _smoothCamera;
        GameObject _currentLevelPrefab;
        int _currentLevelNumber = 0;
        int _levelNumberToRestart = 2;
        public int DisplayLevel => _currentLevelNumber + 1;

        [SerializeField] int _manualLevelNumber = 0;

        GameObject _ball;
        [SerializeField] Vector3 _ballDefaultInitialPosition = new Vector3(2.93919992f, 6.03719997f, 2.94499993f);
        private Vector3 _ballInitialPosition;
        bool _isDead = false;
        public bool IsGamePaused { get; private set; } = false;

        void OnEnable()
        {
            Actions.OnDeath += OnDeathHandler;
            Actions.PauseGame += PauseGame;
            Actions.UnpauseGame += UnpauseGame;
            Actions.OnLevelWon += OnLevelWonHandler;
            Actions.OnStartRevive += Revive;
        }

        void OnDisable()
        {
            Actions.OnDeath -= OnDeathHandler;
            Actions.PauseGame -= PauseGame;
            Actions.UnpauseGame -= UnpauseGame;
            Actions.OnLevelWon -= OnLevelWonHandler;
            Actions.OnStartRevive -= Revive;
        }

        void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;
            if (_levelScreenController == null)
            {
                Debug.LogError("Set level ui controller");
                return;
            }
            if (_ballPrefab == null)
            {
                Debug.LogError("Set Ball GameObject Prefab");
                return;
            }
            _levelSequence = Resources.Load<SOLevelSequence>("LevelSequence");
            if (_levelSequence == null)
            {
                Debug.LogWarning("Level sequence is not set");
            }
            _levelPrefabs = _levelSequence.LevelPrefabs;
            _smoothCamera = Camera.main.GetComponent<SmoothCamera>();
            if (_smoothCamera == null)
            {
                Debug.LogError("SmoothCamera not found");
            }
            SaveManagerPlayer.Load();
            if (GameProgress.Current.lastLevel < 1)
            {
                GameProgress.Current.lastLevel = 1;
            }
        }

        private void Start()
        {
            StartLevel();
        }

        public void StartLevel()
        {
            Control.IsOn = true;
            _Collect.score = 0;
            SetLevelNumber();
            if (Debug.isDebugBuild)
            {
                if (_manualLevelNumber > 0)
                {
                    _currentLevelNumber = _manualLevelNumber - 1;
                }
            }
            ClearLevel();
            Debug.Log("Loading Level #" + _currentLevelNumber);
            _currentLevelPrefab = Instantiate(_levelPrefabs[_currentLevelNumber]);
            if (_currentLevelPrefab == null)
            {
                Debug.LogError("Level Prefab for level " + _levelSequence.LevelFileNames[_currentLevelNumber] + " is not set");
            }
            _ballInitialPosition = _ballDefaultInitialPosition;
            Transform ballStartingPoint = _currentLevelPrefab.transform.Find("BallStartingPoint");
            if (ballStartingPoint != null)
            {
                _ballInitialPosition = ballStartingPoint.position;
            }
            _ball = Instantiate(_ballPrefab, _ballInitialPosition, Quaternion.identity);
            _smoothCamera.SetTarget(_ball.transform);
            _isDead = false;
            _levelScreenController.ActivateLevelPanel();
            Actions.OnLevelStarted?.Invoke();
        }

        public void Restart()
        {
            Actions.OnLevelRestarted?.Invoke();
            StartLevel();
        }

        public void IncreaseLevelNumber()
        {
            GameProgress.Current.lastLevel += 1;
            SetLevelNumber();
            SaveManagerPlayer.Save();
            Debug.Log("Level Increased: Gameprogress level " + GameProgress.Current.lastLevel + " LevelManager level " + _currentLevelNumber);
        }

        /// <summary>
        /// Оставлен для обратной совместимости (UnityEvents).
        /// </summary>
        public void IcreaseLevelNumber() => IncreaseLevelNumber();

        public void NextLevel()
        {
            IncreaseLevelNumber();
            StartLevel();
        }

        void ClearLevel()
        {
            Destroy(_currentLevelPrefab);
            Destroy(_ball);
            GameObject go = GameObject.Find("ObjectParent");
            Destroy(go);
        }

        void OnDeathHandler()
        {
            if (!_isDead)
            {
                Actions.OnLevelFailed?.Invoke();
                _levelScreenController.ActivateLossPanel();
            }
            _isDead = true;
        }

        private void SetLevelNumber()
        {
            _currentLevelNumber = GameProgress.Current.lastLevel - 1;
            if (_currentLevelNumber >= _levelPrefabs.Count)
            {
                _currentLevelNumber = _levelNumberToRestart + _currentLevelNumber % (_levelPrefabs.Count - _levelNumberToRestart);
            }
        }

        public void PauseGame()
        {
            Time.timeScale = 0;
            IsGamePaused = true;
        }

        public void UnpauseGame()
        {
            Time.timeScale = 1f;
            IsGamePaused = false;
        }

        public void OnLevelWonHandler()
        {
            _levelScreenController.ActivateWinPanel();
        }

        public void Revive()
        {
            ReviveComponent rc = _ball.GetComponent<ReviveComponent>();
            if (rc == null)
            {
                Debug.Log("Revive Component is missing");
                return;
            }
            Vector3 bornPos = rc.BornPos;
            Destroy(_ball);
            _ballInitialPosition = _ballDefaultInitialPosition;
            Transform ballStartingPoint = _currentLevelPrefab.transform.Find("BallStartingPoint");
            if (ballStartingPoint != null)
            {
                _ballInitialPosition = ballStartingPoint.position;
            }
            bornPos.y = _ballInitialPosition.y;
            _ball = Instantiate(_ballPrefab, bornPos, Quaternion.identity);
            _smoothCamera.SetTarget(_ball.transform);
            _isDead = false;
            _levelScreenController.ActivateLevelPanel();
            Control.IsOn = true;
            Actions.OnReviveFinished?.Invoke();
        }

        public void SwitchToLevel(int N)
        {
            if (Debug.isDebugBuild)
            {
                GameProgress.Current.lastLevel = N;
                SaveManagerPlayer.Save();
                StartLevel();
                Debug.Log("Manual switch to level " + N);
            }
        }
    }
}
