using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnButton : MonoBehaviour
{
    public void Return()
    {
        LevelBuilder levelBuilder = FindObjectOfType<LevelBuilder>();
        Destroy(levelBuilder.gameObject);
        //SceneLoader.LoadLastScene();
        SceneManager.LoadScene("Menu");
    }
}
