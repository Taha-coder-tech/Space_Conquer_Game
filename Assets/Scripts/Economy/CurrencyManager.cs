// Location: Assets/Scripts/Economy/CurrencyManager.cs
using UnityEngine;
using System;

namespace SpaceConquest
{
    /// <summary>
    /// Manages all in-game currencies (Coins and Diamonds)
    /// Handles earning, spending, and saving currency
    /// </summary>
    public class CurrencyManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static CurrencyManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ STARTING CURRENCY ═══")]
        [SerializeField] private int startingCoins = 500;
        [SerializeField] private int startingDiamonds = 50;
        
        [Header("═══ LIMITS ═══")]
        [SerializeField] private int maxCoins = 9999999;
        [SerializeField] private int maxDiamonds = 999999;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private int coins = 0;
        private int diamonds = 0;
        
        // Save keys
        private const string COINS_KEY = "PlayerCoins";
        private const string DIAMONDS_KEY = "PlayerDiamonds";
        
        // ═══════════════════════════════════════════
        // EVENTS
        // ═══════════════════════════════════════════
        
        public event Action<int> OnCoinsChanged;
        public event Action<int> OnDiamondsChanged;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public int Coins => coins;
        public int Diamonds => diamonds;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadCurrency();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                SaveCurrency();
            }
        }
        
        private void OnApplicationQuit()
        {
            SaveCurrency();
        }
        
        // ═══════════════════════════════════════════
        // COINS MANAGEMENT
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Add coins to player's balance
        /// </summary>
        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            
            int oldCoins = coins;
            coins = Mathf.Min(coins + amount, maxCoins);
            
            SaveCurrency();
            OnCoinsChanged?.Invoke(coins);
            GameEvents.TriggerCoinsChanged(oldCoins, coins);
            
            if (showDebugInfo)
                Debug.Log($"[CurrencyManager] +{amount} Coins. Total: {coins}");
        }
        
        /// <summary>
        /// Spend coins if player has enough
        /// </summary>
        public bool SpendCoins(int amount)
        {
            if (amount <= 0) return true;
            if (coins < amount) return false;
            
            int oldCoins = coins;
            coins -= amount;
            
            SaveCurrency();
            OnCoinsChanged?.Invoke(coins);
            GameEvents.TriggerCoinsChanged(oldCoins, coins);
            
            if (showDebugInfo)
                Debug.Log($"[CurrencyManager] -{amount} Coins. Total: {coins}");
            
            return true;
        }
        
        /// <summary>
        /// Check if player has enough coins
        /// </summary>
        public bool HasCoins(int amount)
        {
            return coins >= amount;
        }
        
        // ═══════════════════════════════════════════
        // DIAMONDS MANAGEMENT
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Add diamonds to player's balance
        /// </summary>
        public void AddDiamonds(int amount)
        {
            if (amount <= 0) return;
            
            int oldDiamonds = diamonds;
            diamonds = Mathf.Min(diamonds + amount, maxDiamonds);
            
            SaveCurrency();
            OnDiamondsChanged?.Invoke(diamonds);
            GameEvents.TriggerDiamondsChanged(oldDiamonds, diamonds);
            
            if (showDebugInfo)
                Debug.Log($"[CurrencyManager] +{amount} Diamonds. Total: {diamonds}");
        }
        
        /// <summary>
        /// Spend diamonds if player has enough
        /// </summary>
        public bool SpendDiamonds(int amount)
        {
            if (amount <= 0) return true;
            if (diamonds < amount) return false;
            
            int oldDiamonds = diamonds;
            diamonds -= amount;
            
            SaveCurrency();
            OnDiamondsChanged?.Invoke(diamonds);
            GameEvents.TriggerDiamondsChanged(oldDiamonds, diamonds);
            
            if (showDebugInfo)
                Debug.Log($"[CurrencyManager] -{amount} Diamonds. Total: {diamonds}");
            
            return true;
        }
        
        /// <summary>
        /// Check if player has enough diamonds
        /// </summary>
        public bool HasDiamonds(int amount)
        {
            return diamonds >= amount;
        }
        
        // ═══════════════════════════════════════════
        // CONVERSION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Convert diamonds to coins
        /// </summary>
        public bool ConvertDiamondsToCoins(int diamondAmount, int coinAmount)
        {
            if (!SpendDiamonds(diamondAmount)) return false;
            
            AddCoins(coinAmount);
            return true;
        }
        
        // ═══════════════════════════════════════════
        // REWARD CALCULATIONS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Calculate level win rewards
        /// </summary>
        public (int coins, int diamonds) CalculateLevelReward(int levelNumber, int stars, int shipsRemaining)
        {
            // Base coins based on stars
            int coinReward = stars switch
            {
                3 => 80,
                2 => 50,
                _ => 30
            };
            
            // Bonus per ship remaining
            coinReward += shipsRemaining;
            
            // Base diamonds (random 1-3)
            int diamondReward = UnityEngine.Random.Range(1, 4);
            
            // Bonus every 5 levels
            if (levelNumber % 5 == 0)
            {
                diamondReward += UnityEngine.Random.Range(5, 11);
            }
            
            // Random bonus (30% chance)
            if (UnityEngine.Random.value < 0.3f)
            {
                diamondReward += UnityEngine.Random.Range(1, 6);
            }
            
            return (coinReward, diamondReward);
        }
        
        /// <summary>
        /// Calculate bonus level rewards
        /// </summary>
        public (int coins, int diamonds) CalculateBonusLevelReward(int capturedPlanets, int totalPlanets)
        {
            int coinReward = capturedPlanets * 25;
            int diamondReward = capturedPlanets * 2;
            
            // Bonus for capturing all
            if (capturedPlanets >= totalPlanets)
            {
                coinReward += 50;
                diamondReward += 10;
            }
            
            return (coinReward, diamondReward);
        }
        
        // ═══════════════════════════════════════════
        // SAVE/LOAD
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Load currency from PlayerPrefs
        /// </summary>
        private void LoadCurrency()
        {
            // Check if this is first time (no save exists)
            if (!PlayerPrefs.HasKey(COINS_KEY))
            {
                coins = startingCoins;
                diamonds = startingDiamonds;
                SaveCurrency();
                
                if (showDebugInfo)
                    Debug.Log("[CurrencyManager] First time - initialized with starting currency");
            }
            else
            {
                coins = PlayerPrefs.GetInt(COINS_KEY, startingCoins);
                diamonds = PlayerPrefs.GetInt(DIAMONDS_KEY, startingDiamonds);
                
                if (showDebugInfo)
                    Debug.Log($"[CurrencyManager] Loaded: {coins} Coins, {diamonds} Diamonds");
            }
        }
        
        /// <summary>
        /// Save currency to PlayerPrefs
        /// </summary>
        private void SaveCurrency()
        {
            PlayerPrefs.SetInt(COINS_KEY, coins);
            PlayerPrefs.SetInt(DIAMONDS_KEY, diamonds);
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Reset currency to starting values (for testing)
        /// </summary>
        [ContextMenu("Reset Currency")]
        public void ResetCurrency()
        {
            coins = startingCoins;
            diamonds = startingDiamonds;
            SaveCurrency();
            
            OnCoinsChanged?.Invoke(coins);
            OnDiamondsChanged?.Invoke(diamonds);
            
            Debug.Log("[CurrencyManager] Currency reset to starting values");
        }
        
        /// <summary>
        /// Add debug currency (for testing)
        /// </summary>
        [ContextMenu("Add Debug Currency")]
        public void AddDebugCurrency()
        {
            AddCoins(10000);
            AddDiamonds(1000);
        }
    }
}