// Location: Assets/Scripts/UI/ShopUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Shop interface for purchasing items
    /// </summary>
    public class ShopUI : UIScreen
    {
        [Header("═══ TABS ═══")]
        [SerializeField] private Button coinsTabButton;
        [SerializeField] private Button diamondsTabButton;
        [SerializeField] private Button iapTabButton;
        [SerializeField] private Button chestsTabButton;
        
        [Header("═══ TAB PANELS ═══")]
        [SerializeField] private GameObject coinsPanel;
        [SerializeField] private GameObject diamondsPanel;
        [SerializeField] private GameObject iapPanel;
        [SerializeField] private GameObject chestsPanel;
        
        [Header("═══ CURRENCY DISPLAY ═══")]
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private TextMeshProUGUI diamondsText;
        
        [Header("═══ ITEM CONTAINERS ═══")]
        [SerializeField] private Transform coinsItemContainer;
        [SerializeField] private Transform diamondsItemContainer;
        [SerializeField] private Transform iapItemContainer;
        [SerializeField] private Transform chestsContainer;
        
        [Header("═══ PREFABS ═══")]
        [SerializeField] private GameObject shopItemPrefab;
        [SerializeField] private GameObject chestItemPrefab;
        [SerializeField] private GameObject iapItemPrefab;
        
        [Header("═══ BUTTONS ═══")]
        [SerializeField] private Button closeButton;
        
        private ShopTab currentTab = ShopTab.Coins;
        
        protected override void Awake()
        {
            base.Awake();
            
            // Setup tab buttons
            coinsTabButton?.onClick.AddListener(() => ShowTab(ShopTab.Coins));
            diamondsTabButton?.onClick.AddListener(() => ShowTab(ShopTab.Diamonds));
            iapTabButton?.onClick.AddListener(() => ShowTab(ShopTab.IAP));
            chestsTabButton?.onClick.AddListener(() => ShowTab(ShopTab.Chests));
            
            closeButton?.onClick.AddListener(OnCloseClicked);
        }
        
        protected override void OnShown()
        {
            base.OnShown();
            
            // Subscribe to currency changes
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.OnCoinsChanged += UpdateCoins;
                CurrencyManager.Instance.OnDiamondsChanged += UpdateDiamonds;
            }
            
            // Update displays
            UpdateCurrency();
            
            // Populate shop
            PopulateShop();
            
            // Show default tab
            ShowTab(ShopTab.Coins);
        }
        
        protected override void OnHidden()
        {
            base.OnHidden();
            
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.OnCoinsChanged -= UpdateCoins;
                CurrencyManager.Instance.OnDiamondsChanged -= UpdateDiamonds;
            }
        }
        
        // ═══════════════════════════════════════════
        // TAB MANAGEMENT
        // ═══════════════════════════════════════════
        
        private void ShowTab(ShopTab tab)
        {
            currentTab = tab;
            
            // Hide all panels
            if (coinsPanel != null) coinsPanel.SetActive(false);
            if (diamondsPanel != null) diamondsPanel.SetActive(false);
            if (iapPanel != null) iapPanel.SetActive(false);
            if (chestsPanel != null) chestsPanel.SetActive(false);
            
            // Show selected panel
            switch (tab)
            {
                case ShopTab.Coins:
                    if (coinsPanel != null) coinsPanel.SetActive(true);
                    break;
                case ShopTab.Diamonds:
                    if (diamondsPanel != null) diamondsPanel.SetActive(true);
                    break;
                case ShopTab.IAP:
                    if (iapPanel != null) iapPanel.SetActive(true);
                    break;
                case ShopTab.Chests:
                    if (chestsPanel != null) chestsPanel.SetActive(true);
                    break;
            }
            
            AudioManager.Instance?.PlayButtonClick();
        }
        
        // ═══════════════════════════════════════════
        // POPULATE SHOP
        // ═══════════════════════════════════════════
        
        private void PopulateShop()
        {
            if (ShopManager.Instance == null) return;
            
            // Clear existing items
            ClearContainer(coinsItemContainer);
            ClearContainer(diamondsItemContainer);
            ClearContainer(iapItemContainer);
            ClearContainer(chestsContainer);
            
            // Populate coins items
            var coinItems = ShopManager.Instance.GetCoinItems();
            foreach (var item in coinItems)
            {
                CreateShopItem(item, coinsItemContainer, true);
            }
            
            // Populate diamond items
            var diamondItems = ShopManager.Instance.GetDiamondItems();
            foreach (var item in diamondItems)
            {
                CreateShopItem(item, diamondsItemContainer, false);
            }
            
            // Populate IAP items
            var iapItems = ShopManager.Instance.GetIAPItems();
            foreach (var item in iapItems)
            {
                CreateIAPItem(item, iapItemContainer);
            }
            
            // Populate chests
            CreateChestItems();
        }
        
        private void CreateShopItem(ShopItem item, Transform container, bool usesCoins)
        {
            if (shopItemPrefab == null || container == null) return;
            
            GameObject obj = Instantiate(shopItemPrefab, container);
            ShopItemUI itemUI = obj.GetComponent<ShopItemUI>();
            
            if (itemUI != null)
            {
                itemUI.Setup(item, usesCoins);
            }
        }
        
        private void CreateIAPItem(IAPItem item, Transform container)
        {
            if (iapItemPrefab == null || container == null) return;
            
            GameObject obj = Instantiate(iapItemPrefab, container);
            IAPItemUI itemUI = obj.GetComponent<IAPItemUI>();
            
            if (itemUI != null)
            {
                itemUI.Setup(item);
            }
        }
        
        private void CreateChestItems()
        {
            if (chestItemPrefab == null || chestsContainer == null) return;
            if (ChestManager.Instance == null) return;
            
            // Create chest items for each chest type
            CreateChestItem(ChestType.Bronze);
            CreateChestItem(ChestType.Silver);
            CreateChestItem(ChestType.Gold);
            CreateChestItem(ChestType.Legendary);
        }
        
        private void CreateChestItem(ChestType chestType)
        {
            GameObject obj = Instantiate(chestItemPrefab, chestsContainer);
            ChestItemUI itemUI = obj.GetComponent<ChestItemUI>();
            
            if (itemUI != null)
            {
                ChestConfig config = ChestManager.Instance.GetChestConfig(chestType);
                itemUI.Setup(config);
            }
        }
        
        private void ClearContainer(Transform container)
        {
            if (container == null) return;
            
            for (int i = container.childCount - 1; i >= 0; i--)
            {
                Destroy(container.GetChild(i).gameObject);
            }
        }
        
        // ═══════════════════════════════════════════
        // CURRENCY DISPLAY
        // ═══════════════════════════════════════════
        
        private void UpdateCurrency()
        {
            UpdateCoins(CurrencyManager.Instance?.Coins ?? 0);
            UpdateDiamonds(CurrencyManager.Instance?.Diamonds ?? 0);
        }
        
        private void UpdateCoins(int amount)
        {
            if (coinsText != null)
            {
                coinsText.text = Utilities.FormatNumber(amount);
            }
        }
        
        private void UpdateDiamonds(int amount)
        {
            if (diamondsText != null)
            {
                diamondsText.text = Utilities.FormatNumber(amount);
            }
        }
        
        // ═══════════════════════════════════════════
        // BUTTON HANDLERS
        // ═══════════════════════════════════════════
        
        private void OnCloseClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.GoBack();
        }
    }
    
    public enum ShopTab
    {
        Coins,
        Diamonds,
        IAP,
        Chests
    }
}