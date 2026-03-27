// Location: Assets/Scripts/Economy/ShopManager.cs
using UnityEngine;
using System;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Manages the in-game shop for purchasing items
    /// </summary>
    public class ShopManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static ShopManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ SHOP ITEMS ═══")]
        [SerializeField] private List<ShopItem> coinItems;
        [SerializeField] private List<ShopItem> diamondItems;
        [SerializeField] private List<IAPItem> iapItems;
        
        [Header("═══ CURRENCY EXCHANGE ═══")]
        [SerializeField] private List<CurrencyExchange> currencyExchanges;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // EVENTS
        // ═══════════════════════════════════════════
        
        public event Action<ShopItem> OnItemPurchased;
        public event Action<IAPItem> OnIAPPurchased;
        public event Action<string> OnPurchaseFailed;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeShopItems();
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
        /// Initialize default shop items
        /// </summary>
        private void InitializeShopItems()
        {
            // Coin shop items
            if (coinItems == null || coinItems.Count == 0)
            {
                coinItems = new List<ShopItem>
                {
                    new ShopItem { itemId = "continue_level", itemType = ShopItemType.Continue, costCoins = 50 },
                    new ShopItem { itemId = "ability_single", itemType = ShopItemType.AbilitySingle, costCoins = 40 },
                    new ShopItem { itemId = "skin_common", itemType = ShopItemType.ShipSkin, costCoins = 400, rarity = CardRarity.Common },
                    new ShopItem { itemId = "skin_rare", itemType = ShopItemType.ShipSkin, costCoins = 1000, rarity = CardRarity.Rare },
                    new ShopItem { itemId = "skin_epic", itemType = ShopItemType.ShipSkin, costCoins = 2500, rarity = CardRarity.Epic },
                    new ShopItem { itemId = "planet_theme", itemType = ShopItemType.PlanetTheme, costCoins = 600 },
                    new ShopItem { itemId = "unlock_ability", itemType = ShopItemType.AbilityUnlock, costCoins = 1200 },
                    new ShopItem { itemId = "chest_bronze", itemType = ShopItemType.Chest, costCoins = 250, chestType = ChestType.Bronze }
                };
            }
            
            // Diamond shop items
            if (diamondItems == null || diamondItems.Count == 0)
            {
                diamondItems = new List<ShopItem>
                {
                    new ShopItem { itemId = "skin_common_d", itemType = ShopItemType.ShipSkin, costDiamonds = 40, rarity = CardRarity.Common },
                    new ShopItem { itemId = "skin_rare_d", itemType = ShopItemType.ShipSkin, costDiamonds = 100, rarity = CardRarity.Rare },
                    new ShopItem { itemId = "skin_epic_d", itemType = ShopItemType.ShipSkin, costDiamonds = 200, rarity = CardRarity.Epic },
                    new ShopItem { itemId = "skin_legendary_d", itemType = ShopItemType.ShipSkin, costDiamonds = 600, rarity = CardRarity.Legendary },
                    new ShopItem { itemId = "planet_theme_d", itemType = ShopItemType.PlanetTheme, costDiamonds = 60 },
                    new ShopItem { itemId = "unlock_ability_d", itemType = ShopItemType.AbilityUnlock, costDiamonds = 120 },
                    new ShopItem { itemId = "chest_silver", itemType = ShopItemType.Chest, costDiamonds = 60, chestType = ChestType.Silver },
                    new ShopItem { itemId = "chest_gold", itemType = ShopItemType.Chest, costDiamonds = 180, chestType = ChestType.Gold },
                    new ShopItem { itemId = "chest_legendary", itemType = ShopItemType.Chest, costDiamonds = 600, chestType = ChestType.Legendary }
                };
            }
            
            // Currency exchanges
            if (currencyExchanges == null || currencyExchanges.Count == 0)
            {
                currencyExchanges = new List<CurrencyExchange>
                {
                    new CurrencyExchange { diamondCost = 30, coinReward = 500 },
                    new CurrencyExchange { diamondCost = 80, coinReward = 1500 },
                    new CurrencyExchange { diamondCost = 150, coinReward = 3000 }
                };
            }
            
            // IAP items
            if (iapItems == null || iapItems.Count == 0)
            {
                iapItems = new List<IAPItem>
                {
                    new IAPItem { productId = "remove_ads", displayName = "Remove Ads", priceUSD = 2.99f, itemType = IAPItemType.RemoveAds },
                    new IAPItem { productId = "diamonds_100", displayName = "100 Diamonds", priceUSD = 0.99f, itemType = IAPItemType.Diamonds, amount = 100 },
                    new IAPItem { productId = "diamonds_300", displayName = "300 Diamonds", priceUSD = 2.49f, itemType = IAPItemType.Diamonds, amount = 300 },
                    new IAPItem { productId = "diamonds_800", displayName = "800 Diamonds", priceUSD = 4.99f, itemType = IAPItemType.Diamonds, amount = 800 },
                    new IAPItem { productId = "diamonds_2000", displayName = "2000 Diamonds", priceUSD = 9.99f, itemType = IAPItemType.Diamonds, amount = 2000 },
                    new IAPItem { productId = "starter_pack", displayName = "Starter Pack", priceUSD = 4.99f, itemType = IAPItemType.StarterPack }
                };
            }
        }
        
        // ═══════════════════════════════════════════
        // SHOP QUERIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get all coin shop items
        /// </summary>
        public List<ShopItem> GetCoinItems()
        {
            return new List<ShopItem>(coinItems);
        }
        
        /// <summary>
        /// Get all diamond shop items
        /// </summary>
        public List<ShopItem> GetDiamondItems()
        {
            return new List<ShopItem>(diamondItems);
        }
        
        /// <summary>
        /// Get all IAP items
        /// </summary>
        public List<IAPItem> GetIAPItems()
        {
            return new List<IAPItem>(iapItems);
        }
        
        /// <summary>
        /// Get currency exchange options
        /// </summary>
        public List<CurrencyExchange> GetCurrencyExchanges()
        {
            return new List<CurrencyExchange>(currencyExchanges);
        }
        
        /// <summary>
        /// Get shop item by ID
        /// </summary>
        public ShopItem GetItemById(string itemId)
        {
            ShopItem item = coinItems.Find(i => i.itemId == itemId);
            if (item == null)
            {
                item = diamondItems.Find(i => i.itemId == itemId);
            }
            return item;
        }
        
        // ═══════════════════════════════════════════
        // PURCHASING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Purchase item with coins
        /// </summary>
        public bool PurchaseWithCoins(string itemId)
        {
            ShopItem item = GetItemById(itemId);
            if (item == null)
            {
                OnPurchaseFailed?.Invoke("Item not found");
                return false;
            }
            
            if (item.costCoins <= 0)
            {
                OnPurchaseFailed?.Invoke("Item cannot be purchased with coins");
                return false;
            }
            
            if (!CurrencyManager.Instance.SpendCoins(item.costCoins))
            {
                OnPurchaseFailed?.Invoke("Not enough coins");
                return false;
            }
            
            GrantItem(item);
            OnItemPurchased?.Invoke(item);
            
            if (showDebugInfo)
                Debug.Log($"[ShopManager] Purchased {itemId} for {item.costCoins} coins");
            
            return true;
        }
        
        /// <summary>
        /// Purchase item with diamonds
        /// </summary>
        public bool PurchaseWithDiamonds(string itemId)
        {
            ShopItem item = GetItemById(itemId);
            if (item == null)
            {
                OnPurchaseFailed?.Invoke("Item not found");
                return false;
            }
            
            if (item.costDiamonds <= 0)
            {
                OnPurchaseFailed?.Invoke("Item cannot be purchased with diamonds");
                return false;
            }
            
            if (!CurrencyManager.Instance.SpendDiamonds(item.costDiamonds))
            {
                OnPurchaseFailed?.Invoke("Not enough diamonds");
                return false;
            }
            
            GrantItem(item);
            OnItemPurchased?.Invoke(item);
            
            if (showDebugInfo)
                Debug.Log($"[ShopManager] Purchased {itemId} for {item.costDiamonds} diamonds");
            
            return true;
        }
        
        /// <summary>
        /// Exchange diamonds for coins
        /// </summary>
        public bool ExchangeDiamondsForCoins(int exchangeIndex)
        {
            if (exchangeIndex < 0 || exchangeIndex >= currencyExchanges.Count)
            {
                OnPurchaseFailed?.Invoke("Invalid exchange");
                return false;
            }
            
            CurrencyExchange exchange = currencyExchanges[exchangeIndex];
            
            if (!CurrencyManager.Instance.SpendDiamonds(exchange.diamondCost))
            {
                OnPurchaseFailed?.Invoke("Not enough diamonds");
                return false;
            }
            
            CurrencyManager.Instance.AddCoins(exchange.coinReward);
            
            if (showDebugInfo)
                Debug.Log($"[ShopManager] Exchanged {exchange.diamondCost} diamonds for {exchange.coinReward} coins");
            
            return true;
        }
        
        /// <summary>
        /// Grant purchased item to player
        /// </summary>
        private void GrantItem(ShopItem item)
        {
            switch (item.itemType)
            {
                case ShopItemType.Continue:
                    // Handled by gameplay
                    break;
                    
                case ShopItemType.AbilitySingle:
                    // Grant one use of random ability
                    AbilityType ability = (AbilityType)UnityEngine.Random.Range(0, 3);
                    AbilityManager.Instance?.AddUses(ability, 1);
                    break;
                    
                case ShopItemType.AbilityUnlock:
                    // Unlock ability - would need to specify which one
                    break;
                    
                case ShopItemType.ShipSkin:
                    // Unlock skin
                    if (!string.IsNullOrEmpty(item.skinId))
                    {
                        PlayerPrefs.SetInt($"Skin_{item.skinId}_Unlocked", 1);
                        PlayerPrefs.Save();
                    }
                    break;
                    
                case ShopItemType.PlanetTheme:
                    // Unlock planet theme
                    break;
                    
                case ShopItemType.Chest:
                    ChestManager.Instance?.OpenChest(item.chestType);
                    break;
            }
        }
        
        // ═══════════════════════════════════════════
        // IAP HANDLING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Initiate IAP purchase
        /// </summary>
        public void InitiateIAP(string productId)
        {
            // In real implementation, this would use Unity IAP
            // For now, simulate success for testing
            
            if (showDebugInfo)
                Debug.Log($"[ShopManager] Initiating IAP: {productId}");
            
            #if UNITY_EDITOR
            // Simulate purchase in editor
            SimulateIAPPurchase(productId);
            #endif
        }
        
        /// <summary>
        /// Handle successful IAP purchase
        /// </summary>
        public void OnIAPSuccess(string productId)
        {
            IAPItem item = iapItems.Find(i => i.productId == productId);
            if (item == null)
            {
                Debug.LogError($"[ShopManager] Unknown IAP product: {productId}");
                return;
            }
            
            GrantIAPItem(item);
            OnIAPPurchased?.Invoke(item);
            
            if (showDebugInfo)
                Debug.Log($"[ShopManager] IAP granted: {productId}");
        }
        
        /// <summary>
        /// Grant IAP item
        /// </summary>
        private void GrantIAPItem(IAPItem item)
        {
            switch (item.itemType)
            {
                case IAPItemType.RemoveAds:
                    PlayerPrefs.SetInt("AdsRemoved", 1);
                    PlayerPrefs.Save();
                    break;
                    
                case IAPItemType.Diamonds:
                    CurrencyManager.Instance?.AddDiamonds(item.amount);
                    break;
                    
                case IAPItemType.Coins:
                    CurrencyManager.Instance?.AddCoins(item.amount);
                    break;
                    
                case IAPItemType.StarterPack:
                    // Starter pack contents
                    PlayerPrefs.SetInt("AdsRemoved", 1);
                    CurrencyManager.Instance?.AddDiamonds(500);
                    // Unlock 2 skins
                    break;
            }
        }
        
        /// <summary>
        /// Simulate IAP for editor testing
        /// </summary>
        private void SimulateIAPPurchase(string productId)
        {
            OnIAPSuccess(productId);
        }
        
        /// <summary>
        /// Check if ads are removed
        /// </summary>
        public bool AreAdsRemoved()
        {
            return PlayerPrefs.GetInt("AdsRemoved", 0) == 1;
        }
    }
    
    // ═══════════════════════════════════════════
    // SHOP DATA STRUCTURES
    // ═══════════════════════════════════════════
    
    public enum ShopItemType
    {
        Continue,
        AbilitySingle,
        AbilityUnlock,
        ShipSkin,
        PlanetTheme,
        Chest
    }
    
    public enum IAPItemType
    {
        RemoveAds,
        Diamonds,
        Coins,
        StarterPack,
        PremiumSkin
    }
    
    [Serializable]
    public class ShopItem
    {
        public string itemId;
        public string displayName;
        public ShopItemType itemType;
        public int costCoins;
        public int costDiamonds;
        public CardRarity rarity;
        public ChestType chestType;
        public AbilityType abilityType;
        public string skinId;
        public Sprite icon;
    }
    
    [Serializable]
    public class IAPItem
    {
        public string productId;
        public string displayName;
        public float priceUSD;
        public IAPItemType itemType;
        public int amount;
        public Sprite icon;
    }
    
    [Serializable]
    public class CurrencyExchange
    {
        public int diamondCost;
        public int coinReward;
    }
}