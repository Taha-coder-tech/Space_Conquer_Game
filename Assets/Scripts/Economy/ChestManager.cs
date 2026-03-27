// Location: Assets/Scripts/Economy/ChestManager.cs
using UnityEngine;
using System;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Manages chest purchasing and opening
    /// </summary>
    public class ChestManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static ChestManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ CHEST CONFIGURATIONS ═══")]
        [SerializeField] private List<ChestConfig> chestConfigs;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // EVENTS
        // ═══════════════════════════════════════════
        
        public event Action<ChestType, List<CardData>> OnChestOpened;
        public event Action<ChestType> OnChestPurchased;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeChestConfigs();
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
        /// Initialize default chest configs
        /// </summary>
        private void InitializeChestConfigs()
        {
            if (chestConfigs == null || chestConfigs.Count == 0)
            {
                chestConfigs = new List<ChestConfig>
                {
                    new ChestConfig
                    {
                        chestType = ChestType.Bronze,
                        costCoins = 250,
                        costDiamonds = 0,
                        cardCount = 3,
                        guaranteedRarity = CardRarity.Common,
                        commonChance = 70f,
                        uncommonChance = 25f,
                        rareChance = 5f,
                        epicChance = 0f,
                        legendaryChance = 0f
                    },
                    new ChestConfig
                    {
                        chestType = ChestType.Silver,
                        costCoins = 0,
                        costDiamonds = 60,
                        cardCount = 4,
                        guaranteedRarity = CardRarity.Rare,
                        commonChance = 40f,
                        uncommonChance = 35f,
                        rareChance = 20f,
                        epicChance = 5f,
                        legendaryChance = 0f
                    },
                    new ChestConfig
                    {
                        chestType = ChestType.Gold,
                        costCoins = 0,
                        costDiamonds = 180,
                        cardCount = 5,
                        guaranteedRarity = CardRarity.Epic,
                        commonChance = 20f,
                        uncommonChance = 30f,
                        rareChance = 30f,
                        epicChance = 18f,
                        legendaryChance = 2f
                    },
                    new ChestConfig
                    {
                        chestType = ChestType.Legendary,
                        costCoins = 0,
                        costDiamonds = 600,
                        cardCount = 6,
                        guaranteedRarity = CardRarity.Legendary,
                        commonChance = 10f,
                        uncommonChance = 20f,
                        rareChance = 30f,
                        epicChance = 30f,
                        legendaryChance = 10f
                    }
                };
            }
        }
        
        // ═══════════════════════════════════════════
        // CHEST QUERIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get configuration for a chest type
        /// </summary>
        public ChestConfig GetChestConfig(ChestType type)
        {
            return chestConfigs.Find(c => c.chestType == type);
        }
        
        /// <summary>
        /// Get cost for a chest type
        /// </summary>
        public (int coins, int diamonds) GetChestCost(ChestType type)
        {
            ChestConfig config = GetChestConfig(type);
            if (config == null) return (0, 0);
            
            return (config.costCoins, config.costDiamonds);
        }
        
        /// <summary>
        /// Check if player can afford chest with coins
        /// </summary>
        public bool CanAffordWithCoins(ChestType type)
        {
            ChestConfig config = GetChestConfig(type);
            if (config == null || config.costCoins <= 0) return false;
            
            return CurrencyManager.Instance?.HasCoins(config.costCoins) ?? false;
        }
        
        /// <summary>
        /// Check if player can afford chest with diamonds
        /// </summary>
        public bool CanAffordWithDiamonds(ChestType type)
        {
            ChestConfig config = GetChestConfig(type);
            if (config == null || config.costDiamonds <= 0) return false;
            
            return CurrencyManager.Instance?.HasDiamonds(config.costDiamonds) ?? false;
        }
        
        // ═══════════════════════════════════════════
        // CHEST PURCHASING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Purchase chest with coins
        /// </summary>
        public bool PurchaseWithCoins(ChestType type)
        {
            ChestConfig config = GetChestConfig(type);
            if (config == null || config.costCoins <= 0)
            {
                if (showDebugInfo)
                    Debug.Log($"[ChestManager] {type} chest cannot be purchased with coins");
                return false;
            }
            
            if (!CurrencyManager.Instance.SpendCoins(config.costCoins))
            {
                if (showDebugInfo)
                    Debug.Log($"[ChestManager] Not enough coins for {type} chest");
                return false;
            }
            
            OnChestPurchased?.Invoke(type);
            OpenChest(type);
            
            return true;
        }
        
        /// <summary>
        /// Purchase chest with diamonds
        /// </summary>
        public bool PurchaseWithDiamonds(ChestType type)
        {
            ChestConfig config = GetChestConfig(type);
            if (config == null || config.costDiamonds <= 0)
            {
                if (showDebugInfo)
                    Debug.Log($"[ChestManager] {type} chest cannot be purchased with diamonds");
                return false;
            }
            
            if (!CurrencyManager.Instance.SpendDiamonds(config.costDiamonds))
            {
                if (showDebugInfo)
                    Debug.Log($"[ChestManager] Not enough diamonds for {type} chest");
                return false;
            }
            
            OnChestPurchased?.Invoke(type);
            OpenChest(type);
            
            return true;
        }
        
        // ═══════════════════════════════════════════
        // CHEST OPENING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Open a chest and generate rewards
        /// </summary>
        public List<CardData> OpenChest(ChestType type)
        {
            ChestConfig config = GetChestConfig(type);
            if (config == null)
            {
                Debug.LogError($"[ChestManager] No config found for {type} chest!");
                return new List<CardData>();
            }
            
            List<CardData> cards = GenerateChestCards(config);
            
            // Grant all rewards
            foreach (CardData card in cards)
            {
                GrantCardReward(card);
            }
            
            OnChestOpened?.Invoke(type, cards);
            
            if (showDebugInfo)
            {
                Debug.Log($"[ChestManager] Opened {type} chest with {cards.Count} cards:");
                foreach (var card in cards)
                {
                    Debug.Log($"  - {card.rarity}: {card.GetDescription()}");
                }
            }
            
            return cards;
        }
        
        /// <summary>
        /// Generate cards for a chest
        /// </summary>
        private List<CardData> GenerateChestCards(ChestConfig config)
        {
            List<CardData> cards = new List<CardData>();
            
            // First card is guaranteed rarity
            cards.Add(GenerateCard(config.guaranteedRarity, config));
            
            // Rest are random based on chances
            for (int i = 1; i < config.cardCount; i++)
            {
                CardRarity rarity = GetRandomRarity(config);
                cards.Add(GenerateCard(rarity, config));
            }
            
            return cards;
        }
        
        /// <summary>
        /// Generate a single card
        /// </summary>
        private CardData GenerateCard(CardRarity rarity, ChestConfig config)
        {
            // Use card manager's generation logic
            CardRewardConfig rewardConfig = GetRewardConfigForRarity(rarity);
            
            CardData card = new CardData
            {
                rarity = rarity,
                isRevealed = true // Chest cards are auto-revealed
            };
            
            // Determine reward type
            float roll = UnityEngine.Random.value;
            
            if (rarity >= CardRarity.Epic && roll < 0.15f)
            {
                card.rewardType = CardRewardType.Skin;
            }
            else if (rarity >= CardRarity.Rare && roll < 0.25f)
            {
                card.rewardType = CardRewardType.Ability;
                card.abilityType = (AbilityType)UnityEngine.Random.Range(0, 3);
                card.abilityAmount = rarity >= CardRarity.Epic ? 2 : 1;
            }
            else if (rewardConfig.maxDiamonds > 0 && roll < 0.5f)
            {
                card.rewardType = CardRewardType.DiamondsAndCoins;
                card.coinAmount = UnityEngine.Random.Range(rewardConfig.minCoins, rewardConfig.maxCoins + 1);
                card.diamondAmount = UnityEngine.Random.Range(rewardConfig.minDiamonds, rewardConfig.maxDiamonds + 1);
            }
            else
            {
                card.rewardType = CardRewardType.Coins;
                card.coinAmount = UnityEngine.Random.Range(rewardConfig.minCoins, rewardConfig.maxCoins + 1);
            }
            
            return card;
        }
        
        /// <summary>
        /// Get random rarity based on chest config chances
        /// </summary>
        private CardRarity GetRandomRarity(ChestConfig config)
        {
            float total = config.commonChance + config.uncommonChance + config.rareChance +
                          config.epicChance + config.legendaryChance;
            float roll = UnityEngine.Random.Range(0f, total);
            
            if (roll < config.legendaryChance)
                return CardRarity.Legendary;
            roll -= config.legendaryChance;
            
            if (roll < config.epicChance)
                return CardRarity.Epic;
            roll -= config.epicChance;
            
            if (roll < config.rareChance)
                return CardRarity.Rare;
            roll -= config.rareChance;
            
            if (roll < config.uncommonChance)
                return CardRarity.Uncommon;
            
            return CardRarity.Common;
        }
        
        /// <summary>
        /// Get reward config for a rarity
        /// </summary>
        private CardRewardConfig GetRewardConfigForRarity(CardRarity rarity)
        {
            // Default reward ranges
            return rarity switch
            {
                CardRarity.Common => new CardRewardConfig { minCoins = 20, maxCoins = 50, minDiamonds = 0, maxDiamonds = 0 },
                CardRarity.Uncommon => new CardRewardConfig { minCoins = 80, maxCoins = 150, minDiamonds = 1, maxDiamonds = 3 },
                CardRarity.Rare => new CardRewardConfig { minCoins = 200, maxCoins = 400, minDiamonds = 5, maxDiamonds = 8 },
                CardRarity.Epic => new CardRewardConfig { minCoins = 300, maxCoins = 600, minDiamonds = 15, maxDiamonds = 25 },
                CardRarity.Legendary => new CardRewardConfig { minCoins = 500, maxCoins = 1000, minDiamonds = 50, maxDiamonds = 100 },
                _ => new CardRewardConfig { minCoins = 20, maxCoins = 50, minDiamonds = 0, maxDiamonds = 0 }
            };
        }
        
        /// <summary>
        /// Grant reward from a card
        /// </summary>
        private void GrantCardReward(CardData card)
        {
            switch (card.rewardType)
            {
                case CardRewardType.Coins:
                    CurrencyManager.Instance?.AddCoins(card.coinAmount);
                    break;
                    
                case CardRewardType.Diamonds:
                    CurrencyManager.Instance?.AddDiamonds(card.diamondAmount);
                    break;
                    
                case CardRewardType.DiamondsAndCoins:
                    CurrencyManager.Instance?.AddCoins(card.coinAmount);
                    CurrencyManager.Instance?.AddDiamonds(card.diamondAmount);
                    break;
                    
                case CardRewardType.Ability:
                    AbilityManager.Instance?.AddUses(card.abilityType, card.abilityAmount);
                    break;
                    
                case CardRewardType.Skin:
                    // Grant skin
                    break;
            }
        }
    }
    
    // ═══════════════════════════════════════════
    // CHEST DATA STRUCTURES
    // ═══════════════════════════════════════════
    
    /// <summary>
    /// Configuration for a chest type
    /// </summary>
    [Serializable]
    public class ChestConfig
    {
        public ChestType chestType;
        public int costCoins;
        public int costDiamonds;
        public int cardCount;
        public CardRarity guaranteedRarity;
        
        [Header("Rarity Chances (%)")]
        public float commonChance;
        public float uncommonChance;
        public float rareChance;
        public float epicChance;
        public float legendaryChance;
        
        public Sprite chestIcon;
        public Sprite chestOpenIcon;
    }
}