using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class LevelList : MonoBehaviour
{
    public GameObject buttonPrefab;

    public Sprite completedLevelSprite;
    public Sprite uncompletedLevelSprite;

    private void OnEnable()
    {
        Level[] levels;
        try
        {
            levels = SaveManagerLevels.GetLevels();
        }
        catch(DirectoryNotFoundException e)
        {
            levels = new Level[0];
        }

        int count = 0;
        foreach (Level level in levels)
        {
            CreateButton(++count, level.name, IsCompleted(level.name));
        }
    }

    private void CreateButton(int index, string name, bool completed)
    {
        var position = transform.position;
        var rotation = transform.rotation;
        GameObject button = Instantiate(buttonPrefab, position, rotation, transform);
        button.GetComponent<LevelLoader>().levelName = name;
        button.GetComponentInChildren<Text>().text = index.ToString();
        if (completed)
            button.GetComponent<Image>().sprite = completedLevelSprite;
        else
            button.GetComponent<Image>().sprite = uncompletedLevelSprite;
    }

    private void OnDisable()
    {
        while (transform.childCount > 0)
            DestroyImmediate(transform.GetChild(0).gameObject);
    }

    private bool IsCompleted(string name)
    {
        bool result;
        bool isFound = GameProgress.Current.completedLevels.TryGetValue(name, out result);
        return isFound && result;
    }
}
