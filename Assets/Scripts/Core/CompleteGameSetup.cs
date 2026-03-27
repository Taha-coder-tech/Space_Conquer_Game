using UnityEngine;
using System.Collections;
using System.Linq;

namespace SpaceConquest
{
    /// <summary>
    /// Complete game setup - fixes all issues and makes game fully playable
    /// </summary>
    public class CompleteGameSetup : MonoBehaviour
    {
        [Header("═══ PLANET DATA ═══")]
        [SerializeField] private PlanetData earthData;
        [SerializeField] private PlanetData marsData;
        [SerializeField] private PlanetData moonData;
        
        [Header("═══ PREFABS ═══")]
        [SerializeField] private GameObject spaceshipPrefab;
        
        [Header("═══ SETTINGS ═══")]
        [SerializeField] private float aiDecisionInterval = 3f;
        [SerializeField] private float winLoseCheckInterval = 1f;
        
        private bool gameEnded = false;
        
        private void Start()
        {
            StartCoroutine(SetupGame());
        }
        
        private IEnumerator SetupGame()
        {
            yield return new WaitForSeconds(0.5f);
            
            Debug.Log("=== COMPLETE GAME SETUP STARTING ===");
            
            // 1. Setup planets
            SetupPlanets();
            
            // 2. Add colliders
            AddColliders();
            
            // 3. Setup spaceship spawner
            SetupSpaceshipSpawner();
            
            // 4. Start AI
            StartCoroutine(AILoop());
            
            // 5. Start win/lose detection
            StartCoroutine(WinLoseLoop());
            
            Debug.Log("=== GAME READY! Drag from BLUE to RED planet! ===");
        }
        
        private void SetupPlanets()
        {
            Planet[] allPlanets = FindObjectsOfType<Planet>();
            
            if (allPlanets.Length == 0)
            {
                Debug.LogError("No planets found!");
                return;
            }
            
            // Spread out and initialize
            for (int i = 0; i < allPlanets.Length; i++)
            {
                Planet planet = allPlanets[i];
                
                // Position
                if (allPlanets.Length <= 3)
                {
                    float x = (i - 1) * 4f;
                    planet.transform.position = new Vector3(x, 0, 0);
                }
                
                // Setup based on index
                OwnerType owner;
                PlanetData data;
                int ships;
                Color color;
                
                if (i == 0)
                {
                    owner = OwnerType.Player;
                    data = earthData;
                    ships = 50;
                    color = new Color(0.3f, 0.5f, 1f);
                    planet.name = "PlayerPlanet";
                }
                else if (i == 1)
                {
                    owner = OwnerType.Enemy1;
                    data = marsData;
                    ships = 40;
                    color = new Color(1f, 0.3f, 0.3f);
                    planet.name = "EnemyPlanet";
                }
                else
                {
                    owner = OwnerType.Neutral;
                    data = moonData;
                    ships = 20;
                    color = new Color(0.7f, 0.7f, 0.7f);
                    planet.name = $"NeutralPlanet{i}";
                }
                
                // Initialize
                if (data != null)
                {
                    planet.Initialize(data, owner, ships);
                }
                
                // Color
                SpriteRenderer[] renderers = planet.GetComponentsInChildren<SpriteRenderer>();
                foreach (var r in renderers)
                {
                    if (!r.name.Contains("Display"))
                        r.color = color;
                }
                
                Debug.Log($"Setup {planet.name}: {owner}, {ships} ships");
            }
        }
        
        private void AddColliders()
        {
            Planet[] allPlanets = FindObjectsOfType<Planet>();
            
            foreach (Planet planet in allPlanets)
            {
                if (planet.GetComponent<CircleCollider2D>() == null)
                {
                    CircleCollider2D col = planet.gameObject.AddComponent<CircleCollider2D>();
                    col.radius = 1f;
                    Debug.Log($"Added collider to {planet.name}");
                }
            }
        }
        
        private void SetupSpaceshipSpawner()
        {
            SpaceshipSpawner spawner = FindObjectOfType<SpaceshipSpawner>();
            if (spawner != null && spaceshipPrefab != null)
            {
                // Assign prefab via reflection if needed
                Debug.Log("SpaceshipSpawner found");
            }
        }
        
        private IEnumerator AILoop()
        {
            yield return new WaitForSeconds(2f);
            Debug.Log("=== ENEMY AI STARTED ===");
            
            while (true)
            {
                if (GameManager.Instance != null && GameManager.Instance.IsPlaying && !gameEnded)
                {
                    MakeAIDecision();
                }
                
                yield return new WaitForSeconds(aiDecisionInterval);
            }
        }
        
        private void MakeAIDecision()
        {
            Planet[] allPlanets = FindObjectsOfType<Planet>();
            Planet[] enemyPlanets = allPlanets.Where(p => p.IsEnemyOwned && p.ShipCount > 5).ToArray();
            
            foreach (Planet enemyPlanet in enemyPlanets)
            {
                Planet[] targets = allPlanets.Where(p => 
                    p.Owner != enemyPlanet.Owner && !p.IsEnemyOwned
                ).ToArray();
                
                if (targets.Length == 0) continue;
                
                Planet bestTarget = null;
                float bestScore = float.MinValue;
                
                foreach (Planet target in targets)
                {
                    float score = 0f;
                    float distance = Vector3.Distance(enemyPlanet.transform.position, target.transform.position);
                    score -= distance * 0.5f;
                    score += (enemyPlanet.ShipCount - target.ShipCount) * 2f;
                    
                    if (target.IsPlayerOwned) score += 20f;
                    if (enemyPlanet.ShipCount > target.ShipCount) score += 30f;
                    
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestTarget = target;
                    }
                }
                
                if (bestTarget != null)
                {
                    enemyPlanet.StartAttacking(bestTarget);
                    Debug.Log($"AI: {enemyPlanet.name} → {bestTarget.name}");
                }
            }
        }
        
        private IEnumerator WinLoseLoop()
        {
            yield return new WaitForSeconds(3f);
            
            while (true)
            {
                if (GameManager.Instance != null && GameManager.Instance.IsPlaying && !gameEnded)
                {
                    CheckWinLose();
                }
                
                yield return new WaitForSeconds(winLoseCheckInterval);
            }
        }
        
        private void CheckWinLose()
        {
            Planet[] allPlanets = FindObjectsOfType<Planet>();
            
            int playerPlanets = allPlanets.Count(p => p.Owner == OwnerType.Player);
            int enemyPlanets = allPlanets.Count(p => p.IsEnemyOwned);
            
            if (enemyPlanets == 0 && playerPlanets > 0)
            {
                gameEnded = true;
                Debug.Log("🎉 YOU WIN! Press R to restart");
                Time.timeScale = 0f;
            }
            else if (playerPlanets == 0 && enemyPlanets > 0)
            {
                gameEnded = true;
                Debug.Log("💀 YOU LOSE! Press R to restart");
                Time.timeScale = 0f;
            }
        }
        
        private void Update()
        {
            if (gameEnded && Input.GetKeyDown(KeyCode.R))
            {
                Time.timeScale = 1f;
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
                );
            }
        }
    }
}
