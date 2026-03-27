// Location: Assets/Scripts/Core/SceneController.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

namespace SpaceConquest
{
    /// <summary>
    /// Manages scene loading and transitions
    /// </summary>
    public class SceneController : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static SceneController Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SCENE NAMES
        // ═══════════════════════════════════════════
        
        public const string SCENE_SPLASH = "SplashScene";
        public const string SCENE_MAIN_MENU = "MainMenuScene";
        public const string SCENE_GAMEPLAY = "GameplayScene";
        public const string SCENE_LEVEL_SELECT = "LevelSelectScene";
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ TRANSITION SETTINGS ═══")]
        [SerializeField] private float fadeInDuration = 0.5f;
        [SerializeField] private float fadeOutDuration = 0.5f;
        [SerializeField] private float minimumLoadTime = 0.5f;
        
        [Header("═══ LOADING SCREEN ═══")]
        [SerializeField] private GameObject loadingScreenPrefab;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private bool isLoading = false;
        private GameObject loadingScreen;
        private CanvasGroup loadingCanvasGroup;
        
        // ═══════════════════════════════════════════
        // EVENTS
        // ═══════════════════════════════════════════
        
        public event Action<string> OnSceneLoadStarted;
        public event Action<string> OnSceneLoadCompleted;
        public event Action<float> OnLoadProgress;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public bool IsLoading => isLoading;
        public string CurrentSceneName => SceneManager.GetActiveScene().name;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                CreateLoadingScreen();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        // ═══════════════════════════════════════════
        // LOADING SCREEN
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Create loading screen if prefab provided
        /// </summary>
        private void CreateLoadingScreen()
        {
            if (loadingScreenPrefab != null)
            {
                loadingScreen = Instantiate(loadingScreenPrefab, transform);
                loadingCanvasGroup = loadingScreen.GetComponent<CanvasGroup>();
                
                if (loadingCanvasGroup == null)
                {
                    loadingCanvasGroup = loadingScreen.AddComponent<CanvasGroup>();
                }
                
                loadingScreen.SetActive(false);
            }
        }
        
        /// <summary>
        /// Show loading screen with fade
        /// </summary>
        private IEnumerator ShowLoadingScreen()
        {
            if (loadingScreen == null) yield break;
            
            loadingScreen.SetActive(true);
            loadingCanvasGroup.alpha = 0f;
            
            float elapsed = 0f;
            while (elapsed < fadeInDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                loadingCanvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeInDuration);
                yield return null;
            }
            
            loadingCanvasGroup.alpha = 1f;
        }
        
        /// <summary>
        /// Hide loading screen with fade
        /// </summary>
        private IEnumerator HideLoadingScreen()
        {
            if (loadingScreen == null) yield break;
            
            float elapsed = 0f;
            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                loadingCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeOutDuration);
                yield return null;
            }
            
            loadingCanvasGroup.alpha = 0f;
            loadingScreen.SetActive(false);
        }
        
        // ═══════════════════════════════════════════
        // SCENE LOADING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Load scene by name
        /// </summary>
        public void LoadScene(string sceneName)
        {
            if (isLoading)
            {
                if (showDebugInfo)
                    Debug.Log($"[SceneController] Already loading a scene");
                return;
            }
            
            StartCoroutine(LoadSceneAsync(sceneName));
        }
        
        /// <summary>
        /// Load scene async with loading screen
        /// </summary>
        private IEnumerator LoadSceneAsync(string sceneName)
        {
            isLoading = true;
            OnSceneLoadStarted?.Invoke(sceneName);
            
            if (showDebugInfo)
                Debug.Log($"[SceneController] Loading scene: {sceneName}");
            
            // Show loading screen
            yield return StartCoroutine(ShowLoadingScreen());
            
            // Start loading
            float startTime = Time.unscaledTime;
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            asyncLoad.allowSceneActivation = false;
            
            // Wait for load
            while (asyncLoad.progress < 0.9f)
            {
                OnLoadProgress?.Invoke(asyncLoad.progress);
                yield return null;
            }
            
            // Ensure minimum load time
            float elapsed = Time.unscaledTime - startTime;
            if (elapsed < minimumLoadTime)
            {
                yield return new WaitForSecondsRealtime(minimumLoadTime - elapsed);
            }
            
            // Activate scene
            asyncLoad.allowSceneActivation = true;
            
            while (!asyncLoad.isDone)
            {
                yield return null;
            }
            
            OnLoadProgress?.Invoke(1f);
            
            // Hide loading screen
            yield return StartCoroutine(HideLoadingScreen());
            
            isLoading = false;
            OnSceneLoadCompleted?.Invoke(sceneName);
            
            if (showDebugInfo)
                Debug.Log($"[SceneController] Scene loaded: {sceneName}");
        }
        
        /// <summary>
        /// Load scene immediately (no loading screen)
        /// </summary>
        public void LoadSceneImmediate(string sceneName)
        {
            if (showDebugInfo)
                Debug.Log($"[SceneController] Loading scene immediately: {sceneName}");
            
            SceneManager.LoadScene(sceneName);
        }
        
        // ═══════════════════════════════════════════
        // CONVENIENCE METHODS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Load main menu scene
        /// </summary>
        public void LoadMainMenu()
        {
            LoadScene(SCENE_MAIN_MENU);
        }
        
        /// <summary>
        /// Load gameplay scene
        /// </summary>
        public void LoadGameplay()
        {
            LoadScene(SCENE_GAMEPLAY);
        }
        
        /// <summary>
        /// Load level select scene
        /// </summary>
        public void LoadLevelSelect()
        {
            LoadScene(SCENE_LEVEL_SELECT);
        }
        
        /// <summary>
        /// Reload current scene
        /// </summary>
        public void ReloadCurrentScene()
        {
            LoadScene(CurrentSceneName);
        }
        
        // ═══════════════════════════════════════════
        // ADDITIVE LOADING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Load scene additively (for UI overlays)
        /// </summary>
        public void LoadSceneAdditive(string sceneName)
        {
            StartCoroutine(LoadSceneAdditiveAsync(sceneName));
        }
        
        private IEnumerator LoadSceneAdditiveAsync(string sceneName)
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            
            while (!asyncLoad.isDone)
            {
                yield return null;
            }
            
            if (showDebugInfo)
                Debug.Log($"[SceneController] Additive scene loaded: {sceneName}");
        }
        
        /// <summary>
        /// Unload additively loaded scene
        /// </summary>
        public void UnloadScene(string sceneName)
        {
            StartCoroutine(UnloadSceneAsync(sceneName));
        }
        
        private IEnumerator UnloadSceneAsync(string sceneName)
        {
            AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(sceneName);
            
            while (!asyncUnload.isDone)
            {
                yield return null;
            }
            
            if (showDebugInfo)
                Debug.Log($"[SceneController] Scene unloaded: {sceneName}");
        }
    }
}