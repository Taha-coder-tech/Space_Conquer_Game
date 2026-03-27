// Location: Assets/Scripts/Core/Bootstrap.cs
using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Initializes all persistent managers on game start
    /// Place this in the Splash Scene on an empty GameObject
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {
        [Header("═══ PERSISTENT MANAGERS PREFAB ═══")]
        [SerializeField] private GameObject persistentManagersPrefab;
        
        [Header("═══ SETTINGS ═══")]
        [SerializeField] private float splashDuration = 2f;
        [SerializeField] private string nextScene = "MainMenuScene";
        
        private static bool isInitialized = false;
        
        private void Awake()
        {
            // Only initialize once
            if (isInitialized)
            {
                // Already initialized, skip to next scene
                LoadNextScene();
                return;
            }
            
            // Initialize managers
            InitializeManagers();
            
            isInitialized = true;
        }
        
        private void Start()
        {
            // Wait for splash duration then load main menu
            Invoke(nameof(LoadNextScene), splashDuration);
        }
        
        private void InitializeManagers()
        {
            // Instantiate persistent managers
            if (persistentManagersPrefab != null)
            {
                GameObject managers = Instantiate(persistentManagersPrefab);
                managers.name = "PersistentManagers";
                DontDestroyOnLoad(managers);
            }
            else
            {
                Debug.LogError("[Bootstrap] Persistent Managers prefab not assigned!");
            }
            
            // Set target frame rate
            Application.targetFrameRate = 60;
            
            // Prevent screen from sleeping
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            
            Debug.Log("[Bootstrap] Game initialized!");
        }
        
        private void LoadNextScene()
        {
            if (SceneController.Instance != null)
            {
                SceneController.Instance.LoadScene(nextScene);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(nextScene);
            }
        }
    }
}