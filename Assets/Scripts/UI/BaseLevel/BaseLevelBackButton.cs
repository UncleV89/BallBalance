using UnityEngine;
using UnityEngine.SceneManagement;

namespace MyGame.UI.BaseLevelScene
{
    public class BaseLevelBackButton : MonoBehaviour
    {
        public void BackToEditor()
        {
            LevelBuilder levelBuilder = FindObjectOfType<LevelBuilder>();
            Destroy(levelBuilder.gameObject);
            SceneManager.LoadScene("EditorScene");
        }
    }
}