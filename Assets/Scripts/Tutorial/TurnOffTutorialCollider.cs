using UnityEngine;

namespace MyGame.Tutorial
{
    [RequireComponent(typeof(Collider))]
    public class TurnOffTutorialCollider : MonoBehaviour
    {
        [SerializeField] Collider _tutorialCollider;
        private TutorialConstantInfo _tutorialInfo;

        void Awake()
        {
            Collider collider = GetComponent<Collider>();
            if (!collider.isTrigger)
            {
                Debug.LogError("Collider should be set up as Trigger");
            }
            if (_tutorialCollider == null)
            {
                Debug.LogError("TutorialCollider not set");
            }
            _tutorialInfo = _tutorialCollider.GetComponent<TutorialConstantInfo>();
            if (_tutorialInfo == null)
            {
                Debug.LogError("TutorialCollider shoud have TutorialConstantInfo component");
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!(other.CompareTag("Player") && (!other.isTrigger))) return;
            _tutorialInfo.IsOn = false;
        }
    }
}