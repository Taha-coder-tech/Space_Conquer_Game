using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Initializes the game properly using existing systems
    /// MUST RUN FIRST - Uses Script Execution Order -100
    /// </summary>
    public class ProperGameInitializer : MonoBehaviour
    {
        [Header("═══ SETUP ═══")]
        [SerializeField] private bool autoStart = true;
        [SerializeField] private int startLevel = 1;
        
        private void Awake()
        {
            // Wait a frame to let AutoSetupManagers create managers first
            if (autoStart)
            {
                Invoke(nameof(InitializeGame), 0.1f);
            }
        }
        
        private void InitializeGame()
        {
            Debug.Log("=== PROPER GAME INITIALIZATION ===");
            
            // Disable temporary scripts
            DisableTemporaryScripts();
            
            // Check managers
            bool managersOK = CheckManagers();
            
            if (!managersOK)
            {
                Debug.LogError("❌ CRITICAL: Managers missing! Cannot start game.");
                Debug.LogError("Please add missing managers to the scene!");
                return;
            }
            
            // Start game
            StartGame();
        }
        
        private void DisableTemporaryScripts()
        {
            Debug.Log("=== DESTROYING TEMPORARY SCRIPTS (NOT MANAGERS) ===");
            
            int destroyed = 0;
            
            // Destroy ONLY the script components, NOT the GameObjects
            // This preserves managers while removing temporary scripts
            
            // Destroy SimpleGameStarter components
            SimpleGameStarter[] starters = FindObjectsOfType<SimpleGameStarter>(true);
            foreach (var s in starters)
            {
                DestroyImmediate(s);
                destroyed++;
            }
            
            // Destroy SimplePlanetColorizer components
            SimplePlanetColorizer[] colorizers = FindObjectsOfType<SimplePlanetColorizer>(true);
            foreach (var c in colorizers)
            {
                DestroyImmediate(c);
                destroyed++;
            }
            
            // Destroy CompleteGameSetup components
            CompleteGameSetup[] setups = FindObjectsOfType<CompleteGameSetup>(true);
            foreach (var cs in setups)
            {
                DestroyImmediate(cs);
                destroyed++;
            }
            
            // Destroy LevelProgressionSystem components
            LevelProgressionSystem[] progressions = FindObjectsOfType<LevelProgressionSystem>(true);
            foreach (var lp in progressions)
            {
                DestroyImmediate(lp);
                destroyed++;
            }
            
            // Destroy SimplePlanetSetup components
            SimplePlanetSetup[] planetSetups = FindObjectsOfType<SimplePlanetSetup>(true);
            foreach (var ps in planetSetups)
            {
                DestroyImmediate(ps);
                destroyed++;
            }
            
            // Destroy SimpleLevelStarter components
            SimpleLevelStarter[] levelStarters = FindObjectsOfType<SimpleLevelStarter>(true);
            foreach (var ls in levelStarters)
            {
                DestroyImmediate(ls);
                destroyed++;
            }
            
            // Destroy SimpleEnemyAIStarter components
            SimpleEnemyAIStarter[] aiStarters = FindObjectsOfType<SimpleEnemyAIStarter>(true);
            foreach (var ai in aiStarters)
            {
                DestroyImmediate(ai);
                destroyed++;
            }
            
            // Destroy GameDebugger components (we'll add a new one)
            GameDebugger[] debuggers = FindObjectsOfType<GameDebugger>(true);
            foreach (var d in debuggers)
            {
                DestroyImmediate(d);
                destroyed++;
            }
            
            Debug.Log($"✅ Destroyed {destroyed} temporary script components");
            
            // Delete ALL existing planet GameObjects (including manually placed ones)
            Planet[] existingPlanets = FindObjectsOfType<Planet>(true);
            foreach (var p in existingPlanets)
            {
                DestroyImmediate(p.gameObject);
            }
            Debug.Log($"✅ Destroyed {existingPlanets.Length} existing planet GameObjects");
        }
        
        private bool CheckManagers()
        {
            Debug.Log("--- Checking Managers ---");
            
            bool allOK = true;
            
            if (GameManager.Instance == null)
            {
                Debug.LogError("❌ GameManager missing!");
                allOK = false;
            }
            else
                Debug.Log("✅ GameManager found");
            
            if (LevelManager.Instance == null)
            {
                Debug.LogError("❌ LevelManager missing!");
                allOK = false;
            }
            else
            {
                Debug.Log("✅ LevelManager found");
                
                // Check LevelManager configuration
                var lm = LevelManager.Instance;
                if (lm.EarthPlanet == null)
                    Debug.LogError("❌ LevelManager: Earth Planet not assigned!");
                if (lm.AllPlanetTypes == null || lm.AllPlanetTypes.Count == 0)
                    Debug.LogError("❌ LevelManager: All Planet Types not assigned!");
            }
            
            if (CurrencyManager.Instance == null)
                Debug.LogWarning("⚠️ CurrencyManager missing (optional)");
            else
                Debug.Log("✅ CurrencyManager found");
            
            if (InputManager.Instance == null)
            {
                Debug.LogError("❌ InputManager missing!");
                allOK = false;
            }
            else
                Debug.Log("✅ InputManager found");
            
            if (SpaceshipSpawner.Instance == null)
            {
                Debug.LogError("❌ SpaceshipSpawner missing!");
                allOK = false;
            }
            else
                Debug.Log("✅ SpaceshipSpawner found");
            
            if (EnemyAI.Instance == null)
                Debug.LogWarning("⚠️ EnemyAI missing (optional)");
            else
                Debug.Log("✅ EnemyAI found");
            
            return allOK;
        }
        
        private void StartGame()
        {
            Debug.Log("--- Starting Game ---");
            
            // Set current level
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetCurrentLevel(startLevel);
                Debug.Log($"Set current level to {startLevel}");
            }
            
            // Load level
            if (LevelManager.Instance != null)
            {
                try
                {
                    LevelManager.Instance.LoadLevel(startLevel, false);
                    Debug.Log($"✅ Level {startLevel} loaded!");
                    
                    // Check if planets were spawned
                    Planet[] planets = FindObjectsOfType<Planet>();
                    Debug.Log($"Found {planets.Length} planets in scene");
                    
                    foreach (Planet p in planets)
                    {
                        Debug.Log($"  - {p.name}: Owner={p.Owner}, Ships={p.ShipCount}, HasCollider={p.GetComponent<CircleCollider2D>() != null}");
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"❌ Error loading level: {e.Message}");
                    Debug.LogError(e.StackTrace);
                    return;
                }
            }
            else
            {
                Debug.LogError("❌ Cannot load level - LevelManager missing!");
                return;
            }
            
            // Set game state to playing
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetGameState(GameState.Playing);
                Debug.Log("✅ Game state set to Playing");
            }
            
            // Add visual updater if not exists
            if (FindObjectOfType<PlanetVisualUpdater>() == null)
            {
                gameObject.AddComponent<PlanetVisualUpdater>();
                Debug.Log("✅ Added PlanetVisualUpdater");
            }
            
            // Check InputManager configuration
            if (InputManager.Instance != null)
            {
                Debug.Log("InputManager configuration check:");
                Debug.Log($"  - IsDragging: {InputManager.Instance.IsDragging}");
            }
            
            Debug.Log("=== GAME READY! ===");
            Debug.Log("Try clicking and dragging on planets!");
            
            // Add click debugger
            if (FindObjectOfType<GameDebugger>() == null)
            {
                gameObject.AddComponent<GameDebugger>();
                Debug.Log("✅ Added GameDebugger for click detection");
            }
        }
    }
}
