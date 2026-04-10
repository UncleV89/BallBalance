using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CommandManager : MonoBehaviour
{
    [ContextMenu("Reset Progress")]
    public void ResetProgress()
    {
        GameProgress.Current.lastLevel = 1;
        SaveManagerPlayer.Save(); // TODO: Remove static dependency
        Debug.Log("Progress has been successfully reset");
    }
}
