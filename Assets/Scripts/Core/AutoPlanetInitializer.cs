using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Automatically initializes planets in the scene on start
    /// This will give them colors and make them playable
    /// </summary>
    public class AutoPlanetInitializer : MonoBehaviour
    {
        [Header("═══ PLANET DATA ═══")]
        [SerializeField] private PlanetData earthData;
        [SerializeField] private PlanetData marsData;
        [SerializeField] private PlanetData moonData;
        
        [Header("═══ SETUP ═══")]
        [Tooltip("Automatically initialize all planets on start")]
        [SerializeField] private bool autoInitialize = true;
        
        private void Start()
        {
            if (!autoInitialize) return;
            
            // Wait a frame for everything to load
            Invoke(nameof(InitializeAllPlanets), 0.5f);
        }
        
        private void InitializeAllPlanets()
        {
            // Find all planets in the scene
            Planet[] allPlanets = FindObjectsOfType<Planet>();
            
            if (allPlanets.Length == 0)
            {
                Debug.LogWarning("[AutoPlanetInitializer] No planets found in scene!");
                return;
            }
            
            Debug.Log($"[AutoPlanetInitializer] Found {allPlanets.Length} planets. Initializing...");
            
            // Initialize each planet based on its position
            for (int i = 0; i < allPlanets.Length; i++)
            {
                Planet planet = allPlanets[i];
                
                // Determine owner and data based on position or index
                OwnerType owner;
                PlanetData data;
                int ships;
                
                if (i == 0)
                {
                    // First planet = Player
                    owner = OwnerType.Player;
                    data = earthData;
                    ships = 50;
                    planet.name = "PlayerPlanet";
                }
                else if (i == 1)
                {
                    // Second planet = Enemy
                    owner = OwnerType.Enemy1;
                    data = marsData;
                    ships = 40;
                    planet.name = "EnemyPlanet";
                }
                else
                {
                    // Rest = Neutral
                    owner = OwnerType.Neutral;
                    data = moonData;
                    ships = 20;
                    planet.name = $"NeutralPlanet{i}";
                }
                
                // Initialize the planet
                if (data != null)
                {
                    planet.Initialize(data, owner, ships);
                    Debug.Log($"[AutoPlanetInitializer] Initialized {planet.name}: Owner={owner}, Ships={ships}");
                }
                else
                {
                    Debug.LogError($"[AutoPlanetInitializer] Missing planet data for {planet.name}!");
                }
            }
            
            Debug.Log("[AutoPlanetInitializer] All planets initialized! You can now play!");
        }
        
        /// <summary>
        /// Manual initialization button in Inspector
        /// </summary>
        [ContextMenu("Initialize Planets Now")]
        public void InitializePlanetsManually()
        {
            InitializeAllPlanets();
        }
    }
}
