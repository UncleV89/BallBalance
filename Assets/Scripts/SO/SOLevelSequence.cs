using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyGame
{
    [CreateAssetMenu(fileName = "LevelSequence", menuName = "ScriptableObjects/LevelSequence")]
    public class SOLevelSequence : ScriptableObject
    {
        public List<string> LevelFileNames;
        public List<GameObject> LevelPrefabs;
    }
}
