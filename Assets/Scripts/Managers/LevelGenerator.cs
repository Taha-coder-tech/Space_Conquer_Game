// Location: Assets/Scripts/Managers/LevelGenerator.cs
using UnityEngine;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Procedural level generation system
    /// Creates balanced, progressively difficult levels
    /// </summary>
    public class LevelGenerator
    {
        // ═══════════════════════════════════════════
        // REFERENCES
        // ═══════════════════════════════════════════
        
        private LevelManager levelManager;
        
        // ═══════════════════════════════════════════
        // CONSTRUCTOR
        // ═══════════════════════════════════════════
        
        public LevelGenerator(LevelManager manager)
        {
            levelManager = manager;
        }
        
        // ═══════════════════════════════════════════
        // LEVEL GENERATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Generate a regular level
        /// </summary>
        public LevelData GenerateLevel(int levelNumber)
        {
            LevelData data = ScriptableObject.CreateInstance<LevelData>();
            data.levelNumber = levelNumber;
            data.isBonusLevel = false;
            
            // Calculate difficulty
            SetDifficultySettings(data, levelNumber);
            
            // Calculate planet count
            var settings = levelManager.GetGenerationSettings();
            int planetCount = CalculatePlanetCount(levelNumber, settings.basePlanets, settings.maxPlanets);
            
            // Calculate enemy count (always 2-4 as requested)
            int enemyCount = CalculateEnemyCount(levelNumber, settings.minEnemies, settings.maxEnemies);
            
            // Neutral count = total - player - enemies
            int neutralCount = planetCount - 1 - enemyCount;
            neutralCount = Mathf.Max(1, neutralCount);
            
            // Generate positions
            List<Vector2> positions = GeneratePositions(planetCount);
            
            // Create placements
            List<PlanetPlacement> placements = new List<PlanetPlacement>();
            
            // Player planet (always Earth)
            placements.Add(CreatePlacement(
                levelManager.EarthPlanet,
                positions[0],
                OwnerType.Player,
                CalculateStartingShips(levelNumber, OwnerType.Player)
            ));
            
            // Enemy planets
            OwnerType[] enemyTypes = { OwnerType.Enemy1, OwnerType.Enemy2, OwnerType.Enemy3, OwnerType.Enemy4 };
            for (int i = 0; i < enemyCount; i++)
            {
                OwnerType enemyType = enemyTypes[i % enemyTypes.Length];
                PlanetData planetData = levelManager.GetRandomPlanetType(enemyType, levelNumber);
                
                placements.Add(CreatePlacement(
                    planetData,
                    positions[1 + i],
                    enemyType,
                    CalculateStartingShips(levelNumber, enemyType)
                ));
            }
            
            // Neutral planets
            for (int i = 0; i < neutralCount; i++)
            {
                int posIndex = 1 + enemyCount + i;
                if (posIndex >= positions.Count) break;
                
                PlanetData planetData = levelManager.GetRandomPlanetType(OwnerType.Neutral, levelNumber);
                
                placements.Add(CreatePlacement(
                    planetData,
                    positions[posIndex],
                    OwnerType.Neutral,
                    planetData.startingUnitsNeutral
                ));
            }
            
            data.planets = placements.ToArray();
            
            // Set rewards
            data.baseCoinsReward = 30 + (levelNumber * 2);
            data.baseDiamondsReward = Random.Range(1, 4);
            
            // Set par time
            data.parTimeSeconds = 60f + (levelNumber * 2f);
            
            Debug.Log($"[LevelGenerator] Generated Level {levelNumber}: {planetCount} planets, {enemyCount} enemies");
            
            return data;
        }
        
        /// <summary>
        /// Generate a bonus level
        /// </summary>
        public LevelData GenerateBonusLevel(int levelNumber)
        {
            LevelData data = ScriptableObject.CreateInstance<LevelData>();
            data.levelNumber = levelNumber;
            data.isBonusLevel = true;
            data.timeLimitSeconds = 90f;
            
            // Bonus levels are harder
            SetDifficultySettings(data, levelNumber + 20);
            
            // More planets in bonus levels
            int planetCount = Random.Range(6, 9);
            int enemyCount = Random.Range(3, 5);
            int neutralCount = planetCount - 1 - enemyCount;
            
            // Generate positions
            List<Vector2> positions = GeneratePositions(planetCount);
            
            // Create placements (similar to regular level)
            List<PlanetPlacement> placements = new List<PlanetPlacement>();
            
            // Player
            placements.Add(CreatePlacement(
                levelManager.EarthPlanet,
                positions[0],
                OwnerType.Player,
                50 // More ships for bonus level
            ));
            
            // Enemies
            OwnerType[] enemyTypes = { OwnerType.Enemy1, OwnerType.Enemy2, OwnerType.Enemy3, OwnerType.Enemy4 };
            for (int i = 0; i < enemyCount; i++)
            {
                OwnerType enemyType = enemyTypes[i % enemyTypes.Length];
                PlanetData planetData = levelManager.GetRandomPlanetType(enemyType, levelNumber);
                
                placements.Add(CreatePlacement(
                    planetData,
                    positions[1 + i],
                    enemyType,
                    50 // Same as player for fairness
                ));
            }
            
            // Neutrals
            for (int i = 0; i < neutralCount; i++)
            {
                int posIndex = 1 + enemyCount + i;
                if (posIndex >= positions.Count) break;
                
                PlanetData planetData = levelManager.GetRandomPlanetType(OwnerType.Neutral, levelNumber);
                
                placements.Add(CreatePlacement(
                    planetData,
                    positions[posIndex],
                    OwnerType.Neutral,
                    Random.Range(20, 50)
                ));
            }
            
            data.planets = placements.ToArray();
            
            // Higher rewards for bonus
            data.baseCoinsReward = 100 + (levelNumber * 3);
            data.baseDiamondsReward = Random.Range(10, 21);
            
            Debug.Log($"[LevelGenerator] Generated BONUS Level {levelNumber}: {planetCount} planets, {enemyCount} enemies");
            
            return data;
        }
        
        // ═══════════════════════════════════════════
        // CALCULATION METHODS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Calculate planet count based on level
        /// </summary>
        private int CalculatePlanetCount(int levelNumber, int basePlanets, int maxPlanets)
        {
            // Gradually increase planets: 4 → 8
            float progress = Mathf.Min(1f, (levelNumber - 1) / 50f);
            int count = basePlanets + Mathf.FloorToInt(progress * (maxPlanets - basePlanets));
            
            // Add some randomness
            count += Random.Range(-1, 2);
            
            return Mathf.Clamp(count, basePlanets, maxPlanets);
        }
        
        /// <summary>
        /// Calculate enemy count based on level
        /// </summary>
        private int CalculateEnemyCount(int levelNumber, int minEnemies, int maxEnemies)
        {
            // Start with 2, increase over time
            // Levels 1-25: mostly 2 enemies
            // Levels 26-50: 2-3 enemies
            // Levels 51-75: 2-4 enemies
            // Levels 76+: 3-4 enemies
            
            if (levelNumber <= 25)
            {
                return Random.value < 0.8f ? 2 : 3;
            }
            else if (levelNumber <= 50)
            {
                return Random.value < 0.6f ? 2 : 3;
            }
            else if (levelNumber <= 75)
            {
                float r = Random.value;
                if (r < 0.3f) return 2;
                if (r < 0.7f) return 3;
                return 4;
            }
            else
            {
                return Random.value < 0.5f ? 3 : 4;
            }
        }
        
        /// <summary>
        /// Calculate starting ships based on level and owner
        /// </summary>
        private int CalculateStartingShips(int levelNumber, OwnerType owner)
        {
            // Base starting ships (same for player and enemy as requested)
            int baseShips = 40;
            
            // Scale up slightly with level
            int levelBonus = Mathf.FloorToInt(levelNumber * 0.2f);
            
            int total = baseShips + levelBonus;
            
            // Apply player upgrades
            if (owner == OwnerType.Player && UpgradeManager.Instance != null)
            {
                total += UpgradeManager.Instance.GetStartingShipsBonus();
            }
            
            return total;
        }
        
        /// <summary>
        /// Set difficulty settings based on level
        /// </summary>
        private void SetDifficultySettings(LevelData data, int levelNumber)
        {
            // AI Difficulty
            if (levelNumber <= 10)
            {
                data.aiDifficulty = AIDifficulty.Passive;
                data.enemyProductionMultiplier = 0.8f;
                data.enemySpeedMultiplier = 0.8f;
            }
            else if (levelNumber <= 30)
            {
                data.aiDifficulty = AIDifficulty.Defensive;
                data.enemyProductionMultiplier = 0.9f;
                data.enemySpeedMultiplier = 0.9f;
            }
            else if (levelNumber <= 60)
            {
                data.aiDifficulty = AIDifficulty.Aggressive;
                data.enemyProductionMultiplier = 1.0f;
                data.enemySpeedMultiplier = 1.0f;
            }
            else if (levelNumber <= 100)
            {
                data.aiDifficulty = AIDifficulty.Strategic;
                data.enemyProductionMultiplier = 1.1f;
                data.enemySpeedMultiplier = 1.1f;
            }
            else
            {
                data.aiDifficulty = AIDifficulty.Brutal;
                data.enemyProductionMultiplier = 1.0f + (levelNumber - 100) * 0.01f;
                data.enemySpeedMultiplier = 1.0f + (levelNumber - 100) * 0.01f;
            }
            
            // Difficulty rating (1-5 stars)
            data.difficultyRating = Mathf.Clamp(1 + levelNumber / 25, 1, 5);
        }
        
        // ═══════════════════════════════════════════
        // POSITION GENERATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Generate random positions for planets
        /// Uses Poisson Disk Sampling for even distribution
        /// </summary>
        private List<Vector2> GeneratePositions(int count)
        {
            List<Vector2> positions = new List<Vector2>();
            Bounds bounds = levelManager.GetLevelBounds();
            float minDist = levelManager.GetMinPlanetDistance();
            
            int maxAttempts = 100;
            
            // Player planet position (bottom-center area)
            Vector2 playerPos = new Vector2(
                Random.Range(-bounds.extents.x * 0.3f, bounds.extents.x * 0.3f),
                -bounds.extents.y * 0.6f
            );
            positions.Add(playerPos);
            
            // Enemy planet positions (top area, spread out)
            // Generate one enemy position at opposite side from player
            Vector2 enemyPos = new Vector2(
                Random.Range(-bounds.extents.x * 0.5f, bounds.extents.x * 0.5f),
                bounds.extents.y * 0.6f
            );
            positions.Add(enemyPos);
            
            // Generate remaining positions
            int attempts = 0;
            while (positions.Count < count && attempts < maxAttempts * count)
            {
                attempts++;
                
                Vector2 candidate = new Vector2(
                    Random.Range(-bounds.extents.x, bounds.extents.x),
                    Random.Range(-bounds.extents.y, bounds.extents.y)
                );
                
                // Check distance from all existing positions
                bool valid = true;
                foreach (Vector2 existing in positions)
                {
                    if (Vector2.Distance(candidate, existing) < minDist)
                    {
                        valid = false;
                        break;
                    }
                }
                
                if (valid)
                {
                    positions.Add(candidate);
                }
            }
            
            // If we couldn't generate enough, add remaining with reduced constraints
            if (positions.Count < count)
            {
                float reducedMinDist = minDist * 0.7f;
                attempts = 0;
                
                while (positions.Count < count && attempts < maxAttempts)
                {
                    attempts++;
                    
                    Vector2 candidate = new Vector2(
                        Random.Range(-bounds.extents.x, bounds.extents.x),
                        Random.Range(-bounds.extents.y, bounds.extents.y)
                    );
                    
                    bool valid = true;
                    foreach (Vector2 existing in positions)
                    {
                        if (Vector2.Distance(candidate, existing) < reducedMinDist)
                        {
                            valid = false;
                            break;
                        }
                    }
                    
                    if (valid)
                    {
                        positions.Add(candidate);
                    }
                }
            }
            
            return positions;
        }
        
        // ═══════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Create a planet placement
        /// </summary>
        private PlanetPlacement CreatePlacement(PlanetData data, Vector2 position, OwnerType owner, int ships)
        {
            return new PlanetPlacement
            {
                planetData = data,
                position = position,
                startingOwner = owner,
                startingShips = ships
            };
        }
    }
}