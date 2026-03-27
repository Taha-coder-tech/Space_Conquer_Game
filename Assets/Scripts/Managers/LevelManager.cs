// Location: Assets/Scripts/Managers/LevelManager.cs
using UnityEngine;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Manages level loading, generation, and progression
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static LevelManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ PREFABS ═══")]
        [SerializeField] private GameObject planetPrefab;
        
        [Header("═══ PLANET DATA ═══")]
        [SerializeField] private List<PlanetData> allPlanetTypes;
        [SerializeField] private PlanetData earthPlanet; // Player always starts with Earth
        
        [Header("═══ LEVEL BOUNDS ═══")]
        [SerializeField] private float levelWidth = 8f;
        [SerializeField] private float levelHeight = 12f;
        [SerializeField] private float minPlanetDistance = 2.5f;
        [SerializeField] private float edgePadding = 1.5f;
        
        [Header("═══ GENERATION SETTINGS ═══")]
        [SerializeField] private int basePlanetCount = 4;
        [SerializeField] private int maxPlanetCount = 8;
        [SerializeField] private int minEnemies = 2;
        [SerializeField] private int maxEnemies = 4;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        [SerializeField] private bool showLevelBounds = true;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private LevelData currentLevelData;
        private Transform levelContainer;
        private LevelGenerator levelGenerator;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public LevelData CurrentLevelData => currentLevelData;
        public List<PlanetData> AllPlanetTypes => allPlanetTypes;
        public PlanetData EarthPlanet => earthPlanet;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            // Initialize level generator
            levelGenerator = new LevelGenerator(this);
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        private void OnDrawGizmos()
        {
            if (!showLevelBounds) return;
            
            Gizmos.color = Color.yellow;
            Vector3 center = Vector3.zero;
            Vector3 size = new Vector3(levelWidth, levelHeight, 0.1f);
            Gizmos.DrawWireCube(center, size);
            
            // Draw padded bounds
            Gizmos.color = Color.green;
            Vector3 paddedSize = new Vector3(levelWidth - edgePadding * 2, levelHeight - edgePadding * 2, 0.1f);
            Gizmos.DrawWireCube(center, paddedSize);
        }
        
        // ═══════════════════════════════════════════
        // LEVEL LOADING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Load a level by number
        /// </summary>
        public void LoadLevel(int levelNumber, bool isBonusLevel = false)
        {
            // Clear previous level
            ClearLevel();
            
            // Create level container
            CreateLevelContainer();
            
            // Generate level data
            if (isBonusLevel)
            {
                currentLevelData = levelGenerator.GenerateBonusLevel(levelNumber);
            }
            else
            {
                currentLevelData = levelGenerator.GenerateLevel(levelNumber);
            }
            
            // Spawn planets
            SpawnPlanets();
            
            if (showDebugInfo)
                Debug.Log($"[LevelManager] Level {levelNumber} loaded with {currentLevelData.planets.Length} planets");
        }
        
        /// <summary>
        /// Clear current level
        /// </summary>
        public void ClearLevel()
        {
            if (levelContainer != null)
            {
                Destroy(levelContainer.gameObject);
            }
            
            // Clear ship pool
            SpaceshipSpawner.Instance?.ClearPool();
            
            currentLevelData = null;
        }
        
        /// <summary>
        /// Create container for level objects
        /// </summary>
        private void CreateLevelContainer()
        {
            GameObject container = new GameObject($"Level_{GameManager.Instance.CurrentLevel}");
            levelContainer = container.transform;
        }
        
        // ═══════════════════════════════════════════
        // PLANET SPAWNING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Spawn all planets for current level
        /// </summary>
        private void SpawnPlanets()
        {
            if (currentLevelData == null) return;
            if (planetPrefab == null)
            {
                Debug.LogError("[LevelManager] Planet prefab not assigned!");
                return;
            }
            
            foreach (PlanetPlacement placement in currentLevelData.planets)
            {
                SpawnPlanet(placement);
            }
        }
        
        /// <summary>
        /// Spawn a single planet
        /// </summary>
        private Planet SpawnPlanet(PlanetPlacement placement)
        {
            // Create planet object
            Vector3 position = new Vector3(placement.position.x, placement.position.y, 0);
            GameObject planetObj = Instantiate(planetPrefab, position, Quaternion.identity, levelContainer);
            
            // Get Planet component
            Planet planet = planetObj.GetComponent<Planet>();
            if (planet == null)
            {
                planet = planetObj.AddComponent<Planet>();
            }
            
            // Initialize planet
            planet.Initialize(placement.planetData, placement.startingOwner, placement.GetStartingShips());
            
            // Add collider if missing
            if (planet.GetComponent<CircleCollider2D>() == null)
            {
                CircleCollider2D collider = planetObj.AddComponent<CircleCollider2D>();
                collider.radius = 1f;
            }
            
            // Apply color based on owner
            ApplyPlanetColor(planet, placement.startingOwner);
            
            // Name for debugging
            planetObj.name = $"Planet_{placement.planetData.planetName}_{placement.startingOwner}";
            
            return planet;
        }
        
        /// <summary>
        /// Apply color to planet based on owner
        /// </summary>
        private void ApplyPlanetColor(Planet planet, OwnerType owner)
        {
            Color color = GetColorForOwner(owner);
            
            // Color all sprite renderers
            SpriteRenderer[] renderers = planet.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer renderer in renderers)
            {
                if (!renderer.name.Contains("Display") && !renderer.name.Contains("ShipCount"))
                {
                    renderer.color = color;
                }
            }
        }
        
        /// <summary>
        /// Get color for owner type
        /// </summary>
        private Color GetColorForOwner(OwnerType owner)
        {
            return owner switch
            {
                OwnerType.Player => new Color(0.3f, 0.5f, 1f),      // Blue
                OwnerType.Enemy1 => new Color(1f, 0.3f, 0.3f),      // Red
                OwnerType.Enemy2 => new Color(1f, 0.5f, 0f),        // Orange
                OwnerType.Enemy3 => new Color(0.6f, 0.2f, 0.8f),    // Purple
                OwnerType.Enemy4 => new Color(0.2f, 0.8f, 0.2f),    // Green
                _ => new Color(0.7f, 0.7f, 0.7f)                    // Gray
            };
        }
        
        // ═══════════════════════════════════════════
        // UTILITY
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get level bounds for positioning
        /// </summary>
        public Bounds GetLevelBounds()
        {
            float halfWidth = (levelWidth - edgePadding * 2) / 2;
            float halfHeight = (levelHeight - edgePadding * 2) / 2;
            
            return new Bounds(Vector3.zero, new Vector3(halfWidth * 2, halfHeight * 2, 1));
        }
        
        /// <summary>
        /// Get minimum distance between planets
        /// </summary>
        public float GetMinPlanetDistance()
        {
            return minPlanetDistance;
        }
        
        /// <summary>
        /// Get generation settings
        /// </summary>
        public (int basePlanets, int maxPlanets, int minEnemies, int maxEnemies) GetGenerationSettings()
        {
            return (basePlanetCount, maxPlanetCount, minEnemies, maxEnemies);
        }
        
        /// <summary>
        /// Get a random planet type suitable for the given owner
        /// </summary>
        public PlanetData GetRandomPlanetType(OwnerType owner, int levelNumber)
        {
            if (allPlanetTypes == null || allPlanetTypes.Count == 0)
            {
                Debug.LogError("[LevelManager] No planet types available!");
                return null;
            }
            
            // Player always uses Earth (or their equipped planet)
            if (owner == OwnerType.Player)
            {
                return earthPlanet ?? allPlanetTypes[0];
            }
            
            // For enemies and neutrals, weight by level
            List<PlanetData> suitable = new List<PlanetData>();
            
            foreach (PlanetData data in allPlanetTypes)
            {
                // Skip Earth for enemies
                if (data == earthPlanet) continue;
                
                // Filter by level (higher levels get bigger planets for enemies)
                if (owner != OwnerType.Neutral)
                {
                    if (levelNumber < 20 && data.size > PlanetSize.Small) continue;
                    if (levelNumber < 40 && data.size > PlanetSize.Medium) continue;
                }
                
                suitable.Add(data);
            }
            
            if (suitable.Count == 0)
            {
                suitable = new List<PlanetData>(allPlanetTypes);
            }
            
            return suitable[Random.Range(0, suitable.Count)];
        }
        
        /// <summary>
        /// Get total stars earned for a range of levels
        /// </summary>
        public int GetTotalStars(int fromLevel, int toLevel)
        {
            int total = 0;
            for (int i = fromLevel; i <= toLevel; i++)
            {
                total += PlayerPrefs.GetInt($"Level_{i}_Stars", 0);
            }
            return total;
        }
        
        /// <summary>
        /// Get highest unlocked level
        /// </summary>
        public int GetHighestUnlockedLevel()
        {
            return PlayerPrefs.GetInt("HighestLevel", 1);
        }
    }
}