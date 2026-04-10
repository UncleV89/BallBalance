using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayLevelButton : MonoBehaviour
{
    public void SetIndexAndPlay()
    {
        int index = Convert.ToInt32(name);
        LevelBuilder.levelName = SaveManagerEditor.savedLevels[index].name;
        LevelBuilder.PlayFromLevelEditor();
    }
}
