// Location: Assets/Scripts/Economy/DailyRewardManager.cs
using UnityEngine;
using System;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Manages daily login rewards
    /// 7-day cycle with increasing rewards
    /// </summary>
    public class DailyRewardManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static DailyRewardManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ REWARD CONFIGURATION ═══")]
        [SerializeField] private List<DailyReward> rewards;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private int currentDay = 0;
        private int streak = 0;
        private DateTime lastClaimDate;
        private bool hasClaimedToday = false;
        
        // ═══════════════════════════════════════════
        // EVENTS
        // ═══════════════════════════════════════════
        
        public event Action<DailyReward, int> OnRewardClaimed;
        public event Action OnStreakReset;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public int CurrentDay => currentDay;
        public int Streak => streak;
        public bool HasClaimedToday => hasClaimedToday;
        public bool CanClaim => !hasClaimedToday;
        public DailyReward TodayReward => GetRewardForDay(currentDay);
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeRewards();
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
        /// Initialize default rewards if not set
        /// </summary>
        private void InitializeRewards()
        {
            if (rewards == null || rewards.Count == 0)
            {
                rewards = new List<DailyReward>
                {
                    new DailyReward { day = 1, rewardType = DailyRewardType.Coins, amount = 50 },
                    new DailyReward { day = 2, rewardType = DailyRewardType.Coins, amount = 100 },
                    new DailyReward { day = 3, rewardType = DailyRewardType.Diamonds, amount = 5 },
                    new DailyReward { day = 4, rewardType = DailyRewardType.Coins, amount = 200 },
                    new DailyReward { day = 5, rewardType = DailyRewardType.Chest, chestType = ChestType.Bronze },
                    new DailyReward { day = 6, rewardType = DailyRewardType.Diamonds, amount = 10 },
                    new DailyReward { day = 7, rewardType = DailyRewardType.ChestAndCoins, chestType = ChestType.Silver, amount = 300 }
                };
            }
        }
        
        // ═══════════════════════════════════════════
        // DAILY CHECK
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Check if it's a new day and update state
        /// </summary>
        public void CheckNewDay()
        {
            DateTime now = DateTime.Now.Date;
            
            if (lastClaimDate == DateTime.MinValue)
            {
                // First time playing
                currentDay = 0;
                streak = 0;
                hasClaimedToday = false;
            }
            else if (now == lastClaimDate)
            {
                // Same day - already claimed
                hasClaimedToday = true;
            }
            else if (now == lastClaimDate.AddDays(1))
            {
                // Next day - continue streak
                hasClaimedToday = false;
                // Day advances when claimed
            }
            else
            {
                // Missed a day - reset streak
                currentDay = 0;
                streak = 0;
                hasClaimedToday = false;
                OnStreakReset?.Invoke();
                
                if (showDebugInfo)
                    Debug.Log("[DailyRewardManager] Streak reset - missed a day");
            }
            
            if (showDebugInfo)
                Debug.Log($"[DailyRewardManager] Current day: {currentDay}, Streak: {streak}, Claimed today: {hasClaimedToday}");
        }
        
        // ═══════════════════════════════════════════
        // CLAIM REWARD
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Claim today's daily reward
        /// </summary>
        public bool ClaimReward()
        {
            if (hasClaimedToday)
            {
                if (showDebugInfo)
                    Debug.Log("[DailyRewardManager] Already claimed today!");
                return false;
            }
            
            DailyReward reward = GetRewardForDay(currentDay);
            if (reward == null)
            {
                Debug.LogError("[DailyRewardManager] No reward found for current day!");
                return false;
            }
            
            // Grant reward
            GrantReward(reward);
            
            // Update state
            hasClaimedToday = true;
            lastClaimDate = DateTime.Now.Date;
            streak++;
            
            // Move to next day
            currentDay = (currentDay + 1) % rewards.Count;
            
            // Save
            SaveData();
            
            // Trigger event
            OnRewardClaimed?.Invoke(reward, streak);
            
            if (showDebugInfo)
                Debug.Log($"[DailyRewardManager] Claimed reward for day {reward.day}. New streak: {streak}");
            
            return true;
        }
        
        /// <summary>
        /// Grant the reward to the player
        /// </summary>
        private void GrantReward(DailyReward reward)
        {
            switch (reward.rewardType)
            {
                case DailyRewardType.Coins:
                    CurrencyManager.Instance?.AddCoins(reward.amount);
                    break;
                    
                case DailyRewardType.Diamonds:
                    CurrencyManager.Instance?.AddDiamonds(reward.amount);
                    break;
                    
                case DailyRewardType.Chest:
                    ChestManager.Instance?.OpenChest(reward.chestType);
                    break;
                    
                case DailyRewardType.ChestAndCoins:
                    ChestManager.Instance?.OpenChest(reward.chestType);
                    CurrencyManager.Instance?.AddCoins(reward.amount);
                    break;
                    
                case DailyRewardType.Ability:
                    AbilityManager.Instance?.AddUses(reward.abilityType, reward.amount);
                    break;
            }
        }
        
        // ═══════════════════════════════════════════
        // QUERIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get reward for a specific day (0-indexed)
        /// </summary>
        public DailyReward GetRewardForDay(int day)
        {
            if (day < 0 || day >= rewards.Count)
            {
                return rewards[day % rewards.Count];
            }
            return rewards[day];
        }
        
        /// <summary>
        /// Get all rewards
        /// </summary>
        public List<DailyReward> GetAllRewards()
        {
            return new List<DailyReward>(rewards);
        }
        
        /// <summary>
        /// Get time until next reward (if claimed today)
        /// </summary>
        public TimeSpan GetTimeUntilNextReward()
        {
            if (!hasClaimedToday)
            {
                return TimeSpan.Zero;
            }
            
            DateTime tomorrow = DateTime.Now.Date.AddDays(1);
            return tomorrow - DateTime.Now;
        }
        
        // ═══════════════════════════════════════════
        // SAVE/LOAD
        // ═══════════════════════════════════════════
        
        private void LoadData()
        {
            currentDay = PlayerPrefs.GetInt("DailyReward_CurrentDay", 0);
            streak = PlayerPrefs.GetInt("DailyReward_Streak", 0);
            
            string dateStr = PlayerPrefs.GetString("DailyReward_LastClaim", "");
            if (!string.IsNullOrEmpty(dateStr))
            {
                DateTime.TryParse(dateStr, out lastClaimDate);
            }
            else
            {
                lastClaimDate = DateTime.MinValue;
            }
        }
        
        private void SaveData()
        {
            PlayerPrefs.SetInt("DailyReward_CurrentDay", currentDay);
            PlayerPrefs.SetInt("DailyReward_Streak", streak);
            PlayerPrefs.SetString("DailyReward_LastClaim", lastClaimDate.ToString("yyyy-MM-dd"));
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Reset daily rewards (for testing)
        /// </summary>
        [ContextMenu("Reset Daily Rewards")]
        public void ResetDailyRewards()
        {
            currentDay = 0;
            streak = 0;
            lastClaimDate = DateTime.MinValue;
            hasClaimedToday = false;
            SaveData();
            Debug.Log("[DailyRewardManager] Daily rewards reset");
        }
    }
    
    // ═══════════════════════════════════════════
    // DAILY REWARD DATA
    // ═══════════════════════════════════════════
    
    /// <summary>
    /// Types of daily rewards
    /// </summary>
    public enum DailyRewardType
    {
        Coins,
        Diamonds,
        Chest,
        ChestAndCoins,
        Ability
    }
    
    /// <summary>
    /// Daily reward configuration
    /// </summary>
    [Serializable]
    public class DailyReward
    {
        public int day;
        public DailyRewardType rewardType;
        public int amount;
        public ChestType chestType;
        public AbilityType abilityType;
        public Sprite icon;
        
        /// <summary>
        /// Get description of this reward
        /// </summary>
        public string GetDescription()
        {
            return rewardType switch
            {
                DailyRewardType.Coins => $"{amount} Coins",
                DailyRewardType.Diamonds => $"{amount} Diamonds",
                DailyRewardType.Chest => $"{chestType} Chest",
                DailyRewardType.ChestAndCoins => $"{chestType} Chest + {amount} Coins",
                DailyRewardType.Ability => $"{abilityType} x{amount}",
                _ => "Unknown Reward"
            };
        }
    }
}