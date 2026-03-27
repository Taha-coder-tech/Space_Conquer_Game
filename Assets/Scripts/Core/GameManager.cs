// Location: Assets/Scripts/Core/GameManager.cs
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace SpaceConquest
{
    /// <summary>
    /// Main game controller - manages game state, win/lose conditions
    /// This is a SINGLETON - only one instance exists
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON PATTERN
        // ═══════════════════════════════════════════
        
        public static GameManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS (Set in Inspector)
        // ═══════════════════════════════════════════
        
        [Header("═══ REFERENCES ═══")]
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private InputManager inputManager;
        [SerializeField] private AudioManager audioManager;
        
        [Header("═══ GAME SETTINGS ═══")]
        [SerializeField] private float winCheckDelay = 0.5f;
        [SerializeField] private float bonusLevelChance = 0.15f; // 15% chance
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = true;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private GameState currentState = GameState.Loading;
        private int currentLevel = 1;
        private float levelStartTime;
        private float levelTimer;
        private bool isCheckingWinCondition = false;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public GameState CurrentState => currentState;
        public int CurrentLevel => currentLevel;
        public float LevelTime => Time.time - levelStartTime;
        public float BonusTimeRemaining => levelTimer;
        public bool IsPlaying => currentState == GameState.Playing || currentState == GameState.BonusLevel;
        
        // List of all planets in current level
        private List<Planet> allPlanets = new List<Planet>();
        public List<Planet> AllPlanets => allPlanets;
        
        // List of all active spaceships
        private List<Spaceship> activeSpaceships = new List<Spaceship>();
        public List<Spaceship> ActiveSpaceships => activeSpaceships;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            // Singleton setup
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        
        private void Start()
        {
            // Subscribe to events
            SubscribeToEvents();
            
            // Load saved progress
            LoadProgress();
        }
        
        private void Update()
        {
            if (!IsPlaying) return;
            
            // Update bonus level timer
            if (currentState == GameState.BonusLevel)
            {
                levelTimer -= Time.deltaTime;
                if (levelTimer <= 0)
                {
                    EndBonusLevel();
                }
            }
            
            // Periodic win/lose check
            if (!isCheckingWinCondition)
            {
                StartCoroutine(CheckWinLoseCondition());
            }
        }
        
        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }
        
        // ═══════════════════════════════════════════
        // EVENT SUBSCRIPTIONS
        // ═══════════════════════════════════════════
        
        private void SubscribeToEvents()
        {
            GameEvents.OnPlanetCaptured += HandlePlanetCaptured;
            GameEvents.OnShipReachedPlanet += HandleShipReachedPlanet;
        }
        
        private void UnsubscribeFromEvents()
        {
            GameEvents.OnPlanetCaptured -= HandlePlanetCaptured;
            GameEvents.OnShipReachedPlanet -= HandleShipReachedPlanet;
        }
        
        // ═══════════════════════════════════════════
        // GAME STATE MANAGEMENT
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Change the current game state
        /// </summary>
        public void SetGameState(GameState newState)
        {
            if (currentState == newState) return;
            
            GameState previousState = currentState;
            currentState = newState;
            
            if (showDebugInfo)
                Debug.Log($"[GameManager] State changed: {previousState} → {newState}");
            
            // Handle state-specific logic
            switch (newState)
            {
                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;
                    
                case GameState.Paused:
                    Time.timeScale = 0f;
                    break;
                    
                case GameState.Won:
                    Time.timeScale = 1f;
                    HandleLevelWon();
                    break;
                    
                case GameState.Lost:
                    Time.timeScale = 1f;
                    HandleLevelLost();
                    break;
            }
            
            GameEvents.TriggerGameStateChanged(newState);
        }
        
        /// <summary>
        /// Pause the game
        /// </summary>
        public void PauseGame()
        {
            if (IsPlaying)
            {
                SetGameState(GameState.Paused);
            }
        }
        
        /// <summary>
        /// Resume the game
        /// </summary>
        public void ResumeGame()
        {
            if (currentState == GameState.Paused)
            {
                SetGameState(GameState.Playing);
            }
        }
        
        /// <summary>
        /// Toggle pause state
        /// </summary>
        public void TogglePause()
        {
            if (currentState == GameState.Paused)
                ResumeGame();
            else if (IsPlaying)
                PauseGame();
        }
        
        // ═══════════════════════════════════════════
        // LEVEL MANAGEMENT
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Start a specific level
        /// </summary>
        public void StartLevel(int levelNumber)
        {
            currentLevel = levelNumber;
            SetGameState(GameState.Loading);
            
            // Clear previous level data
            allPlanets.Clear();
            activeSpaceships.Clear();
            
            // Check for bonus level
            bool isBonusLevel = ShouldSpawnBonusLevel(levelNumber);
            
            // Generate or load level
            if (levelManager != null)
            {
                levelManager.LoadLevel(levelNumber, isBonusLevel);
            }
            
            levelStartTime = Time.time;
            
            if (isBonusLevel)
            {
                levelTimer = 90f; // 90 seconds for bonus level
                SetGameState(GameState.BonusLevel);
            }
            else
            {
                SetGameState(GameState.Playing);
            }
            
            GameEvents.TriggerLevelStarted(levelNumber);
            
            // Show tutorial on level 1
            if (levelNumber == 1 && !HasCompletedTutorial())
            {
                GameEvents.TriggerShowTutorial(1);
            }
            
            if (showDebugInfo)
                Debug.Log($"[GameManager] Started Level {levelNumber}" + (isBonusLevel ? " (BONUS)" : ""));
        }
        
        /// <summary>
        /// Restart current level
        /// </summary>
        public void RestartLevel()
        {
            StartLevel(currentLevel);
        }
        
        /// <summary>
        /// Load next level
        /// </summary>
        public void NextLevel()
        {
            StartLevel(currentLevel + 1);
        }
        
        /// <summary>
        /// Set the current level number (for testing/debugging)
        /// </summary>
        public void SetCurrentLevel(int level)
        {
            currentLevel = level;
            
            if (showDebugInfo)
                Debug.Log($"[GameManager] Current level set to: {level}");
        }
        
        /// <summary>
        /// Check if bonus level should appear
        /// </summary>
        private bool ShouldSpawnBonusLevel(int levelNumber)
        {
            // Bonus level appears every 4-8 levels randomly
            if (levelNumber < 5) return false;
            
            // Check if this is a potential bonus level slot
            int lastBonusLevel = PlayerPrefs.GetInt("LastBonusLevel", 0);
            int levelsSinceLast = levelNumber - lastBonusLevel;
            
            if (levelsSinceLast >= 4 && levelsSinceLast <= 8)
            {
                if (Random.value < bonusLevelChance || levelsSinceLast >= 8)
                {
                    PlayerPrefs.SetInt("LastBonusLevel", levelNumber);
                    return true;
                }
            }
            
            return false;
        }
        
        /// <summary>
        /// End bonus level (time ran out)
        /// </summary>
        private void EndBonusLevel()
        {
            // Calculate rewards based on captured planets
            int capturedPlanets = allPlanets.Count(p => p.Owner == OwnerType.Player);
            int totalPlanets = allPlanets.Count;
            
            int coinsReward = capturedPlanets * 25;
            int diamondsReward = capturedPlanets * 2;
            
            // Award currency
            CurrencyManager.Instance?.AddCoins(coinsReward);
            CurrencyManager.Instance?.AddDiamonds(diamondsReward);
            
            if (showDebugInfo)
                Debug.Log($"[GameManager] Bonus Level ended! Captured {capturedPlanets}/{totalPlanets}. Rewards: {coinsReward} coins, {diamondsReward} diamonds");
            
            // Move to next regular level
            SetGameState(GameState.Won);
        }
        
        // ═══════════════════════════════════════════
        // WIN/LOSE CONDITIONS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Check if player has won or lost
        /// </summary>
        private System.Collections.IEnumerator CheckWinLoseCondition()
        {
            isCheckingWinCondition = true;
            yield return new WaitForSeconds(winCheckDelay);
            
            if (!IsPlaying)
            {
                isCheckingWinCondition = false;
                yield break;
            }
            
            // Count planets by owner
            int playerPlanets = 0;
            int enemyPlanets = 0;
            
            foreach (Planet planet in allPlanets)
            {
                if (planet.Owner == OwnerType.Player)
                    playerPlanets++;
                else if (planet.Owner != OwnerType.Neutral)
                    enemyPlanets++;
            }
            
            // Count player ships in flight
            int playerShipsInFlight = activeSpaceships.Count(s => s.Owner == OwnerType.Player);
            
            if (showDebugInfo)
                Debug.Log($"[GameManager] Check: Player Planets={playerPlanets}, Enemy Planets={enemyPlanets}, Player Ships Flying={playerShipsInFlight}");
            
            // WIN CONDITION: All enemies destroyed
            if (enemyPlanets == 0 && currentState != GameState.BonusLevel)
            {
                SetGameState(GameState.Won);
            }
            // LOSE CONDITION: No planets AND no ships in flight
            else if (playerPlanets == 0 && playerShipsInFlight == 0)
            {
                SetGameState(GameState.Lost);
            }
            
            isCheckingWinCondition = false;
        }
        
        /// <summary>
        /// Handle level won
        /// </summary>
        private void HandleLevelWon()
        {
            float timeTaken = LevelTime;
            int shipsRemaining = GetPlayerTotalShips();
            
            // Calculate stars
            int stars = CalculateStars(timeTaken, shipsRemaining);
            
            // Calculate rewards
            int coinsReward = CalculateCoinsReward(stars);
            int diamondsReward = CalculateDiamondsReward(stars);
            
            // Award currency
            CurrencyManager.Instance?.AddCoins(coinsReward);
            CurrencyManager.Instance?.AddDiamonds(diamondsReward);
            
            // Add card progress
            float cardProgress = stars == 3 ? 40f : stars == 2 ? 25f : 15f;
            CardManager.Instance?.AddProgress(cardProgress);
            
            // Save progress
            SaveLevelProgress(currentLevel, stars);
            
            // Trigger event
            GameEvents.TriggerLevelCompleted(currentLevel, stars);
            
            if (showDebugInfo)
                Debug.Log($"[GameManager] Level {currentLevel} Won! Stars: {stars}, Coins: {coinsReward}, Diamonds: {diamondsReward}");
        }
        
        /// <summary>
        /// Handle level lost
        /// </summary>
        private void HandleLevelLost()
        {
            // Award consolation coins
            CurrencyManager.Instance?.AddCoins(10);
            
            if (showDebugInfo)
                Debug.Log($"[GameManager] Level {currentLevel} Lost!");
        }
        
        /// <summary>
        /// Calculate star rating based on performance
        /// </summary>
        private int CalculateStars(float timeTaken, int shipsRemaining)
        {
            // Get level data for par time
            float parTime = levelManager?.CurrentLevelData?.parTimeSeconds ?? 60f;
            int maxShipsStart = GetMaxPossibleShips();
            
            // Calculate percentages
            float timeBonus = Mathf.Max(0, (parTime - timeTaken) / parTime * 100f);
            float shipsBonus = maxShipsStart > 0 ? (float)shipsRemaining / maxShipsStart * 100f : 100f;
            float difficultyBonus = currentLevel * 0.5f;
            
            // Calculate total score
            float score = (shipsBonus * 0.4f) + (timeBonus * 0.4f) + (difficultyBonus * 0.2f);
            
            // Determine stars
            if (score > 75) return 3;
            if (score > 45) return 2;
            return 1;
        }
        
        /// <summary>
        /// Calculate coin reward based on stars
        /// </summary>
        private int CalculateCoinsReward(int stars)
        {
            int shipsRemaining = GetPlayerTotalShips();
            int baseReward = stars switch
            {
                3 => 80,
                2 => 50,
                _ => 30
            };
            
            return baseReward + shipsRemaining; // +1 coin per ship remaining
        }
        
        /// <summary>
        /// Calculate diamond reward based on stars
        /// </summary>
        private int CalculateDiamondsReward(int stars)
        {
            int baseReward = Random.Range(1, 4); // 1-3 diamonds
            
            // Bonus every 5 levels
            if (currentLevel % 5 == 0)
            {
                baseReward += Random.Range(5, 11); // +5-10 diamonds
            }
            
            // Random chance for extra
            if (Random.value < 0.3f) // 30% chance
            {
                baseReward += Random.Range(1, 6);
            }
            
            return baseReward;
        }
        
        // ═══════════════════════════════════════════
        // PLANET & SHIP REGISTRATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Register a planet with the game manager
        /// </summary>
        public void RegisterPlanet(Planet planet)
        {
            if (!allPlanets.Contains(planet))
            {
                allPlanets.Add(planet);
            }
        }
        
        /// <summary>
        /// Unregister a planet
        /// </summary>
        public void UnregisterPlanet(Planet planet)
        {
            allPlanets.Remove(planet);
        }
        
        /// <summary>
        /// Register a spaceship
        /// </summary>
        public void RegisterSpaceship(Spaceship ship)
        {
            if (!activeSpaceships.Contains(ship))
            {
                activeSpaceships.Add(ship);
            }
        }
        
        /// <summary>
        /// Unregister a spaceship (destroyed or reached destination)
        /// </summary>
        public void UnregisterSpaceship(Spaceship ship)
        {
            activeSpaceships.Remove(ship);
        }
        
        // ═══════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get all planets owned by a specific owner
        /// </summary>
        public List<Planet> GetPlanetsByOwner(OwnerType owner)
        {
            return allPlanets.Where(p => p.Owner == owner).ToList();
        }
        
        /// <summary>
        /// Get total ships player has (on planets + in flight)
        /// </summary>
        private int GetPlayerTotalShips()
        {
            int onPlanets = allPlanets.Where(p => p.Owner == OwnerType.Player).Sum(p => p.ShipCount);
            int inFlight = activeSpaceships.Count(s => s.Owner == OwnerType.Player);
            return onPlanets + inFlight;
        }
        
        /// <summary>
        /// Get maximum possible ships at level start
        /// </summary>
        private int GetMaxPossibleShips()
        {
            return allPlanets.Sum(p => p.PlanetData?.startingUnitsOwned ?? 50);
        }
        
        // ═══════════════════════════════════════════
        // SAVE/LOAD
        // ═══════════════════════════════════════════
        
        private void LoadProgress()
        {
            currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        }
        
        private void SaveLevelProgress(int level, int stars)
        {
            // Save highest level reached
            int highestLevel = PlayerPrefs.GetInt("HighestLevel", 1);
            if (level >= highestLevel)
            {
                PlayerPrefs.SetInt("HighestLevel", level + 1);
            }
            
            // Save star rating for this level
            string key = $"Level_{level}_Stars";
            int previousStars = PlayerPrefs.GetInt(key, 0);
            if (stars > previousStars)
            {
                PlayerPrefs.SetInt(key, stars);
            }
            
            PlayerPrefs.Save();
        }
        
        private bool HasCompletedTutorial()
        {
            return PlayerPrefs.GetInt("TutorialCompleted", 0) == 1;
        }
        
        public void CompleteTutorial()
        {
            PlayerPrefs.SetInt("TutorialCompleted", 1);
            PlayerPrefs.Save();
        }
        
        // ═══════════════════════════════════════════
        // EVENT HANDLERS
        // ═══════════════════════════════════════════
        
        private void HandlePlanetCaptured(Planet planet, OwnerType oldOwner, OwnerType newOwner)
        {
            if (showDebugInfo)
                Debug.Log($"[GameManager] Planet {planet.name} captured! {oldOwner} → {newOwner}");
        }
        
        private void HandleShipReachedPlanet(Spaceship ship, Planet planet)
        {
            // Ship will handle the combat logic
        }
    }
}