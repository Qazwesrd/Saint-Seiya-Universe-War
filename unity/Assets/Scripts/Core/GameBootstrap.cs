using UnityEngine;

namespace SaintSeiya.Game.Core
{
    /// <summary>Minimal offline game bootstrap. Scene composition is added in later milestones.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        private static GameBootstrap _instance;

        [SerializeField, Min(30)] private int targetFrameRate = 60;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Application.targetFrameRate = Mathf.Clamp(targetFrameRate, 30, 120);
            QualitySettings.vSyncCount = 0;
        }

        private void OnApplicationQuit()
        {
            if (_instance == this)
                _instance = null;
        }
    }
}
