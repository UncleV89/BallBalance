using UnityEngine;

namespace MyGame.Analytics
{
    public class AnalyticsManager : MonoBehaviour
    {
        private static AnalyticsManager instance;

        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            else
            {
                instance = this;
            }

            DontDestroyOnLoad(this.gameObject);
        }
    }
}
