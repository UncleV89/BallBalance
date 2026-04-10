using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewBuildBundle", menuName = "Create build bundle", order = 200)]
public class LevelBuildBundle : ScriptableObject
{
    public static LevelBuildBundle current;
    public GameObject buttonExample;
    public BuildComponent[] buildComponents;
}

[Serializable]
public class BuildComponent
{
    public enum objType { pillar = 0, collect = 1, enemy = 2, empty }
    public objType type;
    public GameObject prefab;
    public GameObject prefabPlayable;
    public Sprite icon;
    [HideInInspector] public int index;
    public int layer;
}