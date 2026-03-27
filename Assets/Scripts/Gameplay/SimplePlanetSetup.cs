using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Simple component to set up a planet manually in the editor
    /// Use this if Planet.cs fields aren't showing up
    /// </summary>
    public class SimplePlanetSetup : MonoBehaviour
    {
        [Header("═══ PLANET SETUP ═══")]
        [Tooltip("Who owns this planet")]
        public OwnerType owner = OwnerType.Neutral;
        
        [Tooltip("Starting number of ships")]
        public int ships = 20;
        
        [Tooltip("Planet data (drag from ScriptableObjects/Planets)")]
        public PlanetData planetData;
        
        [Header("═══ AUTO SETUP ═══")]
        [Tooltip("Automatically initialize planet on Start")]
        public bool autoInitialize = true;
        
        private Planet planet;
        
        private void Start()
        {
            if (!autoInitialize) return;
            
            planet = GetComponent<Planet>();
            if (planet == null)
            {
                Debug.LogError($"[SimplePlanetSetup] No Planet component found on {gameObject.name}!");
                return;
            }
            
            // Initialize the planet
            planet.Initialize(planetData, owner, ships);
            
            Debug.Log($"[SimplePlanetSetup] Initialized {gameObject.name}: Owner={owner}, Ships={ships}");
        }
        
        /// <summary>
        /// Call this from Inspector button or manually
        /// </summary>
        [ContextMenu("Initialize Planet Now")]
        public void InitializePlanet()
        {
            planet = GetComponent<Planet>();
            if (planet != null && planetData != null)
            {
                planet.Initialize(planetData, owner, ships);
                Debug.Log($"[SimplePlanetSetup] Manually initialized {gameObject.name}");
            }
        }
    }
}
