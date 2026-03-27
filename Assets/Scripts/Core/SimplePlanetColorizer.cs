using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Simple script to colorize planets by changing their SpriteRenderer color
    /// Works with any planet that has a SpriteRenderer
    /// </summary>
    public class SimplePlanetColorizer : MonoBehaviour
    {
        [Header("═══ PLANET DATA ═══")]
        [SerializeField] private PlanetData earthData;
        [SerializeField] private PlanetData marsData;
        [SerializeField] private PlanetData moonData;
        
        [Header("═══ COLORS ═══")]
        [SerializeField] private Color playerColor = new Color(0.3f, 0.5f, 1f); // Blue
        [SerializeField] private Color enemyColor = new Color(1f, 0.3f, 0.3f); // Red
        [SerializeField] private Color neutralColor = new Color(0.7f, 0.7f, 0.7f); // Gray
        
        [Header("═══ SETUP ═══")]
        [SerializeField] private bool autoSetup = true;
        [SerializeField] private bool spreadOutPlanets = true;
        
        private void Start()
        {
            if (!autoSetup) return;
            
            Invoke(nameof(SetupPlanets), 0.5f);
        }
        
        private void SetupPlanets()
        {
            Planet[] allPlanets = FindObjectsOfType<Planet>();
            
            if (allPlanets.Length == 0)
            {
                Debug.LogWarning("[SimplePlanetColorizer] No planets found!");
                return;
            }
            
            Debug.Log($"[SimplePlanetColorizer] Found {allPlanets.Length} planets. Setting up...");
            
            // Spread out planets if needed
            if (spreadOutPlanets)
            {
                SpreadOutPlanets(allPlanets);
            }
            
            // Setup each planet
            for (int i = 0; i < allPlanets.Length; i++)
            {
                Planet planet = allPlanets[i];
                OwnerType owner;
                PlanetData data;
                int ships;
                Color color;
                
                if (i == 0)
                {
                    // First planet = Player
                    owner = OwnerType.Player;
                    data = earthData;
                    ships = 50;
                    color = playerColor;
                    planet.name = "PlayerPlanet";
                }
                else if (i == 1)
                {
                    // Second planet = Enemy
                    owner = OwnerType.Enemy1;
                    data = marsData;
                    ships = 40;
                    color = enemyColor;
                    planet.name = "EnemyPlanet";
                }
                else
                {
                    // Rest = Neutral
                    owner = OwnerType.Neutral;
                    data = moonData;
                    ships = 20;
                    color = neutralColor;
                    planet.name = $"NeutralPlanet{i}";
                }
                
                // Initialize planet
                if (data != null)
                {
                    planet.Initialize(data, owner, ships);
                }
                
                // Color the planet's sprite
                ColorizePlanet(planet, color);
                
                Debug.Log($"[SimplePlanetColorizer] Setup {planet.name}: Owner={owner}, Ships={ships}, Color={color}");
            }
            
            Debug.Log("[SimplePlanetColorizer] ✅ All planets ready! Try dragging from BLUE to RED planet!");
        }
        
        private void ColorizePlanet(Planet planet, Color color)
        {
            // Try to find SpriteRenderer on planet or children
            SpriteRenderer[] renderers = planet.GetComponentsInChildren<SpriteRenderer>();
            
            foreach (SpriteRenderer renderer in renderers)
            {
                // Skip if it's the ship count display
                if (renderer.name.Contains("Display")) continue;
                
                // Apply color
                renderer.color = color;
            }
            
            // Also try to color the main object
            SpriteRenderer mainRenderer = planet.GetComponent<SpriteRenderer>();
            if (mainRenderer != null)
            {
                mainRenderer.color = color;
            }
        }
        
        private void SpreadOutPlanets(Planet[] planets)
        {
            if (planets.Length == 0) return;
            
            Debug.Log("[SimplePlanetColorizer] Spreading out planets...");
            
            // Arrange planets in a circle or grid
            if (planets.Length <= 3)
            {
                // Simple left-center-right layout
                for (int i = 0; i < planets.Length; i++)
                {
                    float x = (i - 1) * 4f; // -4, 0, 4
                    float y = 0f;
                    planets[i].transform.position = new Vector3(x, y, 0);
                }
            }
            else
            {
                // Circle layout
                float radius = 5f;
                float angleStep = 360f / planets.Length;
                
                for (int i = 0; i < planets.Length; i++)
                {
                    float angle = i * angleStep * Mathf.Deg2Rad;
                    float x = Mathf.Cos(angle) * radius;
                    float y = Mathf.Sin(angle) * radius;
                    planets[i].transform.position = new Vector3(x, y, 0);
                }
            }
        }
        
        [ContextMenu("Setup Planets Now")]
        public void SetupPlanetsManually()
        {
            SetupPlanets();
        }
    }
}
