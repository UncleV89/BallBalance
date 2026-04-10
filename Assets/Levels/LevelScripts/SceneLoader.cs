using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static int lastSceneBuildIndex;
    public static int currentSceneBuildIndex;

    public static void LoadScene(int sceneBuildIndex)
    {
        SceneManager.LoadScene(sceneBuildIndex);
    }

    public static void LoadCurrentScene()
    {
        LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void _LoadScene(int sceneBuildIndex)
    {
        LoadScene(sceneBuildIndex);
    }

    public static void LoadLastScene()
    {
        LoadScene(lastSceneBuildIndex);
    }

    private void Start()
    {
        lastSceneBuildIndex = currentSceneBuildIndex;
        currentSceneBuildIndex = SceneManager.GetActiveScene().buildIndex;
    }
}
