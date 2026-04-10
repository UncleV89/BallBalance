using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelButton : MonoBehaviour
{
    public void SendLevelIndex()
    {
        int index = Convert.ToInt32(name);
        UIManager.LoadLevelToEditor(index);
    }
}
