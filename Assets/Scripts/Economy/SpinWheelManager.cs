// Location: Assets/Scripts/Economy/SpinWheelManager.cs
using UnityEngine;
using System;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Manages the spin wheel feature
    /// </summary>
    public class SpinWheelManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static SpinWheelManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ WHEEL SEGMENTS ═══")]
        [SerializeField] private List<WheelSegment> segments;
        
        [Header("═══ SETTINGS ═══")]
        [SerializeField] private int freeSpinsPerDay = 1;
        [SerializeField] private int adSpinDiamondCost = 0; // Free with ad
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private int freeSpinsRemaining;
        private DateTime lastSpinDate;
        
        // ═══════════════════════════════════════════
        // EVENTS
        // ═══════════════════════════════════════════
        
        public event Action<WheelSegment> OnSpinComplete;
        public event Action OnFreeSpinUsed;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public int FreeSpinsRemaining => freeSpinsRemaining;
        public bool CanFreeSpin => freeSpinsRemaining > 0;
        public List<WheelSegment> Segments => segments;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeSegments();
                LoadData();
                CheckNewDay();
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
        
        // ═══════════════════════════════════════════
        // INITIALIZATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Initialize default segments if not set
        /// </summary>
        private void InitializeSegments()
        {
            if (segments == null || segments.Count == 0)
            {
                segments = new List<WheelSegment>
                {
                    new WheelSegment { rewardType = SpinRewardType.Coins, amount = 50, weight = 25 },
                    new WheelSegment { rewardType = SpinRewardType.Coins, amount = 100, weight = 20 },
                    new WheelSegment { rewardType = SpinRewardType.Coins, amount = 150, weight = 15 },
                    new WheelSegment { rewardType = SpinRewardType.Coins, amount = 200, weight = 10 },
                    new WheelSegment { rewardType = SpinRewardType.Diamonds, amount = 20, weight = 12 },
                    new WheelSegment { rewardType = SpinRewardType.Diamonds, amount = 50, weight = 8 },
                    new WheelSegment { rewardType = SpinRewardType.Ability, abilityType = AbilityType.SpeedBoost, amount = 1, weight = 7 },
                    new WheelSegment { rewardType = SpinRewardType.Skin, weight = 3 }
                };
            }
        }
        
        /// <summary>
        /// Check if it's a new day and reset spins
        /// </summary>
        private void CheckNewDay()
        {
            DateTime today = DateTime.Now.Date;
            
            if (lastSpinDate != today)
            {
                freeSpinsRemaining = freeSpinsPerDay;
                lastSpinDate = today;
                SaveData();
                
                if (showDebugInfo)
                    Debug.Log("[SpinWheelManager] New day - free spins reset");
            }
        }
        
        // ═══════════════════════════════════════════
        // SPINNING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Perform a free spin
        /// </summary>
        public WheelSegment SpinFree()
        {
            if (freeSpinsRemaining <= 0)
            {
                if (showDebugInfo)
                    Debug.Log("[SpinWheelManager] No free spins remaining!");
                return null;
            }
            
            freeSpinsRemaining--;
            SaveData();
            OnFreeSpinUsed?.Invoke();
            
            return PerformSpin();
        }
        
        /// <summary>
        /// Perform a spin after watching ad
        /// </summary>
        public WheelSegment SpinWithAd()
        {
            // In real implementation, this would be called after ad completion
            return PerformSpin();
        }
        
        /// <summary>
        /// Perform the actual spin and get result
        /// </summary>
        private WheelSegment PerformSpin()
        {
            // Calculate total weight
            float totalWeight = 0f;
            foreach (var segment in segments)
            {
                totalWeight += segment.weight;
            }
            
            // Random selection based on weight
            float randomValue = UnityEngine.Random.Range(0f, totalWeight);
            float currentWeight = 0f;
            
            WheelSegment selectedSegment = segments[0];
            
            foreach (var segment in segments)
            {
                currentWeight += segment.weight;
                if (randomValue <= currentWeight)
                {
                    selectedSegment = segment;
                    break;
                }
            }
            
            // Grant reward
            GrantSpinReward(selectedSegment);
            
            // Trigger event
            OnSpinComplete?.Invoke(selectedSegment);
            
            if (showDebugInfo)
                Debug.Log($"[SpinWheelManager] Spin result: {selectedSegment.GetDescription()}");
            
            return selectedSegment;
        }
        
        /// <summary>
        /// Grant the spin reward
        /// </summary>
        private void GrantSpinReward(WheelSegment segment)
        {
            switch (segment.rewardType)
            {
                case SpinRewardType.Coins:
                    CurrencyManager.Instance?.AddCoins(segment.amount);
                    break;
                    
                case SpinRewardType.Diamonds:
                    CurrencyManager.Instance?.AddDiamonds(segment.amount);
                    break;
                    
                case SpinRewardType.Ability:
                    AbilityManager.Instance?.AddUses(segment.abilityType, segment.amount);
                    break;
                    
                case SpinRewardType.Skin:
                    // Grant random skin
                    // This would be implemented with the skin system
                    break;
            }
        }
        
        /// <summary>
        /// Get segment index for a given result (for UI animation)
        /// </summary>
        public int GetSegmentIndex(WheelSegment segment)
        {
            return segments.IndexOf(segment);
        }
        
        // ═══════════════════════════════════════════
        // SAVE/LOAD
        // ═══════════════════════════════════════════
        
        private void LoadData()
        {
            freeSpinsRemaining = PlayerPrefs.GetInt("SpinWheel_FreeSpins", freeSpinsPerDay);
            
            string dateStr = PlayerPrefs.GetString("SpinWheel_LastDate", "");
            if (!string.IsNullOrEmpty(dateStr))
            {
                DateTime.TryParse(dateStr, out lastSpinDate);
            }
            else
            {
                lastSpinDate = DateTime.MinValue;
            }
        }
        
        private void SaveData()
        {
            PlayerPrefs.SetInt("SpinWheel_FreeSpins", freeSpinsRemaining);
            PlayerPrefs.SetString("SpinWheel_LastDate", lastSpinDate.ToString("yyyy-MM-dd"));
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Reset spin wheel (for testing)
        /// </summary>
        [ContextMenu("Reset Spin Wheel")]
        public void ResetSpinWheel()
        {
            freeSpinsRemaining = freeSpinsPerDay;
            lastSpinDate = DateTime.Now.Date;
            SaveData();
            Debug.Log("[SpinWheelManager] Spin wheel reset");
        }
    }
    
    // ═══════════════════════════════════════════
    // WHEEL SEGMENT DATA
    // ═══════════════════════════════════════════
    
    /// <summary>
    /// Types of spin rewards
    /// </summary>
    public enum SpinRewardType
    {
        Coins,
        Diamonds,
        Ability,
        Skin
    }
    
    /// <summary>
    /// Wheel segment configuration
    /// </summary>
    [Serializable]
    public class WheelSegment
    {
        public SpinRewardType rewardType;
        public int amount;
        public AbilityType abilityType;
        public float weight;
        public Color segmentColor;
        public Sprite icon;
        
        /// <summary>
        /// Get description of this segment
        /// </summary>
        public string GetDescription()
        {
            return rewardType switch
            {
                SpinRewardType.Coins => $"{amount} Coins",
                SpinRewardType.Diamonds => $"{amount} Diamonds",
                SpinRewardType.Ability => $"{abilityType}",
                SpinRewardType.Skin => "Random Skin",
                _ => "Unknown"
            };
        }
    }
}