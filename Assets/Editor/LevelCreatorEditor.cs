using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LevelCreator))]
public class LevelCreatorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        LevelCreator creator = (LevelCreator)target;

        EditorGUILayout.HelpBox("You have to do any changes to save this level!", MessageType.Warning);

        creator.levelName = GUILayout.TextField(creator.levelName);

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Create"))
        {
            LevelBuilder builder = creator.GetComponentInChildren<LevelBuilder>();

            builder.Clear();
            DestroyImmediate(GameObject.Find(LevelBuilder.objectParentName));

            builder.levelFilePath = "/Levels/LevelFiles/" + creator.levelName + ".lvl";
            builder.BuildFromFile();
        }
        if (GUILayout.Button("Clear"))
        {
            LevelBuilder builder = creator.GetComponentInChildren<LevelBuilder>();
            builder.Clear();
            DestroyImmediate(GameObject.Find(LevelBuilder.objectParentName));
        }
        GUILayout.EndHorizontal();
    }
}
