// Location: Assets/Scripts/Economy/UpgradeManager.cs
using UnityEngine;
using System;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Manages player upgrades for ship speed, starting ships, and production
    /// </summary>
    public class UpgradeManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static UpgradeManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ UPGRADE SETTINGS ═══")]
        [SerializeField] private List<UpgradeData> upgradeConfigs;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private Dictionary<UpgradeType, int> upgradeLevels = new Dictionary<UpgradeType, int>();
        
        // ═══════════════════════════════════════════
        // EVENTS
        // ═══════════════════════════════════════════
        
        public event Action<UpgradeType, int> OnUpgradePurchased;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeUpgrades();
                LoadUpgrades();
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
        /// Initialize upgrade configs if not set
        /// </summary>
        private void InitializeUpgrades()
        {
            if (upgradeConfigs == null || upgradeConfigs.Count == 0)
            {
                upgradeConfigs = new List<UpgradeData>
                {
                    new UpgradeData
                    {
                        upgradeType = UpgradeType.ShipSpeed,
                        upgradeName = "Ship Speed",
                        description = "Increase spaceship travel speed",
                        maxLevel = 20,
                        baseCost = 100,
                        costMultiplier = 1.5f,
                        valuePerLevel = 0.05f, // 5% per level
                        icon = null
                    },
                    new UpgradeData
                    {
                        upgradeType = UpgradeType.StartingShips,
                        upgradeName = "Starting Fleet",
                        description = "Start each level with more ships",
                        maxLevel = 20,
                        baseCost = 80,
                        costMultiplier = 1.4f,
                        valuePerLevel = 2f, // +2 ships per level
                        icon = null
                    },
                    new UpgradeData
                    {
                        upgradeType = UpgradeType.ProductionSpeed,
                        upgradeName = "Production Speed",
                        description = "Planets produce ships faster",
                        maxLevel = 20,
                        baseCost = 120,
                        costMultiplier = 1.6f,
                        valuePerLevel = 0.05f, // 5% per level
                        icon = null
                    }
                };
            }
            
            // Initialize levels dictionary
            foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
            {
                if (!upgradeLevels.ContainsKey(type))
                {
                    upgradeLevels[type] = 0;
                }
            }
        }
        
        // ═══════════════════════════════════════════
        // UPGRADE QUERIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get current level of an upgrade
        /// </summary>
        public int GetUpgradeLevel(UpgradeType type)
        {
            return upgradeLevels.TryGetValue(type, out int level) ? level : 0;
        }
        
        /// <summary>
        /// Get upgrade config data
        /// </summary>
        public UpgradeData GetUpgradeData(UpgradeType type)
        {
            return upgradeConfigs.Find(u => u.upgradeType == type);
        }
        
        /// <summary>
        /// Get cost for next level of upgrade
        /// </summary>
        public int GetUpgradeCost(UpgradeType type)
        {
            UpgradeData data = GetUpgradeData(type);
            if (data == null) return int.MaxValue;
            
            int currentLevel = GetUpgradeLevel(type);
            if (currentLevel >= data.maxLevel) return int.MaxValue;
            
            return Mathf.RoundToInt(data.baseCost * Mathf.Pow(data.costMultiplier, currentLevel));
        }
        
        /// <summary>
        /// Check if upgrade is at max level
        /// </summary>
        public bool IsMaxLevel(UpgradeType type)
        {
            UpgradeData data = GetUpgradeData(type);
            if (data == null) return true;
            
            return GetUpgradeLevel(type) >= data.maxLevel;
        }
        
        /// <summary>
        /// Check if player can afford upgrade
        /// </summary>
        public bool CanAffordUpgrade(UpgradeType type)
        {
            int cost = GetUpgradeCost(type);
            return CurrencyManager.Instance?.HasCoins(cost) ?? false;
        }
        
        // ═══════════════════════════════════════════
        // UPGRADE VALUES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get current speed bonus (as multiplier, e.g., 0.25 = 25% faster)
        /// </summary>
        public float GetSpeedBonus()
        {
            UpgradeData data = GetUpgradeData(UpgradeType.ShipSpeed);
            if (data == null) return 0f;
            
            return GetUpgradeLevel(UpgradeType.ShipSpeed) * data.valuePerLevel;
        }
        
        /// <summary>
        /// Get current starting ships bonus
        /// </summary>
        public int GetStartingShipsBonus()
        {
            UpgradeData data = GetUpgradeData(UpgradeType.StartingShips);
            if (data == null) return 0;
            
            return Mathf.RoundToInt(GetUpgradeLevel(UpgradeType.StartingShips) * data.valuePerLevel);
        }
        
        /// <summary>
        /// Get current production bonus (as multiplier, e.g., 0.25 = 25% faster)
        /// </summary>
        public float GetProductionBonus()
        {
            UpgradeData data = GetUpgradeData(UpgradeType.ProductionSpeed);
            if (data == null) return 0f;
            
            return GetUpgradeLevel(UpgradeType.ProductionSpeed) * data.valuePerLevel;
        }
        
        /// <summary>
        /// Get formatted current value string for display
        /// </summary>
        public string GetCurrentValueString(UpgradeType type)
        {
            int level = GetUpgradeLevel(type);
            UpgradeData data = GetUpgradeData(type);
            if (data == null) return "N/A";
            
            float value = level * data.valuePerLevel;
            
            return type switch
            {
                UpgradeType.ShipSpeed => $"+{(value * 100):F0}% Speed",
                UpgradeType.StartingShips => $"+{value:F0} Ships",
                UpgradeType.ProductionSpeed => $"+{(value * 100):F0}% Production",
                _ => $"+{value:F1}"
            };
        }
        
        /// <summary>
        /// Get formatted next value string for display
        /// </summary>
        public string GetNextValueString(UpgradeType type)
        {
            int level = GetUpgradeLevel(type);
            UpgradeData data = GetUpgradeData(type);
            if (data == null) return "N/A";
            
            if (level >= data.maxLevel) return "MAX";
            
            float nextValue = (level + 1) * data.valuePerLevel;
            
            return type switch
            {
                UpgradeType.ShipSpeed => $"+{(nextValue * 100):F0}% Speed",
                UpgradeType.StartingShips => $"+{nextValue:F0} Ships",
                UpgradeType.ProductionSpeed => $"+{(nextValue * 100):F0}% Production",
                _ => $"+{nextValue:F1}"
            };
        }
        
        // ═══════════════════════════════════════════
        // PURCHASING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Purchase an upgrade
        /// </summary>
        public bool PurchaseUpgrade(UpgradeType type)
        {
            if (IsMaxLevel(type))
            {
                if (showDebugInfo)
                    Debug.Log($"[UpgradeManager] {type} is already at max level!");
                return false;
            }
            
            int cost = GetUpgradeCost(type);
            
            if (!CurrencyManager.Instance.SpendCoins(cost))
            {
                if (showDebugInfo)
                    Debug.Log($"[UpgradeManager] Not enough coins for {type}! Need {cost}");
                return false;
            }
            
            // Increase level
            upgradeLevels[type]++;
            SaveUpgrades();
            
            // Trigger event
            OnUpgradePurchased?.Invoke(type, upgradeLevels[type]);
            
            if (showDebugInfo)
                Debug.Log($"[UpgradeManager] Upgraded {type} to level {upgradeLevels[type]}");
            
            return true;
        }
        
        // ═══════════════════════════════════════════
        // SAVE/LOAD
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Load upgrade levels from PlayerPrefs
        /// </summary>
        private void LoadUpgrades()
        {
            foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
            {
                string key = $"Upgrade_{type}";
                upgradeLevels[type] = PlayerPrefs.GetInt(key, 0);
            }
            
            if (showDebugInfo)
                Debug.Log("[UpgradeManager] Upgrades loaded");
        }
        
        /// <summary>
        /// Save upgrade levels to PlayerPrefs
        /// </summary>
        private void SaveUpgrades()
        {
            foreach (var kvp in upgradeLevels)
            {
                string key = $"Upgrade_{kvp.Key}";
                PlayerPrefs.SetInt(key, kvp.Value);
            }
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Reset all upgrades (for testing)
        /// </summary>
        [ContextMenu("Reset Upgrades")]
        public void ResetUpgrades()
        {
            foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
            {
                upgradeLevels[type] = 0;
            }
            SaveUpgrades();
            Debug.Log("[UpgradeManager] All upgrades reset");
        }
    }
    
    // ═══════════════════════════════════════════
    // UPGRADE TYPES
    // ═══════════════════════════════════════════
    
    /// <summary>
    /// Types of upgrades available
    /// </summary>
    public enum UpgradeType
    {
        ShipSpeed,
        StartingShips,
        ProductionSpeed
    }
    
    /// <summary>
    /// Configuration data for an upgrade
    /// </summary>
    [Serializable]
    public class UpgradeData
    {
        public UpgradeType upgradeType;
        public string upgradeName;
        [TextArea(1, 2)]
        public string description;
        public int maxLevel;
        public int baseCost;
        public float costMultiplier;
        public float valuePerLevel;
        public Sprite icon;
    }
}