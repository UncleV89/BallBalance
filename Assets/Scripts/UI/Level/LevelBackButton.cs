using UnityEngine;
using UnityEngine.SceneManagement;

namespace MyGame.UI.LevelScene
{
    public class LevelBackButton : MonoBehaviour
    {
        public void BackToMenu()
        {
            LevelBuilder levelBuilder = FindObjectOfType<LevelBuilder>();
            Destroy(levelBuilder.gameObject);
            SceneManager.LoadScene("Menu");
        }
    }
}