using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyGame.GameElements;

public class RestartButton : MonoBehaviour
{
    private void Awake()
    {
        BallScript.OnDeath += OnBallDeath;
        gameObject.SetActive(false);
    }

    public void RestartLevel()
    {
        SceneLoader.LoadCurrentScene();
    }

    private void OnBallDeath(/*BallScript.DeathType deathType, Vector3 position*/)
    {
        gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        BallScript.OnDeath -= OnBallDeath;
    }
}
