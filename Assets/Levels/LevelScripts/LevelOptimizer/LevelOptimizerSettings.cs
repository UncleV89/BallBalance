using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LevelOptimizer))]
[RequireComponent(typeof(PillarLifter))]
public class LevelOptimizerSettings : MonoBehaviour
{
    public float visibleDictance;
    public float visibleDictanceOffset;
    public float ellipsRadious;
    public Vector2 ellipsShape;
    public Vector2 ellipsOffset;

    public PillarLifter pillarLifter;
    public LevelOptimizer levelOptimizer;
}
