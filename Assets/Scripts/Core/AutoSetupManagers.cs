using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Automatically creates all required manager GameObjects if they don't exist
    /// Add this to an empty GameObject in your scene
    /// </summary>
    public class AutoSetupManagers : MonoBehaviour
    {
        [Header("═══ PREFAB REFERENCES ═══")]
        [Tooltip("Drag the Planet prefab here")]
        [SerializeField] private GameObject planetPrefab;
        
        [Tooltip("Drag the Spaceship prefab here (must have Spaceship component)")]
        [SerializeField] private Spaceship spaceshipPrefab;
        
        [Header("═══ PLANET DATA ═══")]
        [Tooltip("Drag Earth planet data here")]
        [SerializeField] private PlanetData earthPlanet;
        
        [Tooltip("Drag all planet data assets here")]
        [SerializeField] private PlanetData[] allPlanetTypes;
        
        private void Awake()
        {
            Debug.Log("=== AUTO SETUP MANAGERS ===");
            
            // Create managers container
            GameObject managersContainer = GameObject.Find("Managers");
            if (managersContainer == null)
            {
                managersContainer = new GameObject("Managers");
                DontDestroyOnLoad(managersContainer);
                Debug.Log("✅ Created Managers container");
            }
            
            // Setup GameManager
            if (GameManager.Instance == null)
            {
                GameObject gmObj = new GameObject("GameManager");
                gmObj.transform.SetParent(managersContainer.transform);
                gmObj.AddComponent<GameManager>();
                Debug.Log("✅ Created GameManager");
            }
            
            // Setup LevelManager
            if (LevelManager.Instance == null)
            {
                GameObject lmObj = new GameObject("LevelManager");
                lmObj.transform.SetParent(managersContainer.transform);
                LevelManager lm = lmObj.AddComponent<LevelManager>();
                
                // Assign references using reflection since fields are private
                if (planetPrefab != null)
                {
                    var planetPrefabField = typeof(LevelManager).GetField("planetPrefab", 
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    planetPrefabField?.SetValue(lm, planetPrefab);
                    Debug.Log($"✅ Assigned planet prefab: {planetPrefab.name}");
                }
                else
                {
                    Debug.LogError("❌ Planet prefab not assigned in AutoSetupManagers!");
                }
                
                if (earthPlanet != null)
                {
                    var earthField = typeof(LevelManager).GetField("earthPlanet", 
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    earthField?.SetValue(lm, earthPlanet);
                    Debug.Log($"✅ Assigned Earth planet: {earthPlanet.name}");
                }
                else
                {
                    Debug.LogError("❌ Earth planet not assigned in AutoSetupManagers!");
                }
                
                if (allPlanetTypes != null && allPlanetTypes.Length > 0)
                {
                    var allPlanetsField = typeof(LevelManager).GetField("allPlanetTypes", 
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    allPlanetsField?.SetValue(lm, new System.Collections.Generic.List<PlanetData>(allPlanetTypes));
                    Debug.Log($"✅ Assigned {allPlanetTypes.Length} planet types");
                }
                else
                {
                    Debug.LogError("❌ All planet types not assigned in AutoSetupManagers!");
                }
                
                Debug.Log("✅ Created LevelManager");
            }
            
            // Setup InputManager
            if (InputManager.Instance == null)
            {
                GameObject imObj = new GameObject("InputManager");
                imObj.transform.SetParent(managersContainer.transform);
                imObj.AddComponent<InputManager>();
                Debug.Log("✅ Created InputManager");
            }
            
            // Setup SpaceshipSpawner
            if (SpaceshipSpawner.Instance == null)
            {
                GameObject ssObj = new GameObject("SpaceshipSpawner");
                ssObj.transform.SetParent(managersContainer.transform);
                SpaceshipSpawner ss = ssObj.AddComponent<SpaceshipSpawner>();
                
                // Assign spaceship prefab
                if (spaceshipPrefab != null)
                {
                    var prefabField = typeof(SpaceshipSpawner).GetField("spaceshipPrefab", 
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    prefabField?.SetValue(ss, spaceshipPrefab);
                    Debug.Log($"✅ Assigned spaceship prefab: {spaceshipPrefab.name}");
                }
                else
                {
                    Debug.LogError("❌ Spaceship prefab not assigned in AutoSetupManagers!");
                }
                
                Debug.Log("✅ Created SpaceshipSpawner");
            }
            
            // Setup CurrencyManager
            if (CurrencyManager.Instance == null)
            {
                GameObject cmObj = new GameObject("CurrencyManager");
                cmObj.transform.SetParent(managersContainer.transform);
                cmObj.AddComponent<CurrencyManager>();
                Debug.Log("✅ Created CurrencyManager");
            }
            
            // Setup EnemyAI
            if (EnemyAI.Instance == null)
            {
                GameObject aiObj = new GameObject("EnemyAI");
                aiObj.transform.SetParent(managersContainer.transform);
                aiObj.AddComponent<EnemyAI>();
                Debug.Log("✅ Created EnemyAI");
            }
            
            // Setup UpgradeManager
            if (UpgradeManager.Instance == null)
            {
                GameObject umObj = new GameObject("UpgradeManager");
                umObj.transform.SetParent(managersContainer.transform);
                umObj.AddComponent<UpgradeManager>();
                Debug.Log("✅ Created UpgradeManager");
            }
            
            Debug.Log("=== MANAGERS SETUP COMPLETE ===");
            
            // Destroy this script after setup
            Destroy(this);
        }
    }
}
