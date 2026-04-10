using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class GameProgress 
{
    public static GameProgress Current;

    public int lastLevel;
    public Dictionary<string, bool> completedLevels;
}
