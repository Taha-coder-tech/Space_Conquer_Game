// Location: Assets/Scripts/Core/SaveManager.cs
using UnityEngine;
using System;
using System.IO;

namespace SpaceConquest
{
    /// <summary>
    /// Manages saving and loading all game data
    /// Uses JSON serialization for complex data
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static SaveManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ SETTINGS ═══")]
        [SerializeField] private bool autoSave = true;
        [SerializeField] private float autoSaveInterval = 60f;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private string saveFilePath;
        private float lastSaveTime;
        private GameSaveData currentSaveData;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public GameSaveData CurrentSaveData => currentSaveData;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                Initialize();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void Update()
        {
            // Auto save
            if (autoSave && Time.time - lastSaveTime > autoSaveInterval)
            {
                SaveGame();
            }
        }
        
        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                SaveGame();
            }
        }
        
        private void OnApplicationQuit()
        {
            SaveGame();
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        // ═══════════════════════════════════════════
        // INITIALIZATION
        // ═══════════════════════════════════════════
        
        private void Initialize()
        {
            saveFilePath = Path.Combine(Application.persistentDataPath, "gamesave.json");
            LoadGame();
        }
        
        // ═══════════════════════════════════════════
        // SAVE/LOAD GAME
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Save all game data
        /// </summary>
        public void SaveGame()
        {
            try
            {
                currentSaveData = CollectSaveData();
                string json = JsonUtility.ToJson(currentSaveData, true);
                File.WriteAllText(saveFilePath, json);
                lastSaveTime = Time.time;
                
                if (showDebugInfo)
                    Debug.Log($"[SaveManager] Game saved to: {saveFilePath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] Failed to save game: {e.Message}");
            }
        }
        
        /// <summary>
        /// Load all game data
        /// </summary>
        public void LoadGame()
        {
            try
            {
                if (File.Exists(saveFilePath))
                {
                    string json = File.ReadAllText(saveFilePath);
                    currentSaveData = JsonUtility.FromJson<GameSaveData>(json);
                    ApplySaveData(currentSaveData);
                    
                    if (showDebugInfo)
                        Debug.Log("[SaveManager] Game loaded successfully");
                }
                else
                {
                    // Create new save data
                    currentSaveData = CreateNewSaveData();
                    SaveGame();
                    
                    if (showDebugInfo)
                        Debug.Log("[SaveManager] Created new save data");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] Failed to load game: {e.Message}");
                currentSaveData = CreateNewSaveData();
            }
        }
        
        /// <summary>
        /// Delete save data
        /// </summary>
        public void DeleteSaveData()
        {
            try
            {
                if (File.Exists(saveFilePath))
                {
                    File.Delete(saveFilePath);
                }
                
                // Also clear PlayerPrefs
                PlayerPrefs.DeleteAll();
                PlayerPrefs.Save();
                
                currentSaveData = CreateNewSaveData();
                
                if (showDebugInfo)
                    Debug.Log("[SaveManager] Save data deleted");
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] Failed to delete save data: {e.Message}");
            }
        }
        
        // ═══════════════════════════════════════════
        // DATA COLLECTION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Collect all current game data for saving
        /// </summary>
        private GameSaveData CollectSaveData()
        {
            GameSaveData data = new GameSaveData();
            
            // Metadata
            data.saveVersion = 1;
            data.lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            
            // Progress
            data.highestLevel = PlayerPrefs.GetInt("HighestLevel", 1);
            data.totalStars = CalculateTotalStars();
            
            // Currency (from PlayerPrefs - CurrencyManager handles this)
            data.coins = PlayerPrefs.GetInt("PlayerCoins", 500);
            data.diamonds = PlayerPrefs.GetInt("PlayerDiamonds", 50);
            
            // Upgrades
            data.shipSpeedLevel = PlayerPrefs.GetInt("Upgrade_ShipSpeed", 0);
            data.startingShipsLevel = PlayerPrefs.GetInt("Upgrade_StartingShips", 0);
            data.productionSpeedLevel = PlayerPrefs.GetInt("Upgrade_ProductionSpeed", 0);
            
            // Abilities
            data.freezeUnlocked = PlayerPrefs.GetInt("Ability_Freeze_Unlocked", 0) == 1;
            data.freezeUses = PlayerPrefs.GetInt("Ability_Freeze_Uses", 0);
            data.speedBoostUnlocked = PlayerPrefs.GetInt("Ability_SpeedBoost_Unlocked", 0) == 1;
            data.speedBoostUses = PlayerPrefs.GetInt("Ability_SpeedBoost_Uses", 0);
            data.shieldUnlocked = PlayerPrefs.GetInt("Ability_Shield_Unlocked", 0) == 1;
            data.shieldUses = PlayerPrefs.GetInt("Ability_Shield_Uses", 0);
            
            // Daily rewards
            data.lastDailyRewardDay = PlayerPrefs.GetInt("LastDailyRewardDay", 0);
            data.lastDailyRewardDate = PlayerPrefs.GetString("LastDailyRewardDate", "");
            data.dailyRewardStreak = PlayerPrefs.GetInt("DailyRewardStreak", 0);
            
            // Spin wheel
            data.lastSpinDate = PlayerPrefs.GetString("LastSpinDate", "");
            data.freeSpinsToday = PlayerPrefs.GetInt("FreeSpinsToday", 1);
            
            // Card system
            data.cardProgress = PlayerPrefs.GetFloat("CardProgress", 0f);
            
            // Settings
            data.musicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
            data.sfxEnabled = PlayerPrefs.GetInt("SFXEnabled", 1) == 1;
            data.musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
            data.sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
            
            // Tutorial
            data.tutorialCompleted = PlayerPrefs.GetInt("TutorialCompleted", 0) == 1;
            
            // Equipped items
            data.equippedShipSkin = PlayerPrefs.GetString("EquippedShipSkin", "");
            data.equippedPlanetTheme = PlayerPrefs.GetString("EquippedPlanetTheme", "earth");
            
            // Stats
            data.totalGamesPlayed = PlayerPrefs.GetInt("TotalGamesPlayed", 0);
            data.totalWins = PlayerPrefs.GetInt("TotalWins", 0);
            data.totalLosses = PlayerPrefs.GetInt("TotalLosses", 0);
            
            return data;
        }
        
        /// <summary>
        /// Apply loaded save data to game systems
        /// </summary>
        private void ApplySaveData(GameSaveData data)
        {
            // Most data is stored in PlayerPrefs and loaded by individual managers
            // This is mainly for backup/verification
            
            // Verify data integrity
            if (data.coins < 0) data.coins = 0;
            if (data.diamonds < 0) data.diamonds = 0;
            if (data.highestLevel < 1) data.highestLevel = 1;
        }
        
        /// <summary>
        /// Create new save data with defaults
        /// </summary>
        private GameSaveData CreateNewSaveData()
        {
            return new GameSaveData
            {
                saveVersion = 1,
                lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                highestLevel = 1,
                totalStars = 0,
                coins = 500,
                diamonds = 50,
                musicEnabled = true,
                sfxEnabled = true,
                musicVolume = 0.5f,
                sfxVolume = 0.8f,
                freeSpinsToday = 1,
                equippedPlanetTheme = "earth"
            };
        }
        
        // ═══════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Calculate total stars earned
        /// </summary>
        private int CalculateTotalStars()
        {
            int total = 0;
            int highestLevel = PlayerPrefs.GetInt("HighestLevel", 1);
            
            for (int i = 1; i < highestLevel; i++)
            {
                total += PlayerPrefs.GetInt($"Level_{i}_Stars", 0);
            }
            
            return total;
        }
        
        /// <summary>
        /// Get stars for a specific level
        /// </summary>
        public int GetLevelStars(int level)
        {
            return PlayerPrefs.GetInt($"Level_{level}_Stars", 0);
        }
        
        /// <summary>
        /// Set stars for a specific level
        /// </summary>
        public void SetLevelStars(int level, int stars)
        {
            int currentStars = GetLevelStars(level);
            if (stars > currentStars)
            {
                PlayerPrefs.SetInt($"Level_{level}_Stars", stars);
                PlayerPrefs.Save();
            }
        }
        
        /// <summary>
        /// Check if level is unlocked
        /// </summary>
        public bool IsLevelUnlocked(int level)
        {
            int highestLevel = PlayerPrefs.GetInt("HighestLevel", 1);
            return level <= highestLevel;
        }
        
        /// <summary>
        /// Unlock next level
        /// </summary>
        public void UnlockNextLevel()
        {
            int highestLevel = PlayerPrefs.GetInt("HighestLevel", 1);
            PlayerPrefs.SetInt("HighestLevel", highestLevel + 1);
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Record game statistics
        /// </summary>
        public void RecordGamePlayed(bool won)
        {
            int totalGames = PlayerPrefs.GetInt("TotalGamesPlayed", 0) + 1;
            PlayerPrefs.SetInt("TotalGamesPlayed", totalGames);
            
            if (won)
            {
                int totalWins = PlayerPrefs.GetInt("TotalWins", 0) + 1;
                PlayerPrefs.SetInt("TotalWins", totalWins);
            }
            else
            {
                int totalLosses = PlayerPrefs.GetInt("TotalLosses", 0) + 1;
                PlayerPrefs.SetInt("TotalLosses", totalLosses);
            }
            
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Check if this is first time playing
        /// </summary>
        public bool IsFirstTime()
        {
            return !PlayerPrefs.HasKey("TutorialCompleted");
        }
        
        /// <summary>
        /// Mark tutorial as completed
        /// </summary>
        public void CompleteTutorial()
        {
            PlayerPrefs.SetInt("TutorialCompleted", 1);
            PlayerPrefs.Save();
        }
    }
    
    // ═══════════════════════════════════════════
    // SAVE DATA STRUCTURE
    // ═══════════════════════════════════════════
    
    /// <summary>
    /// Complete game save data structure
    /// </summary>
    [Serializable]
    public class GameSaveData
    {
        // Metadata
        public int saveVersion;
        public string lastSaveTime;
        
        // Progress
        public int highestLevel;
        public int totalStars;
        
        // Currency
        public int coins;
        public int diamonds;
        
        // Upgrades
        public int shipSpeedLevel;
        public int startingShipsLevel;
        public int productionSpeedLevel;
        
        // Abilities
        public bool freezeUnlocked;
        public int freezeUses;
        public bool speedBoostUnlocked;
        public int speedBoostUses;
        public bool shieldUnlocked;
        public int shieldUses;
        
        // Daily Rewards
        public int lastDailyRewardDay;
        public string lastDailyRewardDate;
        public int dailyRewardStreak;
        
        // Spin Wheel
        public string lastSpinDate;
        public int freeSpinsToday;
        
        // Card System
        public float cardProgress;
        
        // Settings
        public bool musicEnabled;
        public bool sfxEnabled;
        public float musicVolume;
        public float sfxVolume;
        
        // Tutorial
        public bool tutorialCompleted;
        
        // Equipped Items
        public string equippedShipSkin;
        public string equippedPlanetTheme;
        
        // Statistics
        public int totalGamesPlayed;
        public int totalWins;
        public int totalLosses;
    }
}