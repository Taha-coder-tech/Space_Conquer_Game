// Location: Assets/Scripts/Data/PlanetData.cs
using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// ScriptableObject containing planet configuration data
    /// Create instances: Right-click > Create > SpaceConquest > Planet Data
    /// </summary>
    [CreateAssetMenu(fileName = "NewPlanet", menuName = "SpaceConquest/Planet Data")]
    public class PlanetData : ScriptableObject
    {
        [Header("═══ IDENTITY ═══")]
        [Tooltip("Display name of the planet")]
        public string planetName = "Earth";
        
        [Tooltip("Planet ID for saving/loading")]
        public string planetID = "earth";
        
        [Tooltip("Description shown in UI")]
        [TextArea(2, 4)]
        public string description = "Our home planet, perfectly balanced.";
        
        [Header("═══ VISUAL ═══")]
        [Tooltip("3D model prefab for this planet")]
        public GameObject planetModelPrefab;
        
        [Tooltip("Icon for UI display")]
        public Sprite planetIcon;
        
        [Tooltip("Size category")]
        public PlanetSize size = PlanetSize.Medium;
        
        [Tooltip("Scale multiplier for the 3D model")]
        [Range(0.5f, 3f)]
        public float scaleMultiplier = 1f;
        
        [Tooltip("Rotation speed (degrees per second)")]
        [Range(1f, 30f)]
        public float rotationSpeed = 5f;
        
        [Header("═══ GAMEPLAY STATS ═══")]
        [Tooltip("Ships produced per second")]
        [Range(0.1f, 5f)]
        public float productionRate = 1.0f;
        
        [Tooltip("Ships when planet starts as neutral")]
        [Range(0, 100)]
        public int startingUnitsNeutral = 20;
        
        [Tooltip("Ships when planet starts as owned")]
        [Range(0, 100)]
        public int startingUnitsOwned = 40;
        
        [Tooltip("Maximum ships this planet can hold")]
        [Range(50, 500)]
        public int maxShips = 200;
        
        [Header("═══ UNLOCK STATUS ═══")]
        [Tooltip("Is this planet unlocked by default?")]
        public bool unlockedByDefault = false;
        
        [Tooltip("Can be unlocked by watching ad?")]
        public bool unlockWithAd = false;
        
        [Tooltip("Cost in coins to unlock (0 = free/ad)")]
        public int unlockCostCoins = 0;
        
        [Tooltip("Cost in diamonds to unlock")]
        public int unlockCostDiamonds = 0;
        
        [Header("═══ REFERENCES ═══")]
        [Tooltip("Real-world planet this is based on")]
        public string realReference = "Earth";
        
        // ═══════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get scale based on planet size
        /// </summary>
        public float GetBaseScale()
        {
            switch (size)
            {
                case PlanetSize.Tiny: return 0.6f;
                case PlanetSize.Small: return 0.8f;
                case PlanetSize.Medium: return 1.0f;
                case PlanetSize.Large: return 1.3f;
                case PlanetSize.Giant: return 1.6f;
                default: return 1.0f;
            }
        }
        
        /// <summary>
        /// Get the actual scale to use (base × multiplier)
        /// </summary>
        public Vector3 GetActualScale()
        {
            float scale = GetBaseScale() * scaleMultiplier;
            return new Vector3(scale, scale, scale);
        }
    }
}