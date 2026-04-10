using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Log : MonoBehaviour
{
    public bool showInConsole;

    static Text log;
    static Log singlenton;

    private void Awake()
    {
        if (singlenton != null)
            Debug.LogWarning(singlenton + " is already singlenton.");
        else
            singlenton = this;

        if (log != null)
            Debug.LogWarning(log + " is already log.");
        else
            log = GetComponent<Text>();
    }

    public static void Print(string msg)
    {
        log.text = msg + "\n" + log.text;
        if (singlenton.showInConsole)
            Debug.Log("Log: " + msg);
    }    
}
