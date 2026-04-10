using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    public TextMeshProUGUI display;
    [Range(0, 1)]
    public float smooth = 0.5f; 

    /*private int time = 0;
    private int min = 0;
    private int max = 0;*/

    private int lastFPS;

    private void Awake()
    {
        if (!Debug.isDebugBuild)
        {
            gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        lastFPS = GetCurrentFPS();
    }

    private void Update()
    {
        int currentFPS = (int)Mathf.Lerp(GetCurrentFPS(),lastFPS, smooth);
        lastFPS = currentFPS;

        string text = $"{ currentFPS } fps";
        display.SetText(text);

        //min = Mathf.Min(min, currentFPS);
        //max = Mathf.Max(max, currentFPS);
        /*if (time != (int)Time.time)
        {
            time = (int)Time.time;
            min = int.MaxValue;
            max = 0;
        }*/
        //string text = $"{currentFPS} fps (min {min}, max {max})";
    }

    public static int GetCurrentFPS()
    {
        return (int)(1f / Time.unscaledDeltaTime);
    }
}
