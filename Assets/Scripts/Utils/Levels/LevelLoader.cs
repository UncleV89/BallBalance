using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelLoader : MonoBehaviour
{
    public string levelName;

    public void LoadLevel()
    {
        LevelBuilder.PlayFromMenu(levelName);
        GameProgress.Current.completedLevels[levelName] = true;
        List<Level> levels = SaveManagerEditor.Load();        
        GameProgress.Current.lastLevel = levels.FindIndex(level => level.name == levelName);
        SaveManagerPlayer.Save();
    }

    public void LoadLastLevel()
    {
        List<Level> levels = SaveManagerEditor.Load();
        levelName = levels[GameProgress.Current.lastLevel].name;
        LoadLevel();
    }
}
