using System.Collections;
using System.Collections.Generic;
using UnityAtoms.BaseAtoms;
using UnityEngine;

namespace Game.Utils.SaveLoad.SO
{
    [CreateAssetMenu(menuName = "Game/SaveSystem", fileName = "SaveSystem")]
    public class SaveCollectionSO : ScriptableObject
    {
        [SerializeField] private AtomList _collection;
        [SerializeField] private VoidEvent _saveAll;

        private void OnEnable()
        {
            _saveAll?.Register(Save);
        }

        private void OnDisable()
        {
            _saveAll?.Unregister(Save);
        }

        public void Save()
        {
            int i = 0;
            foreach (var e in _collection.Value)
            {
                SaveServices.Save(e.BaseValue, "data" + i);
                i++;
            }
        }

        public void Load()
        {
            int i = 0;
            foreach (var e in _collection.Value)
            {
                var res = SaveServices.Load(e.BaseValue.GetType(), "data" + i);
                if (res != null)
                {
                    e.BaseValue = res;
                }
                i++;
            }
        }
    }
}