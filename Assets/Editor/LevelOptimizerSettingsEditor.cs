using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LevelOptimizerSettings))]
public class LevelOptimizerSettingsEditor : Editor
{
    public override void OnInspectorGUI()
    {
        LevelOptimizerSettings settings = (LevelOptimizerSettings)target;

        if (!Application.isPlaying)
        {
            if (settings.gameObject.activeSelf)
            {
                EditorGUILayout.HelpBox("Set active to false for this GO, when you end up.", MessageType.Warning);
            }
            else if (!settings.gameObject.activeSelf)
            {
                EditorGUILayout.HelpBox("If you want to change smth, set active to true for this GO.", MessageType.Info);
            }
        }
        PillarLifter pillarLifter = settings.pillarLifter;
        LevelOptimizer levelOptimizer = settings.levelOptimizer;

        if (pillarLifter == null || levelOptimizer == null)
        {
            pillarLifter = settings.pillarLifter = settings.GetComponent<PillarLifter>();
            levelOptimizer = settings.levelOptimizer = settings.GetComponent<LevelOptimizer>();
        }

        settings.visibleDictanceOffset = EditorGUILayout.FloatField("Visible dictance offset", settings.visibleDictanceOffset);

        pillarLifter.ellipsRadious = EditorGUILayout.FloatField("Ellips radious", pillarLifter.ellipsRadious);
        pillarLifter.checkRadiousOffset = EditorGUILayout.FloatField("Check offset", pillarLifter.checkRadiousOffset);
        pillarLifter.ellipsShape = EditorGUILayout.Vector2Field("Ellips shape", pillarLifter.ellipsShape);
        pillarLifter.ellipsOffset = EditorGUILayout.Vector2Field("Ellips offset", pillarLifter.ellipsOffset);
        pillarLifter.forwardCoefficient = EditorGUILayout.FloatField("Forward coefficient", pillarLifter.forwardCoefficient);

        levelOptimizer.visibleDistance = pillarLifter.ellipsRadious * pillarLifter.ellipsShape.y + settings.visibleDictanceOffset;
        levelOptimizer.visiblePositionOffset = new Vector3(pillarLifter.ellipsOffset.x, 0, pillarLifter.ellipsOffset.y);
    }
}