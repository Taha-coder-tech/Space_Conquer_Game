using UnityEngine;
using System.Collections;
using System.Linq;

namespace SpaceConquest
{
    /// <summary>
    /// Simple game starter - disables conflicting systems and sets up basic gameplay
    /// </summary>
    public class SimpleGameStarter : MonoBehaviour
    {
        [Header("═══ PLANET DATA ═══")]
        [SerializeField] private PlanetData earthData;
        [SerializeField] private PlanetData marsData;
        [SerializeField] private PlanetData moonData;
        
        private void Start()
        {
            // Disable conflicting scripts
            DisableConflictingScripts();
            
            // Setup game
            StartCoroutine(SetupSimpleGame());
        }
        
        private void DisableConflictingScripts()
        {
            // Disable LevelGenerator so it doesn't create extra planets
            MonoBehaviour levelGen = GameObject.Find("LevelManager")?.GetComponent<MonoBehaviour>();
            if (levelGen != null && levelGen.GetType().Name == "LevelGenerator")
            {
                levelGen.enabled = false;
                Debug.Log("Disabled LevelGenerator");
            }
            
            // Disable other setup scripts
            SimplePlanetSetup[] setups = FindObjectsOfType<SimplePlanetSetup>();
            foreach (var s in setups) s.enabled = false;
            
            SimplePlanetColorizer[] colorizers = FindObjectsOfType<SimplePlanetColorizer>();
            foreach (var c in colorizers) c.enabled = false;
            
            CompleteGameSetup[] completeSetups = FindObjectsOfType<CompleteGameSetup>();
            foreach (var cs in completeSetups) cs.enabled = false;
            
            Debug.Log("Disabled conflicting scripts");
        }
        
        private IEnumerator SetupSimpleGame()
        {
            yield return new WaitForSeconds(0.5f);
            
            Debug.Log("=== SIMPLE GAME SETUP ===");
            
            // Find existing planets
            Planet[] allPlanets = FindObjectsOfType<Planet>();
            
            // Delete extra planets created by LevelGenerator
            if (allPlanets.Length > 3)
            {
                Debug.Log($"Found {allPlanets.Length} planets, keeping only 3");
                for (int i = 3; i < allPlanets.Length; i++)
                {
                    Destroy(allPlanets[i].gameObject);
                }
                
                yield return new WaitForSeconds(0.1f);
                allPlanets = FindObjectsOfType<Planet>();
            }
            
            // Setup the 3 planets
            if (allPlanets.Length >= 3)
            {
                // Planet 0 = Player (left)
                SetupPlanet(allPlanets[0], OwnerType.Player, earthData, 50, 
                    new Vector3(-4, 0, 0), new Color(0.3f, 0.5f, 1f), "PlayerPlanet");
                
                // Planet 1 = Enemy (right)
                SetupPlanet(allPlanets[1], OwnerType.Enemy1, marsData, 40,
                    new Vector3(4, 0, 0), new Color(1f, 0.3f, 0.3f), "EnemyPlanet");
                
                // Planet 2 = Neutral (bottom)
                SetupPlanet(allPlanets[2], OwnerType.Neutral, moonData, 20,
                    new Vector3(0, -3, 0), new Color(0.7f, 0.7f, 0.7f), "NeutralPlanet");
            }
            
            // Start AI
            StartCoroutine(SimpleAI());
            
            // Start win/lose check
            StartCoroutine(WinLoseCheck());
            
            Debug.Log("=== GAME READY! Click and drag from BLUE to RED! ===");
        }
        
        private void SetupPlanet(Planet planet, OwnerType owner, PlanetData data, int ships, Vector3 pos, Color color, string name)
        {
            planet.name = name;
            planet.transform.position = pos;
            
            // IMPORTANT: Initialize with planet data first
            if (data != null)
            {
                planet.Initialize(data, owner, ships);
                Debug.Log($"Initialized {name} with PlanetData. ProductionRate={data.productionRate}");
            }
            else
            {
                Debug.LogError($"PlanetData is NULL for {name}!");
            }
            
            // Add collider
            if (planet.GetComponent<CircleCollider2D>() == null)
            {
                CircleCollider2D col = planet.gameObject.AddComponent<CircleCollider2D>();
                col.radius = 1f;
            }
            
            // Color
            SpriteRenderer[] renderers = planet.GetComponentsInChildren<SpriteRenderer>();
            foreach (var r in renderers)
            {
                if (!r.name.Contains("Display"))
                    r.color = color;
            }
            
            Debug.Log($"Setup {name}: {owner}, {ships} ships at {pos}");
        }
        
        private IEnumerator SimpleAI()
        {
            yield return new WaitForSeconds(3f);
            Debug.Log("AI Started");
            
            while (true)
            {
                Planet[] allPlanets = FindObjectsOfType<Planet>();
                Planet[] enemyPlanets = allPlanets.Where(p => p.IsEnemyOwned && p.ShipCount > 5).ToArray();
                
                foreach (Planet enemy in enemyPlanets)
                {
                    Planet[] targets = allPlanets.Where(p => p.IsPlayerOwned).ToArray();
                    if (targets.Length > 0)
                    {
                        Planet target = targets[0];
                        enemy.StartAttacking(target);
                        Debug.Log($"AI: {enemy.name} attacking {target.name}");
                    }
                }
                
                yield return new WaitForSeconds(3f);
            }
        }
        
        private IEnumerator WinLoseCheck()
        {
            yield return new WaitForSeconds(5f);
            
            while (true)
            {
                Planet[] allPlanets = FindObjectsOfType<Planet>();
                int playerPlanets = allPlanets.Count(p => p.IsPlayerOwned);
                int enemyPlanets = allPlanets.Count(p => p.IsEnemyOwned);
                
                if (enemyPlanets == 0 && playerPlanets > 0)
                {
                    Debug.Log("🎉 YOU WIN! Press R to restart");
                    Time.timeScale = 0f;
                    break;
                }
                else if (playerPlanets == 0 && enemyPlanets > 0)
                {
                    Debug.Log("💀 YOU LOSE! Press R to restart");
                    Time.timeScale = 0f;
                    break;
                }
                
                yield return new WaitForSeconds(1f);
            }
        }
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R) && Time.timeScale == 0f)
            {
                Time.timeScale = 1f;
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
                );
            }
            
            // Next level key
            if (Input.GetKeyDown(KeyCode.N) && Time.timeScale == 0f)
            {
                Time.timeScale = 1f;
                
                if (GameManager.Instance != null)
                {
                    int nextLevel = GameManager.Instance.CurrentLevel + 1;
                    GameManager.Instance.SetCurrentLevel(nextLevel);
                }
                
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
                );
            }
        }
    }
}
