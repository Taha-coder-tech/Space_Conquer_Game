// Location: Assets/Scripts/Economy/CardManager.cs
using UnityEngine;
using System;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Manages the card reward system
    /// Players fill progress by completing levels, then pick cards for rewards
    /// </summary>
    public class CardManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static CardManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ CARD SETTINGS ═══")]
        [SerializeField] private int cardsToShow = 4;
        [SerializeField] private int freePicksPerSet = 1;
        [SerializeField] private int adPicksPerSet = 1;
        
        [Header("═══ PROGRESS SETTINGS ═══")]
        [SerializeField] private float progressFor1Star = 15f;
        [SerializeField] private float progressFor2Stars = 25f;
        [SerializeField] private float progressFor3Stars = 40f;
        [SerializeField] private float progressForBonusLevel = 50f;
        
        [Header("═══ RARITY CHANCES ═══")]
        [SerializeField] private float commonChance = 45f;
        [SerializeField] private float uncommonChance = 28f;
        [SerializeField] private float rareChance = 18f;
        [SerializeField] private float epicChance = 7f;
        [SerializeField] private float legendaryChance = 2f;
        
        [Header("═══ REWARD RANGES ═══")]
        [SerializeField] private List<CardRewardConfig> rewardConfigs;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private float currentProgress = 0f;
        private List<CardData> currentCards = new List<CardData>();
        private int picksRemaining = 0;
        private bool cardsReady = false;
        
        // ═══════════════════════════════════════════
        // EVENTS
        // ═══════════════════════════════════════════
        
        public event Action<float> OnProgressChanged;
        public event Action OnCardsReady;
        public event Action<CardData> OnCardPicked;
        public event Action OnAllCardsPicked;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public float CurrentProgress => currentProgress;
        public float ProgressPercentage => Mathf.Clamp01(currentProgress / 100f);
        public bool IsProgressFull => currentProgress >= 100f;
        public bool AreCardsReady => cardsReady;
        public int PicksRemaining => picksRemaining;
        public List<CardData> CurrentCards => currentCards;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeRewardConfigs();
                LoadData();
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
        /// Initialize default reward configs if not set
        /// </summary>
        private void InitializeRewardConfigs()
        {
            if (rewardConfigs == null || rewardConfigs.Count == 0)
            {
                rewardConfigs = new List<CardRewardConfig>
                {
                    new CardRewardConfig
                    {
                        rarity = CardRarity.Common,
                        minCoins = 20, maxCoins = 50,
                        minDiamonds = 0, maxDiamonds = 0,
                        canContainSkin = false,
                        canContainAbility = false
                    },
                    new CardRewardConfig
                    {
                        rarity = CardRarity.Uncommon,
                        minCoins = 80, maxCoins = 150,
                        minDiamonds = 1, maxDiamonds = 3,
                        canContainSkin = false,
                        canContainAbility = false
                    },
                    new CardRewardConfig
                    {
                        rarity = CardRarity.Rare,
                        minCoins = 200, maxCoins = 400,
                        minDiamonds = 5, maxDiamonds = 8,
                        canContainSkin = false,
                        canContainAbility = true
                    },
                    new CardRewardConfig
                    {
                        rarity = CardRarity.Epic,
                        minCoins = 300, maxCoins = 600,
                        minDiamonds = 15, maxDiamonds = 25,
                        canContainSkin = true,
                        canContainAbility = true
                    },
                    new CardRewardConfig
                    {
                        rarity = CardRarity.Legendary,
                        minCoins = 500, maxCoins = 1000,
                        minDiamonds = 50, maxDiamonds = 100,
                        canContainSkin = true,
                        canContainAbility = true
                    }
                };
            }
        }
        
        // ═══════════════════════════════════════════
        // PROGRESS MANAGEMENT
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Add progress to the card meter
        /// </summary>
        public void AddProgress(float amount)
        {
            if (cardsReady) return; // Don't add progress if cards are waiting
            
            float oldProgress = currentProgress;
            currentProgress = Mathf.Min(currentProgress + amount, 100f);
            
            SaveData();
            OnProgressChanged?.Invoke(currentProgress);
            
            if (showDebugInfo)
                Debug.Log($"[CardManager] Progress: {oldProgress:F1}% → {currentProgress:F1}%");
            
            // Check if progress is full
            if (currentProgress >= 100f && !cardsReady)
            {
                PrepareCards();
            }
        }
        
        /// <summary>
        /// Add progress based on level stars
        /// </summary>
        public void AddProgressForLevel(int stars, bool isBonusLevel = false)
        {
            float progress;
            
            if (isBonusLevel)
            {
                progress = progressForBonusLevel;
            }
            else
            {
                progress = stars switch
                {
                    3 => progressFor3Stars,
                    2 => progressFor2Stars,
                    _ => progressFor1Star
                };
            }
            
            AddProgress(progress);
        }
        
        /// <summary>
        /// Complete progress with ad (fills to 100%)
        /// </summary>
        public void CompleteProgressWithAd()
        {
            // This would be called after ad completion
            float remaining = 100f - currentProgress;
            AddProgress(remaining);
        }
        
        // ═══════════════════════════════════════════
        // CARD GENERATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Prepare cards for picking
        /// </summary>
        private void PrepareCards()
        {
            currentCards.Clear();
            
            for (int i = 0; i < cardsToShow; i++)
            {
                CardData card = GenerateRandomCard();
                currentCards.Add(card);
            }
            
            picksRemaining = freePicksPerSet;
            cardsReady = true;
            
            OnCardsReady?.Invoke();
            
            if (showDebugInfo)
            {
                Debug.Log($"[CardManager] {cardsToShow} cards ready!");
                foreach (var card in currentCards)
                {
                    Debug.Log($"  - {card.rarity}: {card.GetDescription()}");
                }
            }
        }
        
        /// <summary>
        /// Generate a random card with weighted rarity
        /// </summary>
        private CardData GenerateRandomCard()
        {
            CardRarity rarity = GetRandomRarity();
            CardRewardConfig config = GetConfigForRarity(rarity);
            
            CardData card = new CardData
            {
                rarity = rarity,
                isRevealed = false
            };
            
            // Determine reward type
            float roll = UnityEngine.Random.value;
            
            if (config.canContainSkin && roll < 0.1f && rarity >= CardRarity.Epic)
            {
                // Skin reward (10% chance for Epic+)
                card.rewardType = CardRewardType.Skin;
                // Skin ID would be set here
            }
            else if (config.canContainAbility && roll < 0.2f && rarity >= CardRarity.Rare)
            {
                // Ability reward (20% chance for Rare+)
                card.rewardType = CardRewardType.Ability;
                card.abilityType = (AbilityType)UnityEngine.Random.Range(0, 3);
                card.abilityAmount = rarity >= CardRarity.Epic ? 2 : 1;
            }
            else if (config.maxDiamonds > 0 && roll < 0.5f)
            {
                // Diamonds + Coins
                card.rewardType = CardRewardType.DiamondsAndCoins;
                card.coinAmount = UnityEngine.Random.Range(config.minCoins, config.maxCoins + 1);
                card.diamondAmount = UnityEngine.Random.Range(config.minDiamonds, config.maxDiamonds + 1);
            }
            else
            {
                // Coins only
                card.rewardType = CardRewardType.Coins;
                card.coinAmount = UnityEngine.Random.Range(config.minCoins, config.maxCoins + 1);
            }
            
            return card;
        }
        
        /// <summary>
        /// Get random rarity based on weights
        /// </summary>
        private CardRarity GetRandomRarity()
        {
            float total = commonChance + uncommonChance + rareChance + epicChance + legendaryChance;
            float roll = UnityEngine.Random.Range(0f, total);
            
            if (roll < legendaryChance)
                return CardRarity.Legendary;
            roll -= legendaryChance;
            
            if (roll < epicChance)
                return CardRarity.Epic;
            roll -= epicChance;
            
            if (roll < rareChance)
                return CardRarity.Rare;
            roll -= rareChance;
            
            if (roll < uncommonChance)
                return CardRarity.Uncommon;
            
            return CardRarity.Common;
        }
        
        /// <summary>
        /// Get reward config for a rarity
        /// </summary>
        private CardRewardConfig GetConfigForRarity(CardRarity rarity)
        {
            CardRewardConfig config = rewardConfigs.Find(c => c.rarity == rarity);
            return config ?? rewardConfigs[0];
        }
        
        // ═══════════════════════════════════════════
        // CARD PICKING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Pick a card (free pick)
        /// </summary>
        public CardData PickCard(int cardIndex)
        {
            if (!cardsReady)
            {
                if (showDebugInfo)
                    Debug.Log("[CardManager] Cards not ready!");
                return null;
            }
            
            if (picksRemaining <= 0)
            {
                if (showDebugInfo)
                    Debug.Log("[CardManager] No picks remaining!");
                return null;
            }
            
            if (cardIndex < 0 || cardIndex >= currentCards.Count)
            {
                if (showDebugInfo)
                    Debug.Log("[CardManager] Invalid card index!");
                return null;
            }
            
            CardData card = currentCards[cardIndex];
            
            if (card.isRevealed)
            {
                if (showDebugInfo)
                    Debug.Log("[CardManager] Card already revealed!");
                return null;
            }
            
            // Reveal and grant reward
            card.isRevealed = true;
            currentCards[cardIndex] = card;
            picksRemaining--;
            
            GrantCardReward(card);
            OnCardPicked?.Invoke(card);
            
            if (showDebugInfo)
                Debug.Log($"[CardManager] Picked card: {card.GetDescription()}");
            
            // Check if all picks used
            if (picksRemaining <= 0)
            {
                CheckAllPicksUsed();
            }
            
            return card;
        }
        
        /// <summary>
        /// Pick additional card with ad
        /// </summary>
        public CardData PickCardWithAd(int cardIndex)
        {
            if (!cardsReady) return null;
            
            // This would be called after ad completion
            // Temporarily add a pick
            picksRemaining++;
            return PickCard(cardIndex);
        }
        
        /// <summary>
        /// Grant the reward from a card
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
                    // Grant skin through SpaceshipSpawner or separate skin manager
                    break;
            }
        }
        
        /// <summary>
        /// Check if all picks are used and reset
        /// </summary>
        private void CheckAllPicksUsed()
        {
            // Could offer ad for extra pick here
            // For now, just allow closing
        }
        
        /// <summary>
        /// Close card selection and reset progress
        /// </summary>
        public void CloseCardSelection()
        {
            currentProgress = 0f;
            currentCards.Clear();
            picksRemaining = 0;
            cardsReady = false;
            
            SaveData();
            OnAllCardsPicked?.Invoke();
            
            if (showDebugInfo)
                Debug.Log("[CardManager] Card selection closed, progress reset");
        }
        
        // ═══════════════════════════════════════════
        // SAVE/LOAD
        // ═══════════════════════════════════════════
        
        private void LoadData()
        {
            currentProgress = PlayerPrefs.GetFloat("Card_Progress", 0f);
            cardsReady = PlayerPrefs.GetInt("Card_Ready", 0) == 1;
            picksRemaining = PlayerPrefs.GetInt("Card_Picks", 0);
            
            // Load saved cards if ready
            if (cardsReady)
            {
                int cardCount = PlayerPrefs.GetInt("Card_Count", 0);
                currentCards.Clear();
                
                for (int i = 0; i < cardCount; i++)
                {
                    string json = PlayerPrefs.GetString($"Card_{i}", "");
                    if (!string.IsNullOrEmpty(json))
                    {
                        CardData card = JsonUtility.FromJson<CardData>(json);
                        currentCards.Add(card);
                    }
                }
            }
        }
        
        private void SaveData()
        {
            PlayerPrefs.SetFloat("Card_Progress", currentProgress);
            PlayerPrefs.SetInt("Card_Ready", cardsReady ? 1 : 0);
            PlayerPrefs.SetInt("Card_Picks", picksRemaining);
            
            // Save cards
            PlayerPrefs.SetInt("Card_Count", currentCards.Count);
            for (int i = 0; i < currentCards.Count; i++)
            {
                string json = JsonUtility.ToJson(currentCards[i]);
                PlayerPrefs.SetString($"Card_{i}", json);
            }
            
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Reset card progress (for testing)
        /// </summary>
        [ContextMenu("Reset Card Progress")]
        public void ResetCardProgress()
        {
            currentProgress = 0f;
            currentCards.Clear();
            picksRemaining = 0;
            cardsReady = false;
            SaveData();
            Debug.Log("[CardManager] Card progress reset");
        }
        
        /// <summary>
        /// Fill progress (for testing)
        /// </summary>
        [ContextMenu("Fill Card Progress")]
        public void FillCardProgress()
        {
            AddProgress(100f);
        }
    }
    
    // ═══════════════════════════════════════════
    // CARD DATA STRUCTURES
    // ═══════════════════════════════════════════
    
    /// <summary>
    /// Types of card rewards
    /// </summary>
    public enum CardRewardType
    {
        Coins,
        Diamonds,
        DiamondsAndCoins,
        Ability,
        Skin
    }
    
    /// <summary>
    /// Data for a single card
    /// </summary>
    [Serializable]
    public class CardData
    {
        public CardRarity rarity;
        public CardRewardType rewardType;
        public int coinAmount;
        public int diamondAmount;
        public AbilityType abilityType;
        public int abilityAmount;
        public string skinId;
        public bool isRevealed;
        
        /// <summary>
        /// Get description of this card
        /// </summary>
        public string GetDescription()
        {
            return rewardType switch
            {
                CardRewardType.Coins => $"{coinAmount} Coins",
                CardRewardType.Diamonds => $"{diamondAmount} Diamonds",
                CardRewardType.DiamondsAndCoins => $"{coinAmount} Coins + {diamondAmount} Diamonds",
                CardRewardType.Ability => $"{abilityType} x{abilityAmount}",
                CardRewardType.Skin => "Ship Skin",
                _ => "Unknown"
            };
        }
        
        /// <summary>
        /// Get color for this card's rarity
        /// </summary>
        public Color GetRarityColor()
        {
            return rarity switch
            {
                CardRarity.Common => new Color(0.7f, 0.7f, 0.7f),
                CardRarity.Uncommon => new Color(0.2f, 0.8f, 0.2f),
                CardRarity.Rare => new Color(0.2f, 0.4f, 1f),
                CardRarity.Epic => new Color(0.6f, 0.2f, 0.8f),
                CardRarity.Legendary => new Color(1f, 0.8f, 0f),
                _ => Color.white
            };
        }
    }
    
    /// <summary>
    /// Configuration for card rewards by rarity
    /// </summary>
    [Serializable]
    public class CardRewardConfig
    {
        public CardRarity rarity;
        public int minCoins;
        public int maxCoins;
        public int minDiamonds;
        public int maxDiamonds;
        public bool canContainSkin;
        public bool canContainAbility;
    }
}