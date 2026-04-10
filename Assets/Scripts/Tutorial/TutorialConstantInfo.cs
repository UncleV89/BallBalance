using UnityEngine;

namespace MyGame.Tutorial
{
    [RequireComponent(typeof(Collider))]
    public class TutorialConstantInfo : MonoBehaviour
    {
        Collider _collider;
        [SerializeField]
        GameObject _uiPrefab;
        GameObject _uiPrefabInstance;
        public bool IsOn = false;

        void Awake()
        {
            _collider = GetComponent<Collider>();
            if (!_collider.isTrigger)
            {
                Debug.LogError("Collider should be set up as Trigger");
            }
            if (_uiPrefab == null)
            {
                Debug.LogError("UI prefab not set");
            }
        }

        // TODO: Remove direct dependency
        private void Update()
        {
            if (!IsOn) return;
            if (Input.GetMouseButtonDown(0))
            {
                Actions.UnpauseGame?.Invoke();
                _uiPrefabInstance.SetActive(false);
            }
            if (Input.GetMouseButtonUp(0))
            {
                Actions.PauseGame?.Invoke();
                _uiPrefabInstance.SetActive(true);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!(other.CompareTag("Player") && (!other.isTrigger))) return;
            if (_uiPrefabInstance == null)
            {
                GameObject canvas = GameObject.Find("UI");
                _uiPrefabInstance = Instantiate(_uiPrefab, canvas.transform);
                _uiPrefabInstance.transform.SetSiblingIndex(canvas.transform.childCount); // Made it so the finger would fold at the end of the canvas hierarchy, otherwise it was hiding under the button. It was like this (_uiPrefabInstance.transform.SetSiblingIndex(0);)
                IsOn = true;
            }
            _uiPrefabInstance.SetActive(true);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!(other.CompareTag("Player") && (!other.isTrigger))) return;
        }

        private void OnDestroy()
        {
            Destroy(_uiPrefabInstance);
            Actions.UnpauseGame?.Invoke();
        }
    }
}