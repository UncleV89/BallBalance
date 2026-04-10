using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuUIController : MonoBehaviour
{
    [SerializeField] GameObject _editorButton;

    private void Awake()
    {
        if (!Debug.isDebugBuild)
        {
            _editorButton?.SetActive(false);
        }
    }

    public void StartPlayLevel()
    {
        SceneManager.LoadScene("Level");
    }
}
