using UnityEngine;
using TMPro;
using UnityAtoms;

namespace Game.Utils.UI
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class TextLabelUpdater : MonoBehaviour
    {
        public string Text = "";
        private TextMeshProUGUI _textLabel;

        private void Awake()
        {
            _textLabel = GetComponent<TextMeshProUGUI>();
        }

        public void UpdateText(AtomBaseVariable atom)
        {
            _textLabel?.SetText(string.Format(Text, atom.BaseValue.ToString()));
        }
    }
}