using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Helper
{ 
    public static T[] GetComponentsInScene<T>()
    {
        List<T> components = new List<T>();
        foreach (GameObject go in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            T[] range = go.GetComponentsInChildren<T>(true);
            if (range != null)
            {
                components.AddRange(range);
            }
        }
        return components.ToArray();
    }
}

