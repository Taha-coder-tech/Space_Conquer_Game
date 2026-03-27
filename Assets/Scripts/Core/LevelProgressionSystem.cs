using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace SpaceConquest
{
    /// <summary>
    /// Generates levels with increasing difficulty
    /// </summary>
    public class LevelProgressionSystem : MonoBehaviour
    {
        [Header("═══ PLANET DATA ═══")]
        [SerializeField] private PlanetData[] planetDataArray;
        
        [Header("═══ LEVEL SETTINGS ═══")]
        [SerializeField] private int minPlanets = 3;
        [SerializeField] private int maxPlanets = 10;
        [SerializeField] private float mapRadius = 6f;
        
        private int currentLevel = 1;
        
        private void Start()
        {
            // Get current level from GameManager
            if (GameManager.Instance != null)
            {
                currentLevel = GameManager.Instance.CurrentLevel;
            }
            
            // Disable conflicting scripts
            DisableConflictingScripts();
            
            // Generate level
            Invoke(nameof(GenerateLevel), 0.5f);
        }
        
        private void DisableConflictingScripts()
        {
            SimpleGameStarter[] starters = FindObjectsOfType<SimpleGameStarter>();
            foreach (var s in starters) s.enabled = false;
            
            SimplePlanetSetup[] setups = FindObjectsOfType<SimplePlanetSetup>();
            foreach (var s in setups) s.enabled = false;
            
            SimplePlanetColorizer[] colorizers = FindObjectsOfType<SimplePlanetColorizer>();
            foreach (var c in colorizers) c.enabled = false;
            
            CompleteGameSetup[] completeSetups = FindObjectsOfType<CompleteGameSetup>();
            foreach (var cs in completeSetups) cs.enabled = false;
        }
        
        private void GenerateLevel()
        {
            Debug.Log($"=== GENERATING LEVEL {currentLevel} ===");
            
            // Delete existing planets
            Planet[] existingPlanets = FindObjectsOfType<Planet>();
            foreach (var p in existingPlanets)
            {
                Destroy(p.gameObject);
            }
            
            // Calculate level parameters
            int planetCount = CalculatePlanetCount();
            int enemyCount = CalculateEnemyCount();
            int neutralCount = planetCount - enemyCount - 1; // -1 for player
            
            Debug.Log($"Planets: {planetCount}, Enemies: {enemyCount}, Neutrals: {neutralCount}");
            
            // Create planets
            List<Planet> planets = new List<Planet>();
            
            // Create player planet
            Planet playerPlanet = CreatePlanet(OwnerType.Player, GetRandomPlanetData(), 
                CalculateStartingShips(true), "PlayerPlanet");
            planets.Add(playerPlanet);
            
            // Create enemy planets
            for (int i = 0; i < enemyCount; i++)
            {
                Planet enemyPlanet = CreatePlanet(OwnerType.Enemy1, GetRandomPlanetData(),
                    CalculateStartingShips(false), $"EnemyPlanet{i + 1}");
                planets.Add(enemyPlanet);
            }
            
            // Create neutral planets
            for (int i = 0; i < neutralCount; i++)
            {
                Planet neutralPlanet = CreatePlanet(OwnerType.Neutral, GetRandomPlanetData(),
                    Random.Range(10, 30), $"NeutralPlanet{i + 1}");
                planets.Add(neutralPlanet);
            }
            
            // Position planets
            PositionPlanets(planets);
            
            Debug.Log("=== LEVEL READY! ===");
        }
        
        private int CalculatePlanetCount()
        {
            // More planets as level increases
            int count = minPlanets + (currentLevel - 1) / 3;
            return Mathf.Clamp(count, minPlanets, maxPlanets);
        }
        
        private int CalculateEnemyCount()
        {
            // More enemies as level increases
            if (currentLevel <= 5) return 1;
            if (currentLevel <= 10) return 2;
            if (currentLevel <= 20) return 3;
            return 4;
        }
        
        private int CalculateStartingShips(bool isPlayer)
        {
            int baseShips = isPlayer ? 50 : 40;
            int levelBonus = (currentLevel - 1) * 2;
            return baseShips + levelBonus;
        }
        
        private PlanetData GetRandomPlanetData()
        {
            if (planetDataArray == null || planetDataArray.Length == 0)
                return null;
            
            return planetDataArray[Random.Range(0, planetDataArray.Length)];
        }
        
        private Planet CreatePlanet(OwnerType owner, PlanetData data, int ships, string name)
        {
            // Create planet GameObject
            GameObject planetObj = new GameObject(name);
            Planet planet = planetObj.AddComponent<Planet>();
            
            // Add sprite renderer
            SpriteRenderer renderer = planetObj.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateCircleSprite();
            renderer.sortingOrder = 0;
            
            // Add collider
            CircleCollider2D collider = planetObj.AddComponent<CircleCollider2D>();
            collider.radius = 1f;
            
            // Create ship count display
            GameObject textObj = new GameObject("ShipCountDisplay");
            textObj.transform.SetParent(planetObj.transform);
            textObj.transform.localPosition = new Vector3(0, 0, -1);
            
            TMPro.TextMeshPro text = textObj.AddComponent<TMPro.TextMeshPro>();
            text.text = ships.ToString();
            text.fontSize = 4;
            text.alignment = TMPro.TextAlignmentOptions.Center;
            text.sortingOrder = 1;
            
            // Initialize planet
            if (data != null)
            {
                planet.Initialize(data, owner, ships);
            }
            
            // Set color
            Color color = GetColorForOwner(owner);
            renderer.color = color;
            text.color = color;
            
            return planet;
        }
        
        private void PositionPlanets(List<Planet> planets)
        {
            if (planets.Count == 0) return;
            
            // Player planet always on left
            planets[0].transform.position = new Vector3(-mapRadius, 0, 0);
            
            // Position other planets in a circle
            for (int i = 1; i < planets.Count; i++)
            {
                float angle = (360f / (planets.Count - 1)) * (i - 1) * Mathf.Deg2Rad;
                float x = Mathf.Cos(angle) * mapRadius;
                float y = Mathf.Sin(angle) * mapRadius;
                
                // Avoid overlapping with player planet
                if (x < -mapRadius + 2f)
                    x = -mapRadius + 2f;
                
                planets[i].transform.position = new Vector3(x, y, 0);
            }
        }
        
        private Color GetColorForOwner(OwnerType owner)
        {
            return owner switch
            {
                OwnerType.Player => new Color(0.3f, 0.5f, 1f),
                OwnerType.Enemy1 => new Color(1f, 0.3f, 0.3f),
                OwnerType.Enemy2 => new Color(1f, 0.5f, 0f),
                OwnerType.Enemy3 => new Color(0.6f, 0.2f, 0.8f),
                OwnerType.Enemy4 => new Color(0.2f, 0.8f, 0.2f),
                _ => new Color(0.7f, 0.7f, 0.7f)
            };
        }
        
        private Sprite CreateCircleSprite()
        {
            // Create a simple circle texture
            int size = 128;
            Texture2D texture = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];
            
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float radius = size / 2f;
            
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    pixels[y * size + x] = distance < radius ? Color.white : Color.clear;
                }
            }
            
            texture.SetPixels(pixels);
            texture.Apply();
            
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
