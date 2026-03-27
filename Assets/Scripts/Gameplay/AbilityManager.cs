// Location: Assets/Scripts/Gameplay/AbilityManager.cs
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Manages special abilities (Freeze, Speed Boost, Shield)
    /// Handles activation, duration, and cooldowns
    /// </summary>
    public class AbilityManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static AbilityManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ ABILITY CONFIGS ═══")]
        [SerializeField] private List<AbilityData> abilityConfigs;
        
        [Header("═══ COSTS ═══")]
        [SerializeField] private int coinCostPerUse = 1000;
        [SerializeField] private int diamondCostPerUse = 100;
        
        [Header("═══ VISUAL EFFECTS ═══")]
        [SerializeField] private GameObject freezeEffectPrefab;
        [SerializeField] private GameObject speedBoostEffectPrefab;
        [SerializeField] private GameObject shieldEffectPrefab;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private Dictionary<AbilityType, bool> activeAbilities = new Dictionary<AbilityType, bool>();
        private Dictionary<AbilityType, float> abilityCooldowns = new Dictionary<AbilityType, float>();
        private Dictionary<AbilityType, int> abilityUses = new Dictionary<AbilityType, int>();
        private Dictionary<AbilityType, bool> abilityUnlocked = new Dictionary<AbilityType, bool>();
        
        // Active coroutines
        private Dictionary<AbilityType, Coroutine> activeCoroutines = new Dictionary<AbilityType, Coroutine>();
        
        // Active effects
        private List<GameObject> activeEffects = new List<GameObject>();
        
        // ═══════════════════════════════════════════
        // EVENTS
        // ═══════════════════════════════════════════
        
        public event Action<AbilityType> OnAbilityActivated;
        public event Action<AbilityType> OnAbilityEnded;
        public event Action<AbilityType, int> OnAbilityUsesChanged;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeAbilities();
                LoadAbilityData();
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
        
        private void Update()
        {
            UpdateCooldowns();
        }
        
        // ═══════════════════════════════════════════
        // INITIALIZATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Initialize ability configs
        /// </summary>
        private void InitializeAbilities()
        {
            if (abilityConfigs == null || abilityConfigs.Count == 0)
            {
                abilityConfigs = new List<AbilityData>
                {
                    new AbilityData
                    {
                        abilityType = AbilityType.Freeze,
                        abilityName = "Freeze",
                        description = "Stop all enemy ships for 5 seconds",
                        duration = 5f,
                        cooldown = 30f,
                        unlockCostCoins = 1200,
                        unlockCostDiamonds = 120
                    },
                    new AbilityData
                    {
                        abilityType = AbilityType.SpeedBoost,
                        abilityName = "Speed Boost",
                        description = "Double your ship speed for 10 seconds",
                        duration = 10f,
                        cooldown = 45f,
                        unlockCostCoins = 1200,
                        unlockCostDiamonds = 120
                    },
                    new AbilityData
                    {
                        abilityType = AbilityType.Shield,
                        abilityName = "Shield",
                        description = "Protect your planets for 8 seconds",
                        duration = 8f,
                        cooldown = 60f,
                        unlockCostCoins = 1200,
                        unlockCostDiamonds = 120
                    }
                };
            }
            
            // Initialize dictionaries
            foreach (AbilityType type in Enum.GetValues(typeof(AbilityType)))
            {
                activeAbilities[type] = false;
                abilityCooldowns[type] = 0f;
                abilityUses[type] = 0;
                abilityUnlocked[type] = false;
            }
        }
        
        // ═══════════════════════════════════════════
        // ABILITY QUERIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get ability config data
        /// </summary>
        public AbilityData GetAbilityData(AbilityType type)
        {
            return abilityConfigs.Find(a => a.abilityType == type);
        }
        
        /// <summary>
        /// Check if ability is currently active
        /// </summary>
        public bool IsAbilityActive(AbilityType type)
        {
            return activeAbilities.TryGetValue(type, out bool active) && active;
        }
        
        /// <summary>
        /// Check if ability is on cooldown
        /// </summary>
        public bool IsOnCooldown(AbilityType type)
        {
            return abilityCooldowns.TryGetValue(type, out float cd) && cd > 0f;
        }
        
        /// <summary>
        /// Get remaining cooldown time
        /// </summary>
        public float GetCooldownRemaining(AbilityType type)
        {
            return abilityCooldowns.TryGetValue(type, out float cd) ? cd : 0f;
        }
        
        /// <summary>
        /// Get number of uses remaining
        /// </summary>
        public int GetUsesRemaining(AbilityType type)
        {
            return abilityUses.TryGetValue(type, out int uses) ? uses : 0;
        }
        
        /// <summary>
        /// Check if ability is unlocked
        /// </summary>
        public bool IsUnlocked(AbilityType type)
        {
            return abilityUnlocked.TryGetValue(type, out bool unlocked) && unlocked;
        }
        
        /// <summary>
        /// Check if ability can be used
        /// </summary>
        public bool CanUseAbility(AbilityType type)
        {
            if (!IsUnlocked(type)) return false;
            if (IsAbilityActive(type)) return false;
            if (IsOnCooldown(type)) return false;
            if (GetUsesRemaining(type) <= 0) return false;
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return false;
            
            return true;
        }
        
        // ═══════════════════════════════════════════
        // ABILITY ACTIVATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Activate an ability
        /// </summary>
        public bool ActivateAbility(AbilityType type)
        {
            if (!CanUseAbility(type))
            {
                if (showDebugInfo)
                    Debug.Log($"[AbilityManager] Cannot use {type}");
                return false;
            }
            
            // Get ability data
            AbilityData data = GetAbilityData(type);
            if (data == null) return false;
            
            // Consume use
            abilityUses[type]--;
            SaveAbilityData();
            OnAbilityUsesChanged?.Invoke(type, abilityUses[type]);
            
            // Activate ability
            activeAbilities[type] = true;
            
            // Start ability coroutine
            if (activeCoroutines.ContainsKey(type) && activeCoroutines[type] != null)
            {
                StopCoroutine(activeCoroutines[type]);
            }
            activeCoroutines[type] = StartCoroutine(AbilityDurationCoroutine(type, data.duration, data.cooldown));
            
            // Apply ability effect
            ApplyAbilityEffect(type);
            
            // Trigger events
            OnAbilityActivated?.Invoke(type);
            GameEvents.TriggerAbilityActivated(type);
            
            if (showDebugInfo)
                Debug.Log($"[AbilityManager] {type} activated! Uses remaining: {abilityUses[type]}");
            
            return true;
        }
        
        /// <summary>
        /// Coroutine to handle ability duration and cooldown
        /// </summary>
        private IEnumerator AbilityDurationCoroutine(AbilityType type, float duration, float cooldown)
        {
            // Wait for duration
            yield return new WaitForSeconds(duration);
            
            // End ability
            activeAbilities[type] = false;
            RemoveAbilityEffect(type);
            
            // Trigger events
            OnAbilityEnded?.Invoke(type);
            GameEvents.TriggerAbilityEnded(type);
            
            // Start cooldown
            abilityCooldowns[type] = cooldown;
            
            if (showDebugInfo)
                Debug.Log($"[AbilityManager] {type} ended. Cooldown: {cooldown}s");
        }
        
        /// <summary>
        /// Update cooldowns each frame
        /// </summary>
        private void UpdateCooldowns()
        {
            List<AbilityType> types = new List<AbilityType>(abilityCooldowns.Keys);
            
            foreach (AbilityType type in types)
            {
                if (abilityCooldowns[type] > 0)
                {
                    abilityCooldowns[type] -= Time.deltaTime;
                    if (abilityCooldowns[type] < 0)
                    {
                        abilityCooldowns[type] = 0;
                    }
                }
            }
        }
        
        // ═══════════════════════════════════════════
        // ABILITY EFFECTS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Apply the ability effect to the game
        /// </summary>
        private void ApplyAbilityEffect(AbilityType type)
        {
            switch (type)
            {
                case AbilityType.Freeze:
                    ApplyFreezeEffect();
                    break;
                    
                case AbilityType.SpeedBoost:
                    ApplySpeedBoostEffect();
                    break;
                    
                case AbilityType.Shield:
                    ApplyShieldEffect();
                    break;
            }
        }
        
        /// <summary>
        /// Remove the ability effect from the game
        /// </summary>
        private void RemoveAbilityEffect(AbilityType type)
        {
            switch (type)
            {
                case AbilityType.Freeze:
                    RemoveFreezeEffect();
                    break;
                    
                case AbilityType.SpeedBoost:
                    RemoveSpeedBoostEffect();
                    break;
                    
                case AbilityType.Shield:
                    RemoveShieldEffect();
                    break;
            }
            
            // Clear visual effects
            ClearActiveEffects();
        }
        
        /// <summary>
        /// Apply freeze effect - stop all enemy ships
        /// </summary>
        private void ApplyFreezeEffect()
        {
            List<Spaceship> allShips = GameManager.Instance?.ActiveSpaceships;
            if (allShips == null) return;
            
            foreach (Spaceship ship in allShips)
            {
                if (ship.IsEnemyOwned)
                {
                    ship.Freeze();
                    
                    // Spawn freeze visual
                    if (freezeEffectPrefab != null)
                    {
                        GameObject effect = Instantiate(freezeEffectPrefab, ship.transform.position, Quaternion.identity);
                        effect.transform.SetParent(ship.transform);
                        activeEffects.Add(effect);
                    }
                }
            }
        }
        
        /// <summary>
        /// Remove freeze effect
        /// </summary>
        private void RemoveFreezeEffect()
        {
            List<Spaceship> allShips = GameManager.Instance?.ActiveSpaceships;
            if (allShips == null) return;
            
            foreach (Spaceship ship in allShips)
            {
                if (ship.IsEnemyOwned)
                {
                    ship.Unfreeze();
                }
            }
        }
        
        /// <summary>
        /// Apply speed boost effect
        /// </summary>
        private void ApplySpeedBoostEffect()
        {
            // Speed boost is applied in Spaceship.Initialize when checking IsAbilityActive
            // Here we just show visual effects
            
            List<Planet> playerPlanets = GameManager.Instance?.GetPlanetsByOwner(OwnerType.Player);
            if (playerPlanets == null) return;
            
            foreach (Planet planet in playerPlanets)
            {
                if (speedBoostEffectPrefab != null)
                {
                    GameObject effect = Instantiate(speedBoostEffectPrefab, planet.transform.position, Quaternion.identity);
                    effect.transform.SetParent(planet.transform);
                    activeEffects.Add(effect);
                }
            }
        }
        
        /// <summary>
        /// Remove speed boost effect
        /// </summary>
        private void RemoveSpeedBoostEffect()
        {
            // Speed is calculated in real-time, no need to modify ships
        }
        
        /// <summary>
        /// Apply shield effect - protect player planets
        /// </summary>
        private void ApplyShieldEffect()
        {
            List<Planet> playerPlanets = GameManager.Instance?.GetPlanetsByOwner(OwnerType.Player);
            if (playerPlanets == null) return;
            
            foreach (Planet planet in playerPlanets)
            {
                planet.SetShielded(true);
                
                if (shieldEffectPrefab != null)
                {
                    GameObject effect = Instantiate(shieldEffectPrefab, planet.transform.position, Quaternion.identity);
                    effect.transform.SetParent(planet.transform);
                    activeEffects.Add(effect);
                }
            }
        }
        
        /// <summary>
        /// Remove shield effect
        /// </summary>
        private void RemoveShieldEffect()
        {
            List<Planet> playerPlanets = GameManager.Instance?.GetPlanetsByOwner(OwnerType.Player);
            if (playerPlanets == null) return;
            
            foreach (Planet planet in playerPlanets)
            {
                planet.SetShielded(false);
            }
        }
        
        /// <summary>
        /// Clear all active visual effects
        /// </summary>
        private void ClearActiveEffects()
        {
            foreach (GameObject effect in activeEffects)
            {
                if (effect != null)
                {
                    Destroy(effect);
                }
            }
            activeEffects.Clear();
        }
        
        // ═══════════════════════════════════════════
        // PURCHASING & UNLOCKING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Unlock an ability with coins
        /// </summary>
        public bool UnlockWithCoins(AbilityType type)
        {
            if (IsUnlocked(type)) return false;
            
            AbilityData data = GetAbilityData(type);
            if (data == null) return false;
            
            if (!CurrencyManager.Instance.SpendCoins(data.unlockCostCoins))
            {
                return false;
            }
            
            abilityUnlocked[type] = true;
            abilityUses[type] = 3; // Start with 3 uses
            SaveAbilityData();
            
            if (showDebugInfo)
                Debug.Log($"[AbilityManager] {type} unlocked with coins!");
            
            return true;
        }
        
        /// <summary>
        /// Unlock an ability with diamonds
        /// </summary>
        public bool UnlockWithDiamonds(AbilityType type)
        {
            if (IsUnlocked(type)) return false;
            
            AbilityData data = GetAbilityData(type);
            if (data == null) return false;
            
            if (!CurrencyManager.Instance.SpendDiamonds(data.unlockCostDiamonds))
            {
                return false;
            }
            
            abilityUnlocked[type] = true;
            abilityUses[type] = 3;
            SaveAbilityData();
            
            if (showDebugInfo)
                Debug.Log($"[AbilityManager] {type} unlocked with diamonds!");
            
            return true;
        }
        
        /// <summary>
        /// Buy ability uses with coins
        /// </summary>
        public bool BuyUsesWithCoins(AbilityType type, int amount = 1)
        {
            if (!IsUnlocked(type)) return false;
            
            int totalCost = coinCostPerUse * amount;
            if (!CurrencyManager.Instance.SpendCoins(totalCost))
            {
                return false;
            }
            
            abilityUses[type] += amount;
            SaveAbilityData();
            OnAbilityUsesChanged?.Invoke(type, abilityUses[type]);
            
            return true;
        }
        
        /// <summary>
        /// Buy ability uses with diamonds
        /// </summary>
        public bool BuyUsesWithDiamonds(AbilityType type, int amount = 1)
        {
            if (!IsUnlocked(type)) return false;
            
            int totalCost = diamondCostPerUse * amount;
            if (!CurrencyManager.Instance.SpendDiamonds(totalCost))
            {
                return false;
            }
            
            abilityUses[type] += amount;
            SaveAbilityData();
            OnAbilityUsesChanged?.Invoke(type, abilityUses[type]);
            
            return true;
        }
        
        /// <summary>
        /// Add uses (from rewards, ads, etc.)
        /// </summary>
        public void AddUses(AbilityType type, int amount)
        {
            if (!IsUnlocked(type))
            {
                // Auto-unlock if adding uses
                abilityUnlocked[type] = true;
            }
            
            abilityUses[type] += amount;
            SaveAbilityData();
            OnAbilityUsesChanged?.Invoke(type, abilityUses[type]);
        }
        
        // ═══════════════════════════════════════════
        // SAVE/LOAD
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Load ability data from PlayerPrefs
        /// </summary>
        private void LoadAbilityData()
        {
            foreach (AbilityType type in Enum.GetValues(typeof(AbilityType)))
            {
                abilityUnlocked[type] = PlayerPrefs.GetInt($"Ability_{type}_Unlocked", 0) == 1;
                abilityUses[type] = PlayerPrefs.GetInt($"Ability_{type}_Uses", 0);
            }
            
            if (showDebugInfo)
                Debug.Log("[AbilityManager] Ability data loaded");
        }
        
        /// <summary>
        /// Save ability data to PlayerPrefs
        /// </summary>
        private void SaveAbilityData()
        {
            foreach (AbilityType type in Enum.GetValues(typeof(AbilityType)))
            {
                PlayerPrefs.SetInt($"Ability_{type}_Unlocked", abilityUnlocked[type] ? 1 : 0);
                PlayerPrefs.SetInt($"Ability_{type}_Uses", abilityUses[type]);
            }
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Reset all abilities when level ends
        /// </summary>
        public void ResetForNewLevel()
        {
            // Stop all active abilities
            foreach (AbilityType type in Enum.GetValues(typeof(AbilityType)))
            {
                if (activeAbilities.ContainsKey(type))
                {
                    activeAbilities[type] = false;
                }
                
                if (abilityCooldowns.ContainsKey(type))
                {
                    abilityCooldowns[type] = 0f;
                }
                
                if (activeCoroutines.ContainsKey(type) && activeCoroutines[type] != null)
                {
                    StopCoroutine(activeCoroutines[type]);
                    activeCoroutines[type] = null;
                }
            }
            
            ClearActiveEffects();
        }
    }
    
    // ═══════════════════════════════════════════
    // ABILITY DATA
    // ═══════════════════════════════════════════
    
    /// <summary>
    /// Configuration data for an ability
    /// </summary>
    [Serializable]
    public class AbilityData
    {
        public AbilityType abilityType;
        public string abilityName;
        [TextArea(1, 2)]
        public string description;
        public float duration;
        public float cooldown;
        public int unlockCostCoins;
        public int unlockCostDiamonds;
        public Sprite icon;
    }
}