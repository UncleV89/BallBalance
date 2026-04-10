using DG.Tweening;
using UnityEngine;

namespace MyGame.Tutorial
{
    public class TutorialVideoPanelController : MonoBehaviour
    {
        Sequence _seq;
        [SerializeField] GameObject _btn;
        [SerializeField] GameObject _loading;

        private void OnEnable()
        {
            Control.IsOn = false;
        }

        private void OnDisable()
        {
            Control.IsOn = true;
        }

        void Start()
        {
            if (_btn == null)
            {
                Debug.LogError("Button is not set");
            }
            _seq = DOTween.Sequence();
            _seq.AppendInterval(5);
            _seq.OnComplete(() => { _btn.SetActive(true); _loading.SetActive(false); });
        }
    }
}