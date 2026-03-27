// Location: Assets/Scripts/Data/LevelData.cs
using UnityEngine;
using System;

namespace SpaceConquest
{
    /// <summary>
    /// Contains all data for a single level
    /// Can be created manually or generated procedurally
    /// </summary>
    [CreateAssetMenu(fileName = "Level_001", menuName = "SpaceConquest/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("═══ LEVEL INFO ═══")]
        public int levelNumber = 1;
        public bool isBonusLevel = false;
        
        [Tooltip("Time limit for bonus levels (0 = unlimited)")]
        public float timeLimitSeconds = 0;
        
        [Header("═══ PLANET PLACEMENTS ═══")]
        public PlanetPlacement[] planets;
        
        [Header("═══ DIFFICULTY SETTINGS ═══")]
        [Range(1, 5)]
        public int difficultyRating = 1;
        
        public AIDifficulty aiDifficulty = AIDifficulty.Passive;
        
        [Tooltip("Multiplier for enemy production speed")]
        [Range(1f, 2f)]
        public float enemyProductionMultiplier = 1f;
        
        [Tooltip("Multiplier for enemy ship speed")]
        [Range(1f, 2f)]
        public float enemySpeedMultiplier = 1f;
        
        [Header("═══ REWARDS ═══")]
        public int baseCoinsReward = 50;
        public int baseDiamondsReward = 2;
        
        [Header("═══ PAR TIME ═══")]
        [Tooltip("Target time for 3-star rating (seconds)")]
        public float parTimeSeconds = 60f;
    }
    
    /// <summary>
    /// Defines a single planet's placement in a level
    /// </summary>
    [Serializable]
    public class PlanetPlacement
    {
        [Tooltip("Which planet type to use")]
        public PlanetData planetData;
        
        [Tooltip("Position on the game field")]
        public Vector2 position;
        
        [Tooltip("Who owns this planet at start")]
        public OwnerType startingOwner = OwnerType.Neutral;
        
        [Tooltip("Ships at start (0 = use default from PlanetData)")]
        public int startingShips = 0;
        
        /// <summary>
        /// Get the actual starting ships
        /// </summary>
        public int GetStartingShips()
        {
            if (startingShips > 0) return startingShips;
            
            if (startingOwner == OwnerType.Neutral)
                return planetData.startingUnitsNeutral;
            else
                return planetData.startingUnitsOwned;
        }
    }
}